using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Workflows
{
    public class Step: Entity<Step>
    {
        public string Name {get;set;}= string.Empty;
        public string Code {get;set;}= string.Empty;
        public string Icon {get;set;}= string.Empty;
        public string Description {get;set;}= string.Empty;
        public int Order {get;set;}= 1;
        public ICollection<Workflow> workflows {get;set;} = new List<Workflow>();
    }
}