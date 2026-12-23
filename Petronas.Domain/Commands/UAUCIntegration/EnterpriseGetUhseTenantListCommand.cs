using Petronas.Core.Command;

namespace Petronas.Domain.Commands.UAUCIntegration
{
    public class EnterpriseGetUhseTenantListCommand : ICommand
    {
        public bool IsFirstTime { get; set; }
    }
}
