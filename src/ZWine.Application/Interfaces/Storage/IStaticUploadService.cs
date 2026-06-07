
using Microsoft.AspNetCore.Http;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Interfaces.Storage;
public interface IStaticUploadService
{
    Task<Result<string>> UploadStaticImageAsync(IFormFile file);
    Result<string> DeleteStaticImage(string file);
}