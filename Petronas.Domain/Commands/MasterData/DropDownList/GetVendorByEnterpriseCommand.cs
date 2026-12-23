using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetVendorByEnterpriseCommand : ICommand
    {
        public Guid MdEnterpriseId { get; set; }
    }
}
