using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands
{
    public class DeleteByIdCommand : ICommand
    {
        public DeleteByIdCommand()
        {
        }

        public DeleteByIdCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}
