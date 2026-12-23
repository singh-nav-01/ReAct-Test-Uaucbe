using Petronas.Domain.ViewModel;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class UAUCInsightDto
    {
        public UAUCInsightDto()
        {
        }

        public Guid ReportId { get; set; }
        public string Status { get; set; }
        public DateTime? ObservationDateTime { get; set; }
        public bool? IsHideForUAUC { get; set; }
        public bool IsStaff { get; set; }
        public Guid? LocationId { get; set; }
        public Guid OpuId { get; set; }
        public Guid? BuId { get; set; }
        #region Pd&T
        public Guid? LocationPdtId { get; set; }
        public Guid? OpuPdtId { get; set; }
        public Guid? BuPdtId { get; set; }
        #endregion

        //GetPotentialIncidentDetailChartHandler
        //public string OpuName { get; set; }

        // GetHazardHandler
        //public string ChecklistName { get; set; }
        public string HazardClassification { get; set; }

        // GetNearRepeatInReportedUAUCHandler
        //public string HazardClassification { get; set; }
        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsSafeAct { get; set; }
        public int? Rid { get; set; }
        public byte? Duplicate { get; set; }

        // GetPotentialZetoViolationsHandler
        public Guid? PotentialZetoId { get; set; }
        public string ZetoDescription { get; set; }
        public bool HasZetoImage { get; set; }
        public bool HasMiscZetoImage { get; set; }
        public bool IsActiveMisc { get; set; }

        // GetProbableIncidentHandler
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }

        // GetQualityCheckingHandler
        public bool? PoorQuality { get; set; }

        // GetStopWorkAuthoritiesHandler
        public bool? StopWork { get; set; }
        public Guid? LevelId { get; set; }
        public string LevelName { get; set; }
        public Guid? SwaCategoryId { get; set; }
        public string PtwRelated { get; set; }
        public string StopWorkCategory { get; set; }
        public string StopWorkCategoryColorCode { get; set; }

        public string LocationName { get; set; }
        public string Observation { get; set; }

        // GetHazardHandler
        //public Guid ChecklistId { get; set; }
        public IEnumerable<Guid?> ParentChecklistIds { get; set; } //GetHazardCategoryTablesHandler
        public Guid? ParentChecklistId { get; set; }
        public string ParentChecklistName { get; set; }
        public string MutiParentChecklistIds { get; set; }
        public string MutiParentChecklistNames { get; set; }
        public string ParentChecklistColorCode { get; set; }

        // GetPotentialColumnChartForOpuHandler
        public string People { get; set; }
        public string Entity { get; set; }
        public string Issue { get; set; }
        public string SpecLocation { get; set; }
        public string Activity { get; set; }
        public string CategoryType { get; set; }
        public string CategoryName { get; set; }

        // GetUAUCByLevelTabHandler
        //public List<string> ActionItemStatuses { get; set; }
        public List<DateTime> DueDates { get; set; }
        public int CountActionItems { get; set; }

        // GetIssuesInSafeObservationHandler
        public UAUCAnalyticSafe AnalyticSafe { get; set; }
        //public string Act1 { get; set; }
        //public string Act2 { get; set; }
        //public string Act3 { get; set; }
        //public string Act4 { get; set; }
        //public string Act5 { get; set; }
        //public string Act6 { get; set; }
        //public string Act7 { get; set; }
        //public string Act8 { get; set; }
        //public string Act9 { get; set; }
        //public string Act10 { get; set; }

        // GetPendingForEndorsementByPotentialIncidentColumnLineChartHandler
        public DateTime? SubmittedDate { get; set; }

        // GetNearMissHandler
        public bool? IsNearMissAnalytic { get; set; }
        public bool? IsNearMiss { get; set; }

        // GetTopActivitiesHandler
        public string ActivityNames { get; set; }
        public string ActivityName { get; set; }

        public byte? UniquelyRejected { get; set; }

        public int ReportCount { get; set; }

        //UAUCAnalyticSubcategory
        public string LopcCategory { get; set; }

        public string FireCategory { get; set; }

        public string FireCauses { get; set; }

        public string LopcSubcategories { get; set; }

        public bool IsWFH { get; set; } // Filter work from home record
        public string CompanyOid { get; set; }
        public Guid? SponsoringDepartmentId { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string AiscObservationSource { get; set; }
        public string Reporter { get; set; }
        public Guid? ReporterId { get; set; }
        public string ActivityPerformedBy { get; set; }
        public string OracleCompanyName { get; set; }
    }

    public class UAUCInsightTrendSpikeDto
    {
        public DateTime? ObservationDateTime { get; set; }
        public string TrendSpikesType { get; set; }
        public Guid? ParentChecklistId { get; set; }
        public Guid OpuId { get; set; }
        public Guid? LocationId { get; set; }
        public int UAUCCount { get; set; }
    }

    public interface ICountModel
    {
        DateTime? Date { get; set; }
        int Count { get; set; }
    }

    public class UAUCInsightDateGroupDto : ICountModel
    {
        public DateTime? Date { get; set; }
        public int Count { get; set; }
    }

    public class UAUCInsightIncidentGroupDto
    {
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }
        public int Count { get; set; }
    }

    public class UAUCInsightIncidentDateGroupDto : ICountModel
    {
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }
        public DateTime? Date { get; set; }
        public int Count { get; set; }
    }

    public class UAUCInsightDateBUGroupDto : ICountModel
    {
        public DateTime? Date { get; set; }
        public int Count { get; set; }
        public Guid? BuId { get; set; }
    }

    public class UAUCInsightDateOpuGroupDto : ICountModel
    {
        public DateTime? Date { get; set; }
        public int Count { get; set; }
        public Guid? OpuId { get; set; }
    }

    public class UAUCInsightDateTypeGroupDto : ICountModel
    {
        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsSafeAct { get; set; }

        public DateTime? Date { get; set; }
        public int Count { get; set; }
        public string Status { get;set; }
    }

    public class UAUCInsightSearchDto
    {
        public Guid Id { get; set; }
        public string ReportNo { get; set; }
        public DateTime? ObservationDateTime { get; set; }
        public string Site { get; set; }
        public string Observation { get; set; } // SearchNearRepeatHandler
        public string TypeOfSubmission { get; set; } // SearchNearRepeatHandler
        public ObserverViewModel ObserverInsertedBy { get; set; }
        public ObserverViewModel ObserverReporterId { get; set; }
        public ObserverViewModel ObserverReporter { get; set; }
        public string CorrectionImmediateAction { get; set; }
        public string ParentChecklistNames { get; set; }
        public IEnumerable<Guid?> ParentChecklistIds { get; set; }
        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsSafeAct { get; set; }
        public bool? StopWork { get; set; } // SearchStopWorkAuthoritiesHandler
        public Guid? LevelId { get; set; } // SearchStopWorkAuthoritiesHandler
        public Guid? SwaCategoryId { get; set; } // SearchStopWorkAuthoritiesHandler
        public bool? PtwRelated { get; set; } // SearchStopWorkAuthoritiesHandler
        public Guid? PotentialZetoId { get; set; } // SearchZetoViolationsHandler
        public string ZetoDescription { get; set; } // SearchZetoViolationsHandler
        public Guid? PotentialIncidentId { get; set; }
        public string PotentialIncidentDescription { get; set; }
        public int? Rid { get; set; } // SearchNearRepeatHandler
        public bool? IsHideForUAUC { get; set; }
        public byte? Duplicate { get; set; } // SearchNearRepeatHandler
        public Guid? LocationId { get; set; } // SearchNearRepeatHandler
        public string LocationName { get; set; }
        public bool HasMiscZetoImage { get; set; }
        public bool IsActiveMisc { get; set; }

        // Addition Fields
        public string Status { get; set; }
        public Guid? OpuId { get; set; }
        public string OpuName { get; set; }
        public Guid? BuId { get; set; }
        public string BuName { get; set; }

        #region Pd&T
        public Guid? LocationPdtId { get; set; }
        public Guid? OpuPdtId { get; set; }
        public Guid? BuPdtId { get; set; }
        #endregion

        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }
        public bool? PoorQuality { get; set; }

        public UAUCReport Report { get; set; }

        // GetUAUCByLevelTabHandler
        public IEnumerable<ActionItem> SubmittedActionItems { get; set; }
        public bool HasActionItem { get; set; }
        public string Endorser { get; set; }

        // SearchNearMissHandler
        public bool? IsNearMiss { get; set; }
        public bool? IsNearMissAnalytic { get; set; }
        public UAUCAnalyticSafe AnalyticSafe { get; set; }

        public string Level { get; set; }
        public string SwaCategory { get; set; }

        // Search TopActivities
        public string ActivityNames { get; set; }

        public string LopcCategory { get; set; }
        public string FireCategory { get; set; }
        public string LopcSubcategories { get; set; }
        public string FireCauses { get; set; }

        // SearchPendingForEndorsementByPIHandler
        public DateTime? SubmittedDate { get; set; }

        // SearchRejectedUnsafeConditionHandler
        public ObserverViewModel RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string ReasonForRejection { get; set; }
        public bool IsWFH { get; set; }
        public bool IsStaff { get; set; }
        public string CompanyOid { get; set; }
        public Guid? SponsoringDepartmentId { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string AiscObservationSource { get; set; }
        public string IncidentCategory { get; set; } //topic - leia dashboard
    }
}
