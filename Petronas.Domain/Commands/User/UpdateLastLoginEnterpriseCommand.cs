using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class UpdateLastLoginEnterpriseCommand : ICommand
    {
        public Guid? LastLoginEnterpriseId { get; set; }
    }
}
