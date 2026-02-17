using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Workflows;

namespace Zkyc.Domain.Kyc.Generic
{
    public class Document : Entity<Document>
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Code { get; set; } = string.Empty;
        public bool RequireBothSides { get; set; } = true;
        [ForeignKey("IssueCountry")]
        public string IssueCountryId { get; set; } = string.Empty;
        [ForeignKey("DocumentType")]
        public string DocumentTypeId { get; set; } = string.Empty;
        public string? TemplateObjectKey { get; set; } = string.Empty;
        public virtual Country? IssueCountry { get; set; }
        public virtual DocumentType? DocumentType { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();
    }
}