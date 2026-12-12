
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FixTrack.ViewModels
{
    public class AdminCreatePersonnelViewModel
    {
        // ==========================================
        // PERSONAL INFORMATION
        // ==========================================

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(5)]
        public string? MiddleInitial { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;


        // ==========================================
        // CONTACT INFORMATION
        // ==========================================

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Enter a valid contact number.")]
        public string? ContactNumber { get; set; }


        // ==========================================
        // PERSONNEL INFORMATION
        // ==========================================

        [StringLength(80)]
        public string? Department { get; set; }


        // ==========================================
        // LOCATION INFORMATION
        // ==========================================

        public int? PurokZoneId { get; set; }


        // ==========================================
        // ACCOUNT ROLE
        // ==========================================

        [Required(ErrorMessage = "Please select an account role.")]
        public string Role { get; set; } = string.Empty;


        // ==========================================
        // LOGIN CREDENTIALS
        // ==========================================

        [Required(ErrorMessage = "Temporary password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm the password.")]
        [Compare(
            nameof(Password),
            ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;


        // ==========================================
        // DROPDOWN DATA
        // ==========================================

        public IEnumerable<SelectListItem> PurokZones { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Departments { get; set; }
            = new List<SelectListItem>();
    }
}
