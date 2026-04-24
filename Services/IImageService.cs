using System.Collections.Generic;
using System.Threading.Tasks;
using ExamenAzureApi.Models;
using Microsoft.AspNetCore.Http;


namespace ExamenAzureApi.Services;

public interface IImageService
{
    Task<(string url, string message)> UploadAsync(string fileName, string base64Content, string category);
    Task<(string url, string message)> UploadFileAsync(IFormFile file, string category);

    string GetImagePath(string category, string fileName);
    bool Delete(string category, string fileName);
    IEnumerable<Image.ImageInfoResponse> List(string category);
    
    
}