using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowActor
{
    public class WorkflowActorViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid? RoleId { get; set; }
        public bool IsFilterByMdEnterprise { get; set; }
        public string RoleName { get; set; }
        public string ParameterValue { get; set; }
        public string CustomImplementation { get; set; }
        public Guid WorkflowConfigurationId { get; set; }
    }
}
