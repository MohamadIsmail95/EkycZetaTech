using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Shared
{
    public class PaginationResponseDto<T>
    {
        public List<T> Data { get; set; } = new List<T>();
        public PaginationDto Pagination { get; set; } = new PaginationDto();
    }
    public class PaginationDto
    {
        public int Page { get; set; } = 0;
        public int PerPage { get; set; } = 20;
        public int TotalItems { get; set; } = 0;
        public int TotalPages =>
                PerPage == 0 ? 0 : (int)Math.Ceiling((double)TotalItems / PerPage);
    }
}
