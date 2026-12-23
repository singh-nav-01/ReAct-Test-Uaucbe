using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class GetListEnterpriseByNameCommand : ICommand
    {
        public string OpuNameParent { get; set; }
    }
}
