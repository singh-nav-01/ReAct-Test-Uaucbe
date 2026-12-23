using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateCommandModel : Petronas.Model.Entities.Workflow.WorkflowStateCommand, ICloneable
    {
        public WorkflowStateCommandModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public Guid NewNextStateId { get; set; }

        public new List<WorkflowStateCommandAuthorizeModel> WorkflowStateCommandAuthorizes { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateCommandModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}