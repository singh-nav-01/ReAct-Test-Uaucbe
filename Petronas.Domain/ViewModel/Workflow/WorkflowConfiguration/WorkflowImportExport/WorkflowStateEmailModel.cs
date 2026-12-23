using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowStateEmailModel : Petronas.Model.Entities.Workflow.WorkflowStateEmail, ICloneable
    {
        public WorkflowStateEmailModel()
        {
            NewId = Guid.NewGuid();
        }

        public Guid NewId { get; set; }

        public string EmailTemplateName { get; set; }

        public Guid? NewEmailTemplateId { get; set; }

        public new List<WorkflowStateTaskAuthorizeModel> WorkflowStateTaskAuthorizes { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowStateEmailModel)MemberwiseClone();
            cloneObj.NewId = Guid.NewGuid();
            return cloneObj;
        }
    }
}