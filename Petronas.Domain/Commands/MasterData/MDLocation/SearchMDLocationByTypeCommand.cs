using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDLocation
{
    public class SearchMDLocationByTypeCommand : ICommand
    {
        public Guid? Id { get; set; }
        public Guid? OpuId { get; set; }
        public string Type { get; set; }
        public bool IsFilterCurrentUserOpu { get; set; }
    }
}
