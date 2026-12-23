using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.RootCause
{
    public class GetRootCauseCommand : ICommand
    {
        public Guid? RootCauseId { get; set; }
        public string Name { get; set; }
        public string IsActive { get; set; }
    }
}
