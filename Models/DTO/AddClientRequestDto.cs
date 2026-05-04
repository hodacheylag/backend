namespace backend.Models.DTO
{
    public class AddClientRequestDto
    {
        public string FullName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string CompanyName { get; set; }
    }
}