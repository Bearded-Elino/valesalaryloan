using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Vale.Employer.Common;
using Vale.Employer.Enums;

namespace Vale.Employer.Dtos.Requests
{
    public class CreatePortalAccountDto
    {
        [Required(ErrorMessage = "Company name is required.")]
        [RegularExpression(@"^[A-Za-z0-9](?:[A-Za-z0-9 &'(),.-]*[A-Za-z0-9])?$",
            ErrorMessage = "Company name contains invalid characters.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Company name must be between 3 and 100 characters.")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        [RegularExpression(
            @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}$",
            ErrorMessage = "Invalid email")]
        public string ContactEmail { get; set; }

        [Required]
        public List<string> CompanyDomains { get; set; } = new();

        [Required]
        public Industry Industry { get; set; }

        [Required]
        public CompanySize CompanySize { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one branch is required.")]
        public List<string> Branches { get; set; } = new();

        [Required, StringLength(150)]
        public string ContactName { get; set; } = string.Empty;

        [Required, Phone]
        [PhoneNumberValidator]
        public string ContactNumber { get; set; } = string.Empty;
    }


}