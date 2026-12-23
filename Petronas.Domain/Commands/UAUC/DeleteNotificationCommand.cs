using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class DeleteNotificationCommand
    {
        public List<Guid> WorkFlowHistoryIds { get; set; }

        public List<bool?> IsDeleteNotifications { get; set; }
    }
}
