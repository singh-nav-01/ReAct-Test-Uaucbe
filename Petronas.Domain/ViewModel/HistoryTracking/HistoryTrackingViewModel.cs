using System;

namespace Petronas.Domain.ViewModel.HistoryTracking
{
    public class HistoryTrackingViewModel
    {
        public Guid Id { get; set; }
        public string ObjectName { get; set; }
        public string SubObjectName { get; set; }
        public string PropertyName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public DateTime InsertedAtDate { get; set; }
        public string InsertedAt
        {
            get
            {
                return InsertedAtDate.ToString("MM/dd/yyyy hh:mm tt");
            }
        }
        public string Action { get; set; }
        public string ActionBy { get; set; }
        public string Remarks { get; set; }
    }
}