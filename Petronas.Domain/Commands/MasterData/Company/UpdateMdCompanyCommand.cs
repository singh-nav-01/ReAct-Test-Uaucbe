using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class UpdateMdCompanyCommand: CreateMdCompanyCommand
    {
        public Guid Id { get; set; }
    }
}
