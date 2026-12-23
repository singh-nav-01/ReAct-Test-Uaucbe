using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateEmailAuthorizeModel : Petronas.Model.Entities.Workflow.WorkflowStateEmailAuthorize, ICloneable
    {
        public WorkflowStateEmailAuthorizeModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public Guid NewRoleId { get; set; }

        public string NewRoleName { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateEmailAuthorizeModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}