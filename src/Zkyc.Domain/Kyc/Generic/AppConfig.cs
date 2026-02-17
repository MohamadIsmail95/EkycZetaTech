using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Generic
{
    public class AppConfig : Entity<AppConfig>
    {
        public string Key { get; set; } = string.Empty;
        public string Value1 { get; set; } = string.Empty;
        public string? Value2 { get; set; }
        public string? Value3 { get; set; }
        public string? Value4 { get; set; }

    }
}
