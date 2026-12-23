using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetAllSponsoringDepartmentCommand : ICommand
    {
        public Guid? UAUCReportId { get; set; }
        public Guid? EnterpriseId { get; set; }
    }
}
