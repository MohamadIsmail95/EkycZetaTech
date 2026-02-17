using System;
using System.Collections.Generic;
using System.Text;

namespace Zkyc.Client.Application.Dtos
{
    public class WorkflowTemplateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public List<WorkflowStepTemplateDto> Steps { get; set; } = new();
        public List<WorkflowConfigurationTemplateDto> Configurations { get; set; } = new();
    }

    public class WorkflowStepTemplateDto
    {
        public string Id { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class WorkflowConfigurationTemplateDto
    {
        public string? StepId { get; set; }
        public string Key { get; set; } = string.Empty;
        public string? Value { get; set; }
        public string ValueType { get; set; } = string.Empty;
        public string? RaisedError { get; set; }
    }

}
