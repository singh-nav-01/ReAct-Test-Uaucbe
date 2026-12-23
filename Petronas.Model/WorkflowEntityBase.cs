namespace Petronas.Model
{
    public class WorkflowEntityBase : EntityBase, IWorkflowStatus
    {
        public string Status { get; set; }
    }
}
