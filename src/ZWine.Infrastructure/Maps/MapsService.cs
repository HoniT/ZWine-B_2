
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using ZWine.Application.Interfaces.Maps;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Orders;

namespace ZWine.Infrastructure.Maps;

public class MapsService : IMapsService
{
    string directionsEndpoint = "https://routes.googleapis.com/directions/v2:computeRoutes";

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly double _originLat;
    private readonly double _originLng;

    public MapsService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["GoogleMaps:ApiKey"]!;
        
        _originLat = double.Parse(config["GoogleMaps:OriginLat"]!);
        _originLng = double.Parse(config["GoogleMaps:OriginLng"]!);
    }

    public async Task<Result<float>> GetDistanceAsync(float destinationLat, float destinationLng)
    {
        var requestBody = new
        {
            origin = new { location = new { latLng = new { latitude = _originLat, longitude = _originLng } } },
            destination = new { location = new { latLng = new { latitude = destinationLat, longitude = destinationLng } } },
            travelMode = "DRIVE",
            routingPreference = "TRAFFIC_AWARE" // Factors in real-time traffic
        };

        var jsonPayload = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, directionsEndpoint);
        request.Content = content;
        request.Headers.Add("X-Goog-Api-Key", _apiKey);
        
        request.Headers.Add("X-Goog-FieldMask", "routes.distanceMeters,routes.duration");

        // Execute the request
        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            return Result<float>.Failure(Errors.Invalid($"Google Routes API failed: {error}"));
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        using var jsonDocument = JsonDocument.Parse(responseJson);
        var root = jsonDocument.RootElement;
        
        // Google returns an array of routes. We extract the first (most optimal) one
        if (root.TryGetProperty("routes", out var routes) && routes.GetArrayLength() > 0)
        {
            var firstRoute = routes[0];
            if (firstRoute.TryGetProperty("distanceMeters", out var distanceProperty))
            {
                return Result<float>.Success(distanceProperty.GetInt32() / 1000f); // Returning km
            }
        }

        return Result<float>.Failure(Errors.Invalid("Could not calculate driving distance. No routes returned"));
    }

    public async Task<Result<(float Lat, float Lng)>> ValidateAddressAsync(OrderAddress address)
    {
        var addressParts = new List<string> { address.AddressLine, address.City };
        
        if (!string.IsNullOrWhiteSpace(address.StateOrProvince)) 
            addressParts.Add(address.StateOrProvince);
            
        if (!string.IsNullOrWhiteSpace(address.ZipCode)) 
            addressParts.Add(address.ZipCode);
            
        addressParts.Add(address.Country);

        var fullAddress = string.Join(", ", addressParts);
        var encodedAddress = Uri.EscapeDataString(fullAddress);

        var geocodeEndpoint = $"https://maps.googleapis.com/maps/api/geocode/json?address={encodedAddress}&key={_apiKey}";

        var response = await _httpClient.GetAsync(geocodeEndpoint);

        if (!response.IsSuccessStatusCode)
        {
            return Result<(float, float)>.Failure(Errors.Invalid($"Google Geocoding API HTTP error: {response.StatusCode}"));
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        using var jsonDocument = JsonDocument.Parse(responseJson);
        var root = jsonDocument.RootElement;

        if (root.TryGetProperty("status", out var statusProperty))
        {
            var status = statusProperty.GetString();

            if (status == "ZERO_RESULTS")
            {
                return Result<(float, float)>.Failure(Errors.Invalid("The address provided could not be found. Please check for typos."));
            }

            if (status != "OK")
            {
                // Captures API key issues, billing limits, etc.
                var errorMessage = root.TryGetProperty("error_message", out var msg) ? msg.GetString() : status;
                return Result<(float, float)>.Failure(Errors.Invalid($"Google Geocoding API failed: {errorMessage}"));
            }

            // Extract Lat and Lng from the first result
            if (root.TryGetProperty("results", out var results) && results.GetArrayLength() > 0)
            {
                var locationType = results[0].GetProperty("geometry").GetProperty("location_type").GetString();
                // If Google only found the city/country and is guessing the center, reject it
                if (locationType == "APPROXIMATE")
                {
                    return Result<(float, float)>.Failure(Errors.Invalid("Please provide a more specific street address. We could only find the general city/region."));
                }

                var location = results[0].GetProperty("geometry").GetProperty("location");
                var lat = (float)location.GetProperty("lat").GetDouble();
                var lng = (float)location.GetProperty("lng").GetDouble();

                return Result<(float Lat, float Lng)>.Success((lat, lng));
            }
        }

        return Result<(float, float)>.Failure(Errors.Invalid("Could not process the geocoding response from Google."));
    }
}
