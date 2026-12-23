using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class EdhModel
    {
        public EdhPagingModel Paging { get; set; }
        public DataEdhModel Data { get; set; }
    }

    #region EHD Incident
    public class EdhIncidentModel
    {
        public Guid Id { get; set; }
        public string IncidentNo { get; set; }
        public string IncidentTitle { get; set; }
        public string IncidentDescription { get; set; }
        public DateTime IncidentDateTime { get; set; }

        public string LocationName { get; set; }
        public string LocationAcronymName { get; set; }
        public string OpuName { get; set; }
        public string OpuAcronymName { get; set; }
        public IEnumerable<string> IncidentTypes { get; set; }
        public string Status { get; set; }
    }
    #endregion

    public class EdhPagingModel
    {
        public string Next { get; set; }
    }

    public class DataEdhModel
    {
        public DataEdhModel()
        {
            OPUs = new List<OpuEdhModel>();
        }

        public List<OpuEdhModel> OPUs { get; set; }
    }

    public class OpuEdhModel
    {
        public OpuEdhModel()
        {
            Locations = new List<LocationEdhModel>();
        }

        //public int OPUSK { get; set; }
        //public Guid OPUId { get; set; }
        public string Name { get; set; }
        public string AcronymName { get; set; }
        //public string Description { get; set; }
        //public Guid? EnterpriseParentId { get; set; }
        //public Guid? EnterpriseTypeId { get; set; }
        //public Guid? CountryId { get; set; }
        //public bool? IsPerformanceReportRequired { get; set; }
        //public bool IsDomestic { get; set; }
        //public string ColorCode { get; set; }
        //public bool? IsRoleByLocation { get; set; }

        public List<LocationEdhModel> Locations { get; set; }
    }

    public class LocationEdhModel
    {
        //public int LocationSK { get; set; }
        //public Guid LocationId { get; set; }
        public string Name { get; set; }
        public string AcronymName { get; set; }
        //public string Description { get; set; }
        //public bool IsOnShore { get; set; }
        //public bool? IsPerformanceReportRequired { get; set; }
        //public Guid? IntegratedLocationId { get; set; }
        //public Guid? LocationParentId { get; set; }
        //public Guid? LocationTypeId { get; set; }
        //public Guid? MDEnterpriseId { get; set; }
        //public string ImsComcenEmails { get; set; }

        public List<IncidentEdhModel> Incidents { get; set; }
    }

    public class IncidentEdhModel
    {
        public IncidentEdhModel()
        {
            Investigations = new List<InvestigationEdhModel>();
        }

        public Guid Id { get; set; }
        public string IncidentNo { get; set; }
        public string IncidentTitle { get; set; }
        public string IncidentDescription { get; set; }
        //public string iHSE_ID { get; set; }
        //public string iHSE_IncidentNo { get; set; }
        //public bool? IsIntegrationFailed { get; set; }
        public DateTime IncidentDateTime { get; set; }
        //public DateTime? SubmittedAt { get; set; }
        //public Guid? LocationId { get; set; }
        //public string ExactLocationText { get; set; }
        //public Guid? TierDeclaredId { get; set; }
        //public string ReportedBy { get; set; }
        //public DateTime ReportedAt { get; set; }
        //public bool IsRecordable { get; set; }
        //public string HSEExecutiveId { get; set; }
        //public string LocationRoot { get; set; }
        //public Guid? InvestigationApproverId { get; set; }
        //public DateTime? InvestigationApproveDateTime { get; set; }
        //public Guid WorkflowInstanceId { get; set; }
        //public bool IsNearMiss { get; set; }
        //public int InitialRating { get; set; }
        //public bool IsHighPotential { get; set; }
        //public string RecoveredVolume { get; set; }
        //public bool IsBombThreat { get; set; }
        //public bool IsCommunityDisturbance { get; set; }
        //public bool IsFlood { get; set; }
        //public bool IsEarthquake { get; set; }
        //public bool IsTsunami { get; set; }
        //public string IncidentType { get; set; }
        //public bool IsSecurity { get; set; }
        //public bool IsProceedToNotificationForm { get; set; }
        //public bool IsSubmittedOffline { get; set; }
        public string Status { get; set; }
        //public bool IsFire { get; set; }
        //public bool IsExplosion { get; set; }
        //public bool IsHAZMAT { get; set; }
        //public bool IsChemical { get; set; }
        //public bool IsNoiseExposure { get; set; }
        //public bool IsLossOfPrimaryContainmentLiquid { get; set; }
        //public bool IsLossOfPrimaryContainmentGaseous { get; set; }
        //public bool IsSpillage { get; set; }
        //public bool ReleaseVolume { get; set; }
        //public bool IsHSEProcessOther { get; set; }
        //public string HSEProcessOtherDescription { get; set; }
        //public bool IsEncroachmentOrIntrusion { get; set; }
        //public bool IsPiracy { get; set; }
        //public bool IsRobbery { get; set; }
        //public bool IsDemonstration { get; set; }
        //public bool IsHostage { get; set; }
        //public bool IsKidnapping { get; set; }
        //public bool IsHijack { get; set; }
        //public bool IsSeaRobbery { get; set; }
        //public bool IsMurder { get; set; }
        //public bool IsTerroristAttack { get; set; }
        //public bool IsSecurityOther { get; set; }
        //public string SecurityOtherDescription { get; set; }
        //public bool IsTransportLand { get; set; }
        //public bool IsTransportWater { get; set; }
        //public bool IsTransportAir { get; set; }
        //public string TransportOther { get; set; }
        //public string NaturalDisasterOther { get; set; }
        //public bool IsiHSEMigration { get; set; }
        //public Guid? FatalityDataId { get; set; }
        //public Guid? IllDataId { get; set; }
        //public Guid? InjuredDataId { get; set; }
        //public Guid? MissingDataId { get; set; }
        //public bool IsDeleted { get; set; }
        //public Guid InsertedById { get; set; }
        //public DateTime InsertedAt { get; set; }
        //public Guid UpdatedById { get; set; }
        //public DateTime UpdatedAt { get; set; }
        //public Guid? CasualtyFatalityMissing_Id { get; set; }
        //public Guid? CasualtyFatalityMissing_Id1 { get; set; }
        //public Guid? CasualtyFatalityMissing_Id2 { get; set; }
        //public Guid? CasualtyFatalityMissing_Id3 { get; set; }
        //public Guid? MDEnterpriseId { get; set; }
        //public bool IsPSMRelatedIncident { get; set; }
        //public Guid? ProcessSafetyEventTierId { get; set; }
        //public string SelectedPsmRelatedIncident { get; set; }

        public List<InvestigationEdhModel> Investigations { get; set; }
    }

    public class InvestigationEdhModel
    {
        public InvestigationEdhModel()
        {
            InvestigationIncidentTypes = new List<InvestigationIncidentTypeEdhModel>();
        }

        //public Guid Id { get; set; }
        //public int InvestigationNo { get; set; }
        public List<InvestigationIncidentTypeEdhModel> InvestigationIncidentTypes { get; set; }
    }

    public class InvestigationIncidentTypeEdhModel
    {
        public IncidentTypeEdhModel IncidentType { get; set; }
    }

    public class IncidentTypeEdhModel
    {
        //public Guid Id { get; set; }
        public string Name { get; set; }
        //public string Description { get; set; }
    }
}
