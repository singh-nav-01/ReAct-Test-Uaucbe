using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowControlModel : Petronas.Model.Entities.Workflow.WorkflowControl, ICloneable
    {
        public WorkflowControlModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowControlModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}