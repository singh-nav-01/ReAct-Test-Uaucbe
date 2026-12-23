using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class GetMdEnterpriseTreeByEnterpriseCommand : ICommand
    {
        public Guid? EnterpriseId { get; set; }
        public bool ShouldGetActiveOnly { get; set; }
        public bool ShouldGetCurrentOpuOnly { get; set; }
    }
}
