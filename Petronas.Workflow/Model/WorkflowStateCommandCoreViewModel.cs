using System;

namespace Petronas.Workflow.Model
{
    public class WorkflowStateCommandCoreViewModel
    {
        public Guid Id { get; set; }
        public string InternalName { get; set; }
        public string DisplayName { get; set; }
        public int Order { get; set; }
        public string VisibilityCustomScriptFunction { get; set; }
        public string ActionCustomScriptFunction { get; set; }
        public bool IsRemarkRequired { get; set; }
    }
}
