namespace backend.Models.DTO
{
    public class FileRequestDto
    {
        public int ClientId { get; set; }

        public int? InteractionId { get; set; }

        public string FileName { get; set; }

        public string Base64Data { get; set; }
    }
}