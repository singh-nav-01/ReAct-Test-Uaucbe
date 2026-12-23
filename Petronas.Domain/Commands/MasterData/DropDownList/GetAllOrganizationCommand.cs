using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetAllOrganizationCommand : ICommand
    {
        public Guid? UAUCReportId { get; set; }
    }
}
