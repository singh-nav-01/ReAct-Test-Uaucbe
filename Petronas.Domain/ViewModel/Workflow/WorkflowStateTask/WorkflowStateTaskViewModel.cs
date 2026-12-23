using System;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowStateTask
{
    public class WorkflowStateTaskViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string UrlForDetail { get; set; }

        public string RequiredAction { get; set; }

        public string CustomImplementation { get; set; }

        public Guid WorkflowStateId { get; set; }
    }
}
