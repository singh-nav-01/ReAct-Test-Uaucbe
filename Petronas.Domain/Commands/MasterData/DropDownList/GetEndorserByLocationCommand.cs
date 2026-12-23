using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetEndorserByLocationCommand : ICommand
    {
        public Guid? MdLocationId { get; set; }
    }
}
