using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Zkyc.Client.Contracts.V1.Validations;

namespace Zkyc.Client.Contracts.V1.DTOs.Account
{
    public class RequestRegisterDto
    {
        public OrganizationInfo Organization { get; set; } = new OrganizationInfo();
        public UserInfo User { get; set; } = new UserInfo();
    }

    public class OrganizationInfo
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string CountryId { get; set; } = string.Empty;


    }

    public class UserInfo
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 1,
           ErrorMessage = "Name must be between 1 and 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        // [RealEmail(BlockPublicDomains = true)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(12, ErrorMessage = "Password must be at least 12 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$",
        ErrorMessage = "Password must contain at least one uppercase letter," +
        " one lowercase letter, one digit, and one special character.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password confirmation is required.")]
        [Compare("Password", ErrorMessage = "Password confirmation does not match.")]
        public string PasswordConfirmation { get; set; } = string.Empty;

    }

}
