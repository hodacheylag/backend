namespace backend.Models.DTO
{
    public class UploadFileFormRequestDto
    {
        public int ClientId { get; set; }

        public int? InteractionId { get; set; }

        public IFormFile File { get; set; }
    }
}