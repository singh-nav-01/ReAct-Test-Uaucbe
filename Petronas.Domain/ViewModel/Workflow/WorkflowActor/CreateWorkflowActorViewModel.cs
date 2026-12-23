using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowActor
{
    public class CreateWorkflowActorViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid? RoleId { get; set; }
        public bool IsFilterByMdEnterprise { get; set; }
        public string ParameterValue { get; set; }
        public string CustomImplementation { get; set; }
        public Guid WorkflowConfigurationId { get; set; }
    }
}
