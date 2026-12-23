using Petronas.Core.Command;

namespace Petronas.Domain.Commands
{
    public class GetOrganizationTreeCommand : ICommand
    {
        public string NameDashboard { get; set; }
    }
}
