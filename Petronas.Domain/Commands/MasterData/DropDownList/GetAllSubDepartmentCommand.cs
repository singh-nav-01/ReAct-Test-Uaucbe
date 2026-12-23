using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetAllSubDepartmentCommand : ICommand
    {
        public Guid? EnterpriseId { get; set; }
    }
}
