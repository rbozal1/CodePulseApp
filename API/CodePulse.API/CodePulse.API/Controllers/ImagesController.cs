using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repos.Implementation;
using CodePulse.API.Repos.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;

        }

        //GET: {apibaseurl}/api/images
        [HttpGet]
        public async Task<IActionResult> GetAllImages()
        {
            //call image repository 
            var images = await imageRepository.GetAll();

            //convert domain model to DTO
            var response = new List<BlogImageDto>();
            foreach (var image in images )
            {
                response.Add(new BlogImageDto
                {
                    Id = image.Id,
                    FileName = image.FileName,
                    FileExtension = image.FileExtension,
                    Title = image.Title,
                    Url = image.Url,
                    DateCreated = image.DateCreated

                });
               

            }
            return Ok(response);
        }
           
        //POST: {apibaseurl}/api/Images
        [HttpPost]
        public async Task<IActionResult> UploadImage([FromForm] BlogImageUploadDto blogImageUpload)


        {
            ValidateFileUpload(blogImageUpload.File);

            if (ModelState.IsValid)
            {
                //file upload
                var blogImage = new BlogImage
                {
                    FileName = blogImageUpload.Filename,
                    FileExtension = Path.GetExtension(blogImageUpload.File.FileName),
                    Title = blogImageUpload.Title,
                    DateCreated = DateTime.UtcNow
                };
                blogImage = await imageRepository.Upload(blogImageUpload.File, blogImage);

                // Convert domain model to DTO 
                var response = new  BlogImageDto
                { 
                    Id = blogImage.Id,
                    FileName = blogImage.FileName,
                    FileExtension = blogImage.FileExtension,
                    Title = blogImage.Title,
                    Url = blogImage.Url,
                    DateCreated = blogImage.DateCreated

                };
                return Ok(response);

            }

            return BadRequest(ModelState);
        }


     
        private void ValidateFileUpload(IFormFile file)
        {
            var allowedExtensions = new string[] { ".jpg", ".jpeg", ".png", ".gif" };
            var maxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB
            if (!allowedExtensions.Contains(Path.GetExtension(file.FileName).ToLower()))
            {
                ModelState.AddModelError("Invalid file type", "Unsupported File Format");
            }
            if (file.Length > maxFileSizeInBytes)
            {
               ModelState.AddModelError("File","File size exceeds the maximum limit of 5 MB.");
            }
        }
    }
}
