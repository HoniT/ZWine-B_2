
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using ZWine.Application.Interfaces.Storage;
using ZWine.Domain.Common.Results;

namespace ZWine.Infrastructure.Storage;

public class StaticUploadService : IStaticUploadService
{
    private readonly string _uploadsFolder;
    private readonly string _uploadsDir;
    public StaticUploadService(IWebHostEnvironment env)
    {
        _uploadsDir = "images";
        _uploadsFolder = Path.Combine(env.WebRootPath, _uploadsDir);
        
        if (!Directory.Exists(_uploadsFolder)) Directory.CreateDirectory(_uploadsFolder);
    }

    private string[] availableExtensions =
    {
        ".png", ".jpg", ".jpeg", ".webp", ".heic", ".heif", ".gif"
    };

    public async Task<Result<string>> UploadStaticImageAsync(IFormFile file)
    {
        if (file is null || file.Length == 0)
            return Result<string>.Failure(Errors.Invalid("No image was uploaded"));

        var extension = Path.GetExtension(file.FileName);
        if(!availableExtensions.Contains(extension))
            return Result<string>.Failure(Errors.Invalid("Invalid file extension"));

        var newFileName = $"{Guid.NewGuid()}{extension}";
        var physicalPath = Path.Combine(_uploadsFolder, newFileName);

        // Stream the file to the hard drive
        using (var stream = new FileStream(physicalPath, FileMode.Create))
            await file.CopyToAsync(stream);

        var imageUrl = $"/{_uploadsDir}/{newFileName}";
        return Result<string>.Success(imageUrl);
    }

    public Result<string> DeleteStaticImage(string file)
    {
        try {
            if (string.IsNullOrEmpty(file)) return Result<string>.Failure(Errors.Invalid("No image given for deletion"));

            // Extract just the filename if a full URL was passed
            var nameOnly = Path.GetFileName(file);
            var filePath = Path.Combine(_uploadsFolder, nameOnly);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return Result<string>.Success("Image deleted");
            }
            return Result<string>.Failure(Errors.Invalid("Couldn't delete image. Try again later"));
        } 
        catch (IOException ex)
        {
            return Result<string>.Failure(Errors.Conflict($"File is in use: {ex.Message}"));
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(Errors.Invalid($"An error occurred: {ex.Message}"));
        }
    }
}