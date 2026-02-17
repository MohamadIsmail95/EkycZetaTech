using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Account
{
    public class LoginResponse
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public string TokenType { get; set; } = default!;
        public int ExpiresIn { get; set; }
        public UserDto User { get; set; } = default!;
        public List<ApplicationDto> Applications { get; set; } = new();
        public string DefaultApplicationId { get; set; } = default!;
    }
    public class UserDto
    {
        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Role { get; set; } = default!;
        public bool EmailVerified { get; set; }

        public OrganizationDto Organization { get; set; } = default!;
    }
    public class OrganizationDto
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Status { get; set; } = default!;
    }
    public class ApplicationDto
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Environment { get; set; } = default!;
        public bool IsSandbox { get; set; }
        public string Status { get; set; } = default!;
    }



}
