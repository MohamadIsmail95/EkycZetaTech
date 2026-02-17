using System.ComponentModel.DataAnnotations;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Generic;
using Zkyc.Domain.Kyc.Payments;
using Zkyc.Domain.Kyc.Subscriptions;
using Zkyc.Domain.Kyc.Users;

namespace Zkyc.Domain.Kyc.Clients
{
    public enum ClientStatus
    {
        Active,
        Inactive,
        Suspended
    }
    public class Client : Entity<Client>
    {
        [Required]
        public string OrganizationName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string LegalName { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string CountryId { get; set; } = string.Empty;
        public virtual Country? Country { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public int TaxId { get; set; } = 0;
        public string WebsiteUrl { get; set; } = string.Empty;
        public string TermsOfServiceUrl { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public ClientStatus Status { get; set; } = ClientStatus.Active;
        public string StatusReason { get; set; } = string.Empty;
        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
        public virtual ICollection<KycUser> Users { get; set; } = new List<KycUser>();
        public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public virtual ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();

    }
}