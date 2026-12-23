using Petronas.Model.Entities;

namespace Petronas.Domain.Models.Workflow
{
    public class ActionItemWorkflowModel : ActionItem
    {
        public string Location { get; set; }
        public string FindingDetails { get; set; }
        public string ExactLocation { get; set; }
        public string DueDateDisplay { get; set; }
    }
}
