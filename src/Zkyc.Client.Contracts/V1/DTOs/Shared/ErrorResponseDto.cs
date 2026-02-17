using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Shared
{
    public class ErrorResponseDto
    {
        public ErrorDto Error { get; set; } = new ErrorDto();

    }

    public class ErrorDto
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public List<ErrorDetail> Details { get; set; } = new List<ErrorDetail>();
        public string RequestId { get; set; } = string.Empty;

    }

    public class ErrorDetail
    {
        public string Field { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
