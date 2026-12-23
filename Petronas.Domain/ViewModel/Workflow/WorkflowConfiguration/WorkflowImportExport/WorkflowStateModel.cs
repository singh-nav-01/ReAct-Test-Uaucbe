using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateModel : Petronas.Model.Entities.Workflow.WorkflowState, ICloneable
    {
        public WorkflowStateModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public Guid? NewDefaultNextState { get; set; }

        public string DefaultNextStateName { get; set; }

        public Guid? NewWorkflowStateDefaultModeId { get; set; }

        public string WorkflowStateDefaultModeName { get; set; }

        public new List<WorkflowStateControlModel> WorkflowStateControls { get; set; }

        public new List<WorkflowStateCommandModel> WorkflowStateCommands { get; set; }

        public new List<WorkflowStateTaskModel> WorkflowStateTasks { get; set; }

        public new List<WorkflowStateEmailModel> WorkflowStateEmail { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}