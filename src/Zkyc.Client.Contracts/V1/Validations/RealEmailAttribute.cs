using DnsClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;

namespace Zkyc.Client.Contracts.V1.Validations
{
    public class RealEmailAttribute : ValidationAttribute
    {
        public bool BlockPublicDomains { get; set; } = false;

        private static readonly string[] PublicDomains =
        {
        "gmail.com",
        "yahoo.com",
        "hotmail.com",
        "outlook.com",
        "icloud.com",
        "live.com"
    };

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("Email is required.");

            var email = value.ToString();

            // 1️⃣ Format validation
            if (!new EmailAddressAttribute().IsValid(email))
                return new ValidationResult("Invalid email format.");

            var domain = email?.Split('@').Last().ToLower();

            // 2️⃣ Optional: Block public domains
            if (BlockPublicDomains && PublicDomains.Contains(domain))
            {
                return new ValidationResult(
                    "Public email domains are not allowed. Please use an organization email.");
            }

            // 3️⃣ Check DNS domain exists
            try
            {
                Dns.GetHostEntry(domain ?? string.Empty);
            }
            catch
            {
                return new ValidationResult("Email domain does not exist.");
            }

            // 4️⃣ Check MX record exists
            try
            {
                var lookup = new LookupClient();
                var result = lookup.Query(domain, QueryType.MX);

                if (!result.Answers.MxRecords().Any())
                    return new ValidationResult("Email domain cannot receive emails.");
            }
            catch
            {
                return new ValidationResult("Unable to validate email domain.");
            }

            return ValidationResult.Success;
        }
    }
}
