using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class UaucReportViewNotificationModel
    {
        public Guid Id { get; set; }

        public Guid WorkFlowHistoryId { get; set; }

        public string Observation { get; set; }

        public string HazardClassification { get; set; }

        public string Status { get; set; }

        public string LocationName { get; set; }

        public DateTime? IncidentDate { get; set; }

        public DateTime? InsertedAt { get; set; }

        public bool? IsMarkedAsRead { get; set; }

        public string Remark { get; set; }
    }
}
