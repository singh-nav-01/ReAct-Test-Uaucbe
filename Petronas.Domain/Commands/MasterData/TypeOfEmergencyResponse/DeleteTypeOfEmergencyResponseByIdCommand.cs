using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class DeleteTypeOfEmergencyResponseByIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
