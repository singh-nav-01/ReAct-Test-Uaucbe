using Petronas.Core.Common;
using Petronas.Model.NotMapping.HistoryTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Logger("Finding")]
    [Table("Finding")]
    [Serializable]
    public class Finding : EntityBase, ISingleEnterpriseBase, IHistoryTracker, IWorkflowStatus
    {
        public int RunningNumber { get; set; }

        [NotMapped]
        public string FindingNumber
        {
            get
            {
                return !string.IsNullOrWhiteSpace(UAUCReport.ReportNo) &&
                       UAUCReport.ReportNo != Constant.System.SystemGeneratedOnSave
                    ? string.Format(Constant.UAUC.ReferenceNoFormat.FindingNo, UAUCReport.ReportNo, RunningNumber)
                    : Constant.System.SystemGeneratedOnSave;
            }
        }

        public Guid UAUCReportId { get; set; }

        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        [Logger("Finding Category", false)]
        [ForeignKeyLogger("MDFindingCategory", "Name")]
        public Guid FindingCategoryId { get; set; }

        [Logger("Finding Details")]
        public string FindingDetails { get; set; }

        [NotMapped]
        public int ExcelNumber { get; set; }

        public Guid WorkflowInstanceId { get; set; }

        public Guid MDEnterpriseId { get; set; }

        public virtual ICollection<ActionItem> ActionItems { get; set; }

        [NotMapped]
        public string ObjectName
        {
            get
            {
                return FindingNumber;
            }
        }
        [NotMapped]
        public IHistoryTracker ParentObject
        {
            get
            {
                return UAUCReport;
            }
        }

        public string Status { get; set; }
    }
}
