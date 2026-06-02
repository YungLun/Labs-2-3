using System.ComponentModel.DataAnnotations;

namespace StudentWorkshopPortal.Models
{
    public class Registration
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student full name is required.")]
        [Display(Name = "Student Full Name")]
        public string StudentFullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Student number is required.")]
        [Display(Name = "Student Number")]
        public string StudentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a workshop.")]
        [Display(Name = "Workshop Title")]
        public string WorkshopTitle { get; set; } = string.Empty;

        public string? Comments { get; set; }
    }
}