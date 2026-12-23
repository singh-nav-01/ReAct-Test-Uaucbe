using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData
{
    public class CreateTypeOfEmergencyResponseCommand : ICommand
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
