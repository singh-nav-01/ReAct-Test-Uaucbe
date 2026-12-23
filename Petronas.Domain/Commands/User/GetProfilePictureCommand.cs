using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class GetProfilePictureCommand : ICommand
    {
        public Guid UserId { get; set; }
    }
}
