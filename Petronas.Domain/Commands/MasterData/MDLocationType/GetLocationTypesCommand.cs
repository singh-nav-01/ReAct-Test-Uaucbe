using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.MDLocationType
{
    public class GetLocationTypesCommand : ICommand
    {
        public bool IncludeInactive { get; set; }
    }
}
