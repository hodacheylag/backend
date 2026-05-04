using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models.Clients
{
    public class Interaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ClientId { get; set; }

        public Client Client { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }

        public string Result { get; set; }

        public DateTime InteractionDate { get; set; }

        public List<ClientFile> Files { get; set; } = new();
    }
}
