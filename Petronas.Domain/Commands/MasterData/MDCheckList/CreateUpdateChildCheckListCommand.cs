using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDCheckList
{
    public class CreateUpdateChildCheckListCommand : ICommand
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid? ParentId { get; set; }
        public string Type { get; set; }
        public bool? IsActive { get; set; }
        public string SapuraEnergyCategory { get; set; }
        public string VelestoCategory { get; set; }
    }
}
