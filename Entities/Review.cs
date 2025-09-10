using Dapper.Contrib.Extensions;

namespace DapperFinalProject.Entities
{
    [Table("Reviews")]
    public class Review
    {
        [Key]
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public string Author { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
