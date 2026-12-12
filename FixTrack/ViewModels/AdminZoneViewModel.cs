
using System.ComponentModel.DataAnnotations;

namespace FixTrack.ViewModels
{
    public class AdminZoneViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Purok / Zone name is required.")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
