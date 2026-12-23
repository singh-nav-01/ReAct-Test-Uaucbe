using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands
{
    public class DeleteAllByIdCommand<T> : ICommand<T>
    {
        public Guid[] Id { get; set; }
    }

    public class DeleteAllRolesByIdCommand : ICommand
    {
        public Guid[] Id { get; set; }
    }

    public class DeleteAllUsersByIdCommand : ICommand
    {
        public Guid[] Id { get; set; }
    }
}
