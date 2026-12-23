using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class GetListEnterpriseChildrenByParentIdCommand : ICommand
    {
        public Guid OpuIdParent { get; set; }
    }
}
