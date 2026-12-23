using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class UpdateMDFiveStarTenantCommand : CreateMDFiveStarTenantCommand
    {
        public Guid Id { get; set; }
    }
}
