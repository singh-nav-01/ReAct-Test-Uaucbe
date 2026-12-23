using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportCreateCommand : ICommand
    {
        public Guid Id { get; set; }

        public int RunningNumber { get; set; }

        public string ReportNo { get; set; }

        public bool IsSubmitOwnReport { get; set; }

        public string Reporter { get; set; }
        public Guid? ReporterId { get; set; }

        public string ReassignReporter { get; set; }

        public string Department { get; set; }

        public DateTime? ObservationDateTime { get; set; }

        public string ObservationOnlyTime { get; set; }

        public List<Guid> LocationIds { get; set; }

        public string ExactLocation { get; set; }

        public string Observation { get; set; }

        public string HazardDescription { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public Guid CorrectionImmediateActionStatusId { get; set; }

        public string Status { get; set; }

        public string EndorserUserName { get; set; }
        public Guid? EndorserUserId { get; set; }

        public Guid? ResumptionAuthorityId { get; set; }

        public Guid? EndorserDepartmentId { get; set; }
        public Guid? ResumptionDepartmentId { get; set; }
        public string OtherChecklists { get; set; }

        public Guid WorkflowInstanceId { get; set; }

        public string WorkflowConfiguration { get; set; }

        public bool IsRegisteredUser { get; set; }

        public bool? StopWork { get; set; }

        public bool? PtwRelated { get; set; }
        public string PtwNumber { get; set; }

        public string ActionTaken { get; set; }

        public Guid CommandId { get; set; }

        public string CompanyActivityPerformed { get; set; }
        public string Company { get; set; }
        public Guid? SponsoringDepartmentId { get; set; }
        public string CompanyOid { get; set; }

        public Guid? MdSWACategoryId { get; set; }
        public Guid? LevelId { get; set; }

        public Guid? OrganizationId { get; set; }

        public List<Guid> ActivityIds { get; set; }
        public List<string> HazardClassifications { get; set; }

        public List<Guid> ChecklistIds { get; set; }

        public List<CheckListWithRemarkCommand> CheckListWithRemarks { get; set; }

        public bool IsProcessSafety { get; set; }

        public bool? IsFromMobile { get; set; }
        public bool? IsOfflineMode { get; set; }

        public int? NumberOfPeopleObserved { get; set; }

        public string ActivityPerformedBy { get; set; }

        public string Remark { get; set; }

        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool? IsProcessArea { get; set; }
        public List<Guid> LocationPdtIds { get; set; }
        public string ClosureRemark { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string AiscObservationSource { get; set; }
        public bool? IsHighPotential { get; set; }
        public string InvestigationRootCause { get; set; }
        public List<InvestigationDetail> InvestigationDetail { get; set; }
        public RootCauseCategory RootCauseCategory { get; set; }
        public Guid? TypeOfEmergencyResponseId { get; set; }
        public bool? IsResolveMySelf { get; set; }
    }

    public class InvestigationDetail
    {
        public Guid Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public int Order { get; set; }
    }

    public class RootCauseCategory
    {
        public string RootCause { get; set; }
        public string OthersRootCause { get; set; }
    }
}
