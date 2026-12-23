using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class DeleteMdCompanyByIdCommand: ICommand
    {
        public Guid Id { get; set; }
    }
}
