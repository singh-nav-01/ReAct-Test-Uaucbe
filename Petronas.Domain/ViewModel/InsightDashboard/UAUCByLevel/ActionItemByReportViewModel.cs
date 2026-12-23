using Petronas.Core.Common;
using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class ActionItemByReportViewModel
    {
        public Guid Id { get; set; }
        public Guid ReportId { get; set; }
        public string ReportRefNo { get; set; }
        public int RunningNumber { get; set; }

        [DataMember(Name = "refNo")]
        public string RefNo
        {
            get
            {
                return string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, ReportRefNo, RunningNumber);
            }
        }

        [DataMember(Name = "description")]
        public string Description { get; set; }

        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "dueDate")]
        public DateTime? DueDate { get; set; }

        [DataMember(Name = "hasBeenOverdueFor")]
        public string HasBeenOverdueFor
        {
            get
            {
                if (this.DueDate != null)
                {
                    if (this.DueDate >= DateTime.Today)
                        return "";

                    return (DateTime.Today - this.DueDate.Value).Days + " day(s)";
                }

                return "";
            }
        }

        [DataMember(Name = "actionParty")]
        public ObserverViewModel ActionParty { get; set; }

        [DataMember(Name = "actionVerifier")]
        public ObserverViewModel ActionVerifier { get; set; }
    }
}
