using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class UpdateTypeOfEmergencyResponseCommand : ICommand
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
