namespace Petronas.Domain.Commands.MasterData.MDOrganization
{
    public class SearchMdOrganizationCommand : SearchCommand
    {
        public string OrganizationName { get; set; }
        public string Description { get; set; }
        public string OrganizationType { get; set; }
        public string IsActiveOrganization { get; set; }
    }
}
