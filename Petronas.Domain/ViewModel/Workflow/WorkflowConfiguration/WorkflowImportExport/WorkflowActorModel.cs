using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowActorModel : Petronas.Model.Entities.Workflow.WorkflowActor, ICloneable
    {
        public WorkflowActorModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowActorModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}