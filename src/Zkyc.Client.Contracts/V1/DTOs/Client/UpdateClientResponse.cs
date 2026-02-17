using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Client
{
    public class UpdateClientResponse
    {
        public string? LegalName { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? StateProvince { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? TaxId { get; set; }
        public string? Website { get; set; }
        public string? TermsOfServiceUrl { get; set; }
    }
}
