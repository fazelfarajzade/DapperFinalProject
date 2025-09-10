using System.ComponentModel.DataAnnotations;

namespace DapperFinalProject.DTOs
{
    public class NewServiceDTO
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
