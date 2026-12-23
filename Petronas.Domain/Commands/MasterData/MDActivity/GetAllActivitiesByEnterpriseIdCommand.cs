using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDActivity
{
    public class GetAllActivitiesByEnterpriseIdCommand : ICommand
    {
        public Guid EnterpriseId { get; set; }
    }
}
