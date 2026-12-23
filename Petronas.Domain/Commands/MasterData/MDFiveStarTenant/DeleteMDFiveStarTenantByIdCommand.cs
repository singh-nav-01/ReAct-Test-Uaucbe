using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class DeleteMDFiveStarTenantByIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
