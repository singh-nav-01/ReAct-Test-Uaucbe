using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowConfigurationModel : Petronas.Model.Entities.Workflow.WorkflowConfiguration, ICloneable
    {
        public WorkflowConfigurationModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public new List<WorkflowControlModel> WorkflowControls { get; set; }

        public new List<WorkflowStateModel> WorkflowStates { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowConfigurationModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}