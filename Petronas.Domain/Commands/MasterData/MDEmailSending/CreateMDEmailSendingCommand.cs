using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDEmailSending
{
    public class CreateMDEmailSendingCommand : ICommand
    {
        public Guid Id { get; set; }
        public string SendingTime { get; set; }
        public string HourPeriods { get; set; }
        public Guid MDEnterpriseId { get; set; }
        public bool IsActive { get; set; }
    }
}
