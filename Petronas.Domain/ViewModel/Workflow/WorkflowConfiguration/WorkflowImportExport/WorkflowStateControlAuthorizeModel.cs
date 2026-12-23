using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateControlAuthorizeModel : Petronas.Model.Entities.Workflow.WorkflowStateControlAuthorize, ICloneable
    {
        public WorkflowStateControlAuthorizeModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public Guid NewRoleId { get; set; }

        public string NewRoleName { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateControlAuthorizeModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}