namespace Petronas.Domain.Commands
{
    public class GetHazardSubCategoryByTypeCommand : GetHazardByTypeCommand
    {
        public string ParentChecklistName { get; set; }
    }
}
