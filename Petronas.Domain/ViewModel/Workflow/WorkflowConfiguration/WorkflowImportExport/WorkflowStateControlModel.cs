using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateControlModel : Petronas.Model.Entities.Workflow.WorkflowStateControl, ICloneable
    {
        public WorkflowStateControlModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public Guid NewWorkflowControlId { get; set; }

        public string WorkflowStateControlAccessModeName { get; set; }

        public string WorkflowStateControlShowHideModeName { get; set; }

        public Guid? NewWorkflowStateControlAccessModeId { get; set; }

        public Guid? NewWorkflowStateControlShowHideModeId { get; set; }

        public new List<WorkflowStateControlAuthorizeModel> WorkflowStateControlAuthorizes { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateControlModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}