using Petronas.Core.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("NearMissReport")]
    [Serializable]
    public class NearMissReport : EntityBase
    {
        public int RunningNumber { get; set; }

        [NotMapped]
        public string NearMissReportNo
        {
            get
            {
                var reportNo = UAUCReport != null ? UAUCReport.ReportNo : Constant.System.SystemGeneratedOnSave;
                return !reportNo.Equals(Constant.System.SystemGeneratedOnSave)
                    ? string.Format(Constant.UAUC.ReferenceNoFormat.NearMissReportNo, reportNo, RunningNumber)
                    : Constant.System.SystemGeneratedOnSave;
            }
        }

        public Guid UAUCReportId { get; set; }

        [ForeignKey("UAUCReportId")]
        public virtual UAUCReport UAUCReport { get; set; }

        [MaxLength(255)]
        public string Q1 { get; set; }

        [MaxLength(255)]
        public string Q2 { get; set; }

        [MaxLength(255)]
        public string Q3 { get; set; }
        [MaxLength(255)]
        public string Q4 { get; set; }

        [MaxLength(255)]
        public string Q5 { get; set; }

        [MaxLength(255)]
        public string RootCause { get; set; }

        [MaxLength(4000)]
        public string RootCauseCategory { get; set; }

        [MaxLength(255)]
        public string OtherRootCauses { get; set; }

        public bool? IsHighPotential { get; set; }

        public bool IsFinished { get; set; }

        public Guid? GeneratedIncidentId { get; set; }

        [MaxLength(255)]
        public string GeneratedIncidentNo { get; set; }

        public Guid WorkflowInstanceId { get; set; }

        public virtual ICollection<NearMissRootCauseCategory> NearMissRootCauseCategories { get; set; }

        [NotMapped]
        public string ObjectName
        {
            get
            {
                return NearMissReportNo;
            }
        }
    }
}
