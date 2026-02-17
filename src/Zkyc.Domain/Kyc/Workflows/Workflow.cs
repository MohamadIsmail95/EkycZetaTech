using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Clients;
using Zkyc.Domain.Kyc.Generic;

namespace Zkyc.Domain.Kyc.Workflows
{
    public class Workflow : Entity<Workflow>
    {
        [ForeignKey("Application")]
        public string ApplicationId { get; set; } = string.Empty;
        public string ExternalId { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeactivatedAt { get; set; } = null;
        public virtual ICollection<Step> Steps { get; set; } = new List<Step>();
        public virtual ICollection<WorkflowConfiguration> Configurations { get; set; } = new List<WorkflowConfiguration>();
        public virtual ICollection<Document> AcceptedDocuments { get; set; } = new List<Document>();
        public virtual ICollection<AddOn> AddOns { get; set; } = new List<AddOn>();
        public virtual Application? Application { get; set; }
    }
}