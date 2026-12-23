using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDCheckList
{
    public class GetAllCheckListByEnterpriseIdCommand : ICommand
    {
        public Guid EnterpriseId { get; set; }
        public string ObservationType { get; set; }
    }
}
