using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ExamenAzureApi.Models;

namespace ExamenAzureApi.Services;

public class ImageService(IWebHostEnvironment env, IConfiguration config, IHttpContextAccessor httpContextAccessor) : IImageService
{
    private readonly string _imagesRoot = Path.Combine(env.ContentRootPath, "images");

    private string GetBaseUrl()
    {
        var configured = (config["App:BaseUrl"] ?? string.Empty).TrimEnd('/');
        if (!string.IsNullOrWhiteSpace(configured))
            return configured;

        var request = httpContextAccessor.HttpContext?.Request;
        return request is null ? string.Empty : $"{request.Scheme}://{request.Host}";
    }

    private string GetImageUrl(string category, string fileName) =>
        $"{GetBaseUrl()}/images/{category}/{fileName}";

    public async Task<(string url, string message)> UploadAsync(
        string fileName, string base64Content, string category)
    {
        var dir = Path.Combine(_imagesRoot, category);
        Directory.CreateDirectory(dir);

        var raw = base64Content.Contains(',')
            ? base64Content[(base64Content.IndexOf(',') + 1)..]
            : base64Content;

        await File.WriteAllBytesAsync(
            Path.Combine(dir, fileName),
            Convert.FromBase64String(raw));

        return (GetImageUrl(category, fileName), "OK");
    }

    public async Task<(string url, string message)> UploadFileAsync(IFormFile file, string category)
    {
        if (file is null || file.Length == 0)
            return ("", "El archivo esta vacio");

        var safeFileName = Path.GetFileName(file.FileName);
        var dir = Path.Combine(_imagesRoot, category);
        Directory.CreateDirectory(dir);

        var targetPath = Path.Combine(dir, safeFileName);

        await using var stream = file.OpenReadStream();
        await using var output = File.Create(targetPath);
        await stream.CopyToAsync(output);

        return (GetImageUrl(category, safeFileName), "OK");
    }

    public string GetImagePath(string category, string fileName) =>
        Path.Combine(_imagesRoot, category, fileName);

    public bool Delete(string category, string fileName)
    {
        var path = GetImagePath(category, fileName);
        if (!File.Exists(path)) return false;
        File.Delete(path);
        return true;
    }

    public IEnumerable<Image.ImageInfoResponse> List(string category)
    {
        var dir = Path.Combine(_imagesRoot, category);
        if (!Directory.Exists(dir)) return [];

        return Directory.EnumerateFiles(dir)
            .Select(f => new FileInfo(f))
            .Select(f => new Image.ImageInfoResponse(
                f.Name,
                GetImageUrl(category, f.Name),
                f.Length,
                f.CreationTimeUtc));
    }
}
