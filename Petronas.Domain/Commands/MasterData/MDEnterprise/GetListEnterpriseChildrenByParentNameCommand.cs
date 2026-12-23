using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class GetListEnterpriseChildrenByParentNameCommand : ICommand
    {
        public string OpuNameParent { get; set; }
    }
}
