using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class RemarkReadNotificationCommand
    {
        public List<Guid> WorkFlowHistoryIds { get; set; }
        public List<bool?> IsRemarkReadNotifications { get; set; }
    }
}
