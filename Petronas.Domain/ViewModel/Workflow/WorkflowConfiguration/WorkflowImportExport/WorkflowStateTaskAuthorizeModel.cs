using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateTaskAuthorizeModel : Petronas.Model.Entities.Workflow.WorkflowStateTaskAuthorize, ICloneable
    {
        public WorkflowStateTaskAuthorizeModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public Guid NewRoleId { get; set; }

        public string NewRoleName { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateTaskAuthorizeModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}