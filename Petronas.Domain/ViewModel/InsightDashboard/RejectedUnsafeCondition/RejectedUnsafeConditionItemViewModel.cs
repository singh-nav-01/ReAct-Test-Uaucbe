using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class RejectedUnsafeConditionItemViewModel : BaseDataTableViewModel
    {
        [DataMember(Name = "rejectedBy")]
        public ObserverViewModel RejectedBy { get; set; }

        [DataMember(Name = "rejectedDate")]
        public DateTime? RejectedDate { get; set; }

        [DataMember(Name = "reasonForRejection")]
        public string ReasonForRejection { get; set; }
    }
}
