using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Workflows
{
    public class AddOn : Entity<AddOn>
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal InintialPrice { get; set; } = 0;
        public bool IsBillable { get; set; } = true;
        public ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();

    }
}