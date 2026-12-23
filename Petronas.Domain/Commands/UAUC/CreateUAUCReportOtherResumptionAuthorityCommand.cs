using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class CreateUAUCReportOtherResumptionAuthorityCommand : ICommand
    {
        public Guid UserId { get; set; }
        public Guid UAUCReportId { get; set; }

        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid? DepartmentId { get; set; }
    }
}
