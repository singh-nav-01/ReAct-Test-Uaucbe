using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportSearchCommand : SearchCommand
    {
        public UAUCReportSearchCommand()
        {
            SponsoringDepartmentId = new List<Guid>();
            CompanyOids = new List<string>();
            LocationIds = new List<Guid>();
            LocationPdtIds = new List<Guid>();
        }

        public DateTime? ReportLogDate { get; set; }

        public string Reporter { get; set; }

        public Guid? ObserverCategoryId { get; set; }

        public string uaucReference { get; set; }

        public string ReportNo { get; set; }

        public string Observation { get; set; }

        public string ReportStatus { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string HazardClassificationId { get; set; }

        public List<Guid> RootCauseIds { get; set; }

        public List<Guid> ChecklistIds { get; set; }

        public List<Guid> LocationIds { get; set; }

        public bool IsExport { get; set; }

        public Guid? DepartmentId { get; set; }

        public List<Guid> SponsoringDepartmentId { get; set; }
        public List<string> CompanyOids { get; set; }

        public bool? ProcessSafety { get; set; }

        public string ReporterType { get; set; }

        public string CredentialSource { get; set; }

        public bool? StopWork { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public bool? EndorserOnly { get; set; }

        public Guid? EndorserUserId { get; set; }

        public Guid? InsertedById { get; set; }

        public int LimitReport { get; set; } = 30000;
        public List<Guid> LocationPdtIds { get; set; }
        public List<Guid> SubDepartmentIds { get; set; }
        public bool? IsNearRepeat { get; set; }
        public List<string> ActionItemStatuses { get; set; }
        public List<string> ListStatus { get; set; }
        public string ReportChannel { get; set; }
        public bool? IsResolveMySelf { get; set; }
    }
}
