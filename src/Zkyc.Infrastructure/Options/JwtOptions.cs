using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Zkyc.Infrastructure.Options
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";
        public string Key { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int DurationInMinutes { get; set; }
        public int RefreshDurationInDays { get; set; }  
    }
}