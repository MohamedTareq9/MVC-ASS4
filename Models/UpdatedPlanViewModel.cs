using System.ComponentModel.DataAnnotations;

namespace MVC_ASS2.Models
{
    public class UpdatedPlanViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }

        [Range(0.1, 10000.00, ErrorMessage = "Price must be between 0.1 and 10000.00")]
        public decimal Price { get; set; }
    }
}
