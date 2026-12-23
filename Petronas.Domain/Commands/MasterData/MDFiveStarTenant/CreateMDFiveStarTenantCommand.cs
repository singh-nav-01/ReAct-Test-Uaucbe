using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData
{
    public class CreateMDFiveStarTenantCommand : ICommand
    {
        public string TenantName { get; set; }
        public bool IsActive { get; set; }
    }
}
