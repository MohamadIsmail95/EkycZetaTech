using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Shared
{
    public class PaginationRequest
    {
        public int Page { get; set; } = 0;
        public int PerPage { get; set; } = 20;
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
        public string? SearchTerm { get; set; }
    }
}
