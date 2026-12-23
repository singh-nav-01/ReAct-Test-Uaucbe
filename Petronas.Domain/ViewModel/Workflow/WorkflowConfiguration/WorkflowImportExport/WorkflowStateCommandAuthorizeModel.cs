using Petronas.Model.Entities.Workflow;
using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateCommandAuthorizeModel : WorkflowStateCommandAuthorize, ICloneable
    {
        public WorkflowStateCommandAuthorizeModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public Guid NewRoleId { get; set; }

        public string NewRoleName { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateCommandAuthorizeModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}