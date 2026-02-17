using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Application.Dtos
{
    public class OtpDto
    {
        public bool IsReached { get; set; }
        public string Code { get; set; } = string.Empty;

        public OtpDto() { }

        public OtpDto(bool isReached, string code)
        {
            IsReached = isReached;
            Code = code;
        }
    }
}
