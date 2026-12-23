using Petronas.Workflow.Model.ExecutionViewModel;
using System;
using System.Collections.Generic;

namespace Petronas.Workflow.Model
{
    public class WorkflowExecutionParam : WorkflowParamBase
    {
        public Guid? StateId { get; set; }
        public string CommandTriggered { get; set; }
        public string UserRemark { get; set; }
        public Guid? CommandId { get; set; }
        public Dictionary<Guid, List<Guid>> ActorDictionary { get; set; }

        // optional
        public string Title { get; set; }

        public DateTime? Duedate { get; set; }

        // optional
        public string ReferenceNo { get; set; }

        // optional, IsIntegration means integrate with external system
        public bool IsIntegration { get; set; }

        public Guid CurrentStateId { get; set; }
        public string TriggerByDisplayName { get; set; }
        public string NextStatus { get; set; }

        public Func<Guid, WorkflowStateCommandExecutionViewModel, object> OnPreCommandExecution { get; set; }
        public Func<Guid, WorkflowStateCommandExecutionViewModel, WorkflowStateExecutionViewModel, object> OnPostCommandExecution { get; set; }
    }
}
