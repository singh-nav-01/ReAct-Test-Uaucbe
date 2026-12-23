using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetResumptionAuthorityByLocationCommand : ICommand
    {
        public Guid? MdLocationId { get; set; }
    }
}
