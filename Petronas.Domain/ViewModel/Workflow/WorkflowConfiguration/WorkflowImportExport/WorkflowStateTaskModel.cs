using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateTaskModel : Petronas.Model.Entities.Workflow.WorkflowStateTask, ICloneable
    {
        public WorkflowStateTaskModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public string EmailTemplateName { get; set; }

        public Guid? NewEmailTemplateId { get; set; }

        public new List<WorkflowStateTaskAuthorizeModel> WorkflowStateTaskAuthorizes { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateTaskModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}