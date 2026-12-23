using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class GetListEnterpriseByTypeMenuCommand : ICommand
    {
        public string EnterpriseByTypeMenu { get; set; }
    }
}
