namespace CodePulse.API.Models.DTO
{
    public class BlogImageUploadDto
    {
        public IFormFile File { get; set; }
        public string Filename { get; set; }
        public string Title { get; set; }
    }
}
