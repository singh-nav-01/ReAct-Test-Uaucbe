using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetUsersByRoleAndEnterpriseCommand : ICommand
    {
        public string RoleName { get; set; }
        public Guid EnterpriseId { get; set; }
        public Guid? LocationId { get; set; }
    }
}
