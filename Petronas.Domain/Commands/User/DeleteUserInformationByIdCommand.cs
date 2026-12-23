using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class DeleteUserInformationByIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
