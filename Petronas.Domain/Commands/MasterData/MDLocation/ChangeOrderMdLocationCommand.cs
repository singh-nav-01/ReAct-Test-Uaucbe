using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDLocation
{
    public class ChangeOrderMdLocationCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Direction { get; set; }
    }
}
