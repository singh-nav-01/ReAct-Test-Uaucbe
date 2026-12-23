using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class GetWorkflowInformationCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
