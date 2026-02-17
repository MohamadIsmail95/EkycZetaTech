using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Zkyc.Client.Contracts.V1.DTOs.Client
{
    public class UpdateClientRequest
    {
        [StringLength(200, MinimumLength = 2)]
        public string? LegalName { get; set; }

        [StringLength(200, MinimumLength = 2)]
        public string? AddressLine1 { get; set; }

        [StringLength(200)]
        public string? AddressLine2 { get; set; }

        [StringLength(100, MinimumLength = 2)]
        public string? City { get; set; }

        [StringLength(100, MinimumLength = 2)]
        public string? StateProvince { get; set; }

        public string? CountryId { get; set; }

        [RegularExpression(@"^\+?[1-9]\d{1,14}$",
            ErrorMessage = "Phone must be in valid E.164 format.")]
        public string? Phone { get; set; }

        public int? TaxId { get; set; }

        [RegularExpression(@"^https:\/\/.+",
            ErrorMessage = "Website must be a valid HTTPS URL.")]
        public string? Website { get; set; }

        [RegularExpression(@"^https:\/\/.+",
            ErrorMessage = "Terms of Service URL must be a valid HTTPS URL.")]
        public string? TermsOfServiceUrl { get; set; }

        public string? StatusReason { get; set; }
    }
}
