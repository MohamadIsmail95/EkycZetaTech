using System.ComponentModel.DataAnnotations;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Generic
{
    public class DocumentType : Entity<DocumentType>
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Code { get; set; } = string.Empty;
        public bool DefaultRequireBothSides { get; set; } = true;
        public ICollection<Document> Documents = new List<Document>();
    }
}