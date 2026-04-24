namespace ExamenAzureApi.Models;

public class Image
{
    public record UploadImageRequest(string filename, string filecontent);
    public record ImageInfoResponse(string FileName, string UrlPath, long SizeBytes, DateTime CreatedAt);
    public record UploadImageResponse(bool Success, string UrlPath, string Message);

}