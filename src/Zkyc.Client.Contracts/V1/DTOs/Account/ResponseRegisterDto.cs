using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Account
{
    public class ResponseRegisterDto
    {
        public OrganizationInfoResponse Organization { get; set; } = new OrganizationInfoResponse();
        public UserInfoResponse User { get; set; } = new UserInfoResponse();
    }

    public class OrganizationInfoResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
    }

    public class UserInfoResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool EmailVerified { get; set; } = false;
    }
}
