namespace Petronas.Workflow.UAUC.Models
{
    public class ActionItemWorkflowExecutionModel : Petronas.Model.Entities.ActionItem
    {
        public string Location { get; set; }
        public string FindingDetails { get; set; }
        public string ExactLocation { get; set; }
        public string DueDateDisplay { get; set; }
    }
}
