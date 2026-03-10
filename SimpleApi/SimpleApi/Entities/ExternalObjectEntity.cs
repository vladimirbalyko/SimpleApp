using System.ComponentModel.DataAnnotations;

namespace SimpleApi.Entities
{
    public class ExternalObjectEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ExternalId { get; set; } = null!;

        [Required]
        public string Name { get; set; } = null!;

        // JSON из поля "data"
        public string? DataJson { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
