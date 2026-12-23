using Petronas.Core.Common;
using System;

namespace Petronas.Workflow.Model.ExecutionViewModel
{
    public class WorkflowActorExecutionViewModel
    {
        public Guid Id { get; set; }

        public Guid? RoleId { get; set; }
        public bool IsFilterByMdEnterprise { get; set; }
        public string ParameterValue { get; set; }

        public string CustomImplementation { get; set; }

        public WorkflowEmailAuthorizeType Type { get; set; }
    }
}
