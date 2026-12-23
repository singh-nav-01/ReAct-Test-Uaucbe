using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class EventGridEnterpriseSubscriptionCommand : ICommand
    {
        public string Data { get; set; }
        public string Subject { get; set; }
        public string SubjectEventType { get; set; }
        public string Log { get; set; }

    }
}
