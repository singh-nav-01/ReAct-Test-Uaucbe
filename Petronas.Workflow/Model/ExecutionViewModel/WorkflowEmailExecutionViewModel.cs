using System;
using System.Collections.Generic;

namespace Petronas.Workflow.Model.ExecutionViewModel
{
    public class WorkflowEmailExecutionViewModel
    {
        public List<WorkflowActorExecutionViewModel> Actors { get; set; }

        public string CustomImplementation { get; set; }

        public string Body { get; set; }
        public string Subject { get; set; }
        public Guid? EmailTemplateId { get; set; }

        public string EmailTemplateName { get; set; }
    }
}
