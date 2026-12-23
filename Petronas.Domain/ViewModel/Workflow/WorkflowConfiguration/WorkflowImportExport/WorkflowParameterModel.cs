using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowParameterModel : Petronas.Model.Entities.Workflow.WorkflowParameter, ICloneable
    {
        public WorkflowParameterModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowParameterModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}