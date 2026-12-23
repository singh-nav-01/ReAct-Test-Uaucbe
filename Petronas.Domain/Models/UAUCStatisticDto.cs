using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class UAUCStatisticDto
    {
        public UAUCStatisticDto()
        {
        }

        public Guid ReportId { get; set; }
        public string Status { get; set; }
        public DateTime? ObservationDateTime { get; set; }
        public Guid? LocationId { get; set; }
        public Guid OpuId { get; set; }
        public Guid? BuId { get; set; }
        #region Pd&T
        public Guid? LocationPdtId { get; set; }
        public Guid? OpuPdtId { get; set; }
        public Guid? BuPdtId { get; set; }
        #endregion
        public string OganizationLevel { get; set; }
        //public Guid OrganizationId { get; set; }
        //public Guid? MdEnterprisePdtId { get; set; }
        public string Reporter { get; set; }
        public bool IsSubmitOwnReport { get; set; }

        public string Department { get; set; }

        //GetTrendSpikeColumnChartHandler
        public string TrendSpikesType { get; set; }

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
        public bool? IsHideForUAUC { get; set; }
        public bool IsWFH { get; set; }
        public bool IsNearMiss { get; set; }
        public int? Rid { get; set; }

        // GetPotentialZetoViolationsHandler
        public Guid? PotentialZetoId { get; set; }
        public string ZetoDescription { get; set; }
        public bool HasZetoImage { get; set; }

        // GetProbableIncidentHandler
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }

        // GetQualityCheckingHandler
        public bool? PoorQuality { get; set; }

        // GetStopWorkAuthoritiesHandler
        public bool? StopWork { get; set; }
        public string StopWorkCategory { get; set; }
        public string StopWorkCategoryColorCode { get; set; }

        public string LocationName { get; set; }
        public string Observation { get; set; }

        // GetHazardHandler
        //public Guid ChecklistId { get; set; }
        //public IEnumerable<Guid?> ParentChecklistIds { get; set; }
        public Guid? ParentChecklistId { get; set; }
        public string ParentChecklistName { get; set; }
        public string ParentChecklistColorCode { get; set; }

        // GetPotentialColumnChartForOpuHandler
        public string People { get; set; }
        public string Entity { get; set; }
        public string Issue { get; set; }
        public string SpecLocation { get; set; }
        public string Activity { get; set; }
        public bool IsStaff { get; set; }

        public Guid? ReporterId { get; set; }

        //department
        public Guid? SponsoringDepartmentId { get; set; }
        public string SponsoringDepartmentName { get; set; }
        public string CompanyOid { get; set; }
        public string OracleCompanyName { get; set; }

        //sub-department
        public Guid? SubDepartmentId { get; set; }
        public string SubDepartmentName { get; set; }

        public string ReportNo { get; set; }
        public string CorrectionImmediateAction { get; set; }
        public bool HasImage { get; set; }

        public bool? IsFromMobile { get; set; }
        public bool? IsGeneratedByPublicForm { get; set; }
    }

    //public interface ICountModel
    //{
    //    DateTime? Date { get; set; }
    //    int Count { get; set; }
    //}

    public class UAUCStatisticDateGroupDto : ICountModel
    {
        public DateTime? Date { get; set; }
        public int Count { get; set; }
    }

    public class UAUCStatisticIncidentGroupDto
    {
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }
        public int Count { get; set; }
    }

    public class UAUCStatisticIncidentDateGroupDto : ICountModel
    {
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }
        public DateTime? Date { get; set; }
        public int Count { get; set; }
    }

    public class UAUCStatisticDateBUGroupDto : ICountModel
    {
        public DateTime? Date { get; set; }
        public int Count { get; set; }
        public Guid? BuId { get; set; }
    }

    public class UAUCStatisticDateOpuGroupDto : ICountModel
    {
        public DateTime? Date { get; set; }
        public int Count { get; set; }
        public Guid? OpuId { get; set; }
    }

    public class UAUCStatisticDateTypeGroupDto : ICountModel
    {
        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsSafeAct { get; set; }

        public DateTime? Date { get; set; }
        public int Count { get; set; }
    }

    public class UAUCStatisticSearchDto
    {
        public Guid Id { get; set; }
        public string ReportNo { get; set; }
        public DateTime? ObservationDateTime { get; set; }
        public string Site { get; set; }
        public string Observation { get; set; } // SearchNearRepeatHandler
        public ObserverViewModel Observer { get; set; }
        public string CorrectionImmediateAction { get; set; }
        public string ParentChecklistName { get; set; }
        public IEnumerable<Guid?> ParentChecklistIds { get; set; }
        public bool? StopWork { get; set; } // SearchStopWorkAuthoritiesHandler
        public Guid? PotentialZetoId { get; set; } // SearchZetoViolationsHandler
        public string ZetoDescription { get; set; } // SearchZetoViolationsHandler
        public int? Rid { get; set; } // SearchNearRepeatHandler
        public Guid? LocationId { get; set; } // SearchNearRepeatHandler

        // Addition Fields
        public string Status { get; set; }
        public Guid OpuId { get; set; }
        public Guid? BuId { get; set; }

        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }
        public bool? PoorQuality { get; set; }

        public string Issue { get; set; }
        public string Entity { get; set; }
        public string SpecLocation { get; set; }
        public string Activity { get; set; }
        public string People { get; set; }
    }

    public class RangeDaysByMonthModel
    {
        public int StartDay { get; set; }
        public int EndDay { get; set; }
    }

    public class SearchCriteriaModel
    {
        [ExcelHeader("Search Field", 10)]
        public string SearchField { get; set; }

        [ExcelHeader("Search Value", 10)]
        public string SearchValue { get; set; }
    }

    public class UAUCStatisticSearchEnterprise
    {
        public Guid LocationId { get; set; }
        public Guid MDEnterpriseId { get; set; }
        public IEnumerable<Guid> ListEnterpriseId { get; set; }
        public Guid UserId { get; set; }
        public IEnumerable<Guid> ListUserId { get; set; }
    }
}
