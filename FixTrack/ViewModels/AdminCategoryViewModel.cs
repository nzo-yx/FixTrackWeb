
using System.ComponentModel.DataAnnotations;

namespace FixTrack.ViewModels
{
    public class AdminCategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(80, ErrorMessage = "Category name cannot exceed 80 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
