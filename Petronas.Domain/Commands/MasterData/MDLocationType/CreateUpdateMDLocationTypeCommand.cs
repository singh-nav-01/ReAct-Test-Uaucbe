using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDLocationType
{
    public class CreateUpdateMDLocationTypeCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsEdit { get; set; }
    }
}
