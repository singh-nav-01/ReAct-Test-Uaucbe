using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class ExportUaucReportFilterModel
    {
        public ExportUaucReportFilterModel()
        {
            OtherObservers = new List<OtherObserverInfoModel>();
            Checklists = new List<string>();
            ParentChecklists = new List<string>();
        }

        public Guid Id { get; set; }
        public string ReportNo { get; set; }
        public string Observation { get; set; }
        public string HazardClassification { get; set; }
        public string Reporter { get; set; }
        public string EmailReporter { get; set; }
        public bool IsSafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsUnsafeAct { get; set; }
        public bool IsWFH { get; set; }
        public bool IsStaff { get; set; }
        public string ExactLocation { get; set; }
        public string Department { get; set; }
        public Guid? SponsoringDepartmentId { get; set; }
        public string SponsoringDepartment { get; set; }
        public string CompanyOid { get; set; }
        public string OracleCompanyName { get; set; }
        public string ActivityPerformedBy { get; set; }
        public string Activity { get; set; }
        public DateTime? ObservationDateTime { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public string Status { get; set; }
        public bool IsProcessSafety { get; set; }
        public Guid? LocationId { get; set; }
        public string LocationName { get; set; }
        public string ParentLocation { get; set; }
        public string HazardDescription { get; set; }
        public string CorrectionImmediateAction { get; set; }
        public string EndorserUserName { get; set; }
        public Guid? EndorserUserId { get; set; }
        public bool? StopWork { get; set; }
        public string ActionTaken { get; set; }
        public string TypeOfSubmission { get; set; }
        public IEnumerable<OtherObserverInfoModel> OtherObservers { get; set; }
        public string Checklist { get; set; }
        public List<string> Checklists { get; set; }
        public List<string> ParentChecklists { get; set; }

        public DateTime? InsertedAt { get; set; }
        public string ClosureRemark { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string SubDepartment { get; set; }
        public string ActionItemId { get; set; }
        public string ActionItemDescription { get; set; }
        public string ActionItemStatus { get; set; }
        public string ActionItemDueDate { get; set; }
        public string ActionItemParty { get; set; }
        public string ActionItemVerifier { get; set; }
        public string ActionItemPriority { get; set; }
        public string ParentChecklistNames { get; set; }
        public string Company { get; set; }
        public Guid MdEnterpriseId { get; set; }
        public Guid? LocationPdtId { get; set; }
        public bool? IsResolveMySelf { get; set; }
        public string ObserverEmail { get; set; }
        public bool? IsGeneratedByPublicForm { get; set; }
        public bool? IsFromMobile { get; set; }
    }

    public class OtherObserverInfoModel
    {
        public string DisplayName { get; set; }
        public bool IsRegisterUser { get; set; }
        public string Email { get; set; }
    }

    public class UaucReportCheclistModel
    {
        public Guid ReportId { get; set; }
        public string ChecklistName { get; set; }
    }
}
