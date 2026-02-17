using System.ComponentModel.DataAnnotations.Schema;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Workflows
{
    public enum ConfigurationValueType
    {
        String,
        Integer,
        Boolean,
        Decimal,
        DateTime
    }
    public class WorkflowConfiguration: Entity<WorkflowConfiguration>
    {
        [ForeignKey("Workflow")]
        public string WorkflowId {get;set;}= string.Empty;
        public string StepId {get;set;}= string.Empty;
        public string Key {get;set;}= string.Empty;
        public string Value {get;set;}= string.Empty;
        public string ValueType {get;set;}= string.Empty;
        public Workflow? Workflow {get;set;}
    }
}