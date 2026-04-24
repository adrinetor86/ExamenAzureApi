using System.IO;
using System.Threading.Tasks;
using ExamenAzureApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ExamenAzureApi.Services;


namespace ExamenAzureApi.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
   public class ImagesController(IImageService svc) : ControllerBase
   {
       // POST api/images/upload?category=charlas
       [HttpPost("upload")]
       public async Task<IActionResult> Upload(
           [FromBody] Image.UploadImageRequest req,
           [FromQuery] string category = "charlas")
       {
           var (url, msg) = await svc.UploadAsync(req.filename, req.filecontent, category);
           return Ok(new Image.UploadImageResponse(true, url, msg));
       }
   
       // GET api/images/list?category=charlas
       [HttpGet("list")]
       public IActionResult List([FromQuery] string category = "charlas") =>
           Ok(svc.List(category));
   
       // GET api/images/info/charlas/imagen.jpg
       [HttpGet("info/{category}/{fileName}")]
       public IActionResult Info(string category, string fileName)
       {
           var path = svc.GetImagePath(category, fileName);
           if (!System.IO.File.Exists(path)) return NotFound();
   
           var f = new FileInfo(path);
           return Ok(new Image.ImageInfoResponse(
               f.Name,
               $"{Request.Scheme}://{Request.Host}/images/{category}/{f.Name}",
               f.Length,
               f.CreationTimeUtc));
       }
       
       [HttpPost("upload-file")]
       [Consumes("multipart/form-data")]
       public async Task<IActionResult> UploadFile(
           [FromForm] IFormFile file,
           [FromQuery] string category = "charlas")
       {
           var (url, msg) = await svc.UploadFileAsync(file, category);
           if (string.IsNullOrEmpty(url))
               return BadRequest(new Image.UploadImageResponse(false, "", msg));

           return Ok(new Image.UploadImageResponse(true, url, msg));
       }
   
       // DELETE api/images/charlas/imagen.jpg
       [HttpDelete("{category}/{fileName}")]
       public IActionResult Delete(string category, string fileName) =>
           svc.Delete(category, fileName) ? NoContent() : NotFound();
   
       // GET api/images/serve/charlas/imagen.jpg  (fallback directo)
       [HttpGet("serve/{category}/{fileName}")]
       public IActionResult Serve(string category, string fileName)
       {
           var path = svc.GetImagePath(category, fileName);
           if (!System.IO.File.Exists(path)) return NotFound();
   
           var ext  = Path.GetExtension(fileName).ToLowerInvariant();
           var mime = ext switch
           {
               ".jpg" or ".jpeg" => "image/jpeg",
               ".png"            => "image/png",
               ".gif"            => "image/gif",
               ".webp"           => "image/webp",
               _                 => "application/octet-stream"
           };
   
           return PhysicalFile(path, mime, enableRangeProcessing: true);
       }
   }
}
