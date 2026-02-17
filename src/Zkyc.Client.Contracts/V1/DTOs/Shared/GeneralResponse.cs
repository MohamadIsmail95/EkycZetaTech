using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Contracts.V1.DTOs.Shared
{
    public class GeneralResponse
    {
        public object? Data { get; set; }

        public GeneralResponse() { }

        public GeneralResponse(object? data) { this.Data = data; }
    }
}
