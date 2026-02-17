using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Generic
{
    public class CountryListResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string PhoneExtension { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }
}
