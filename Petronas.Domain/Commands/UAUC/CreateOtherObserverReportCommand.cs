using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class CreateOtherObserverReportCommand : ICommand
    {
        public Guid? UserId { get; set; }
        public Guid ReportId { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsRegisterUser { get; set; }
        public string ReporterText { get; set; }
        public Guid? DepartmentId { get; set; }
    }
}
