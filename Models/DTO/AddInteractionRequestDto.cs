namespace backend.Models.DTO
{
    public class AddInteractionRequestDto
    {
        public int ClientId { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }

        public string Result { get; set; }

        public DateTime InteractionDate { get; set; }
    }
}