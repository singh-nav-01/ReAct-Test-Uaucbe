using Petronas.Core.Helpers.CustomAttributes;
using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PendingForEndorsementByPIItemViewModel : BaseDataTableViewModel
    {
        public DateTime? SubmittedDate { get; set; }

        [DataMember(Name = "pendingForNumberOfDays")]
        [ExcelHeader("Pending For Number Of Days")]
        public int PendingForNumberOfDays
        {
            get
            {
                if (SubmittedDate == null) return 0;

                return (int)(DateTime.Today - SubmittedDate.Value).TotalDays;
            }
        }
    }
}
