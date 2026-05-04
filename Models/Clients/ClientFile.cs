using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models.Clients
{
    public class ClientFile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ClientId { get; set; }

        public Client Client { get; set; }

        public int? InteractionId { get; set; }

        public Interaction? Interaction { get; set; }

        public string SystemName { get; set; }

        public string DisplayName { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}