using Petronas.Model.Entities;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class UAUCInsightV2Dto
    {
        public Guid ReportId { get; set; }
        public DateTime? ObservationDateTime { get; set; }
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

        //HazardSubCategoryByType
        public Guid? ChecklistId { get; set; }
        public string ChecklistName { get; set; }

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

        public string CompanyOid { get; set; }
        public Guid? SponsoringDepartmentId { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string AiscObservationSource { get; set; }
    }
}
