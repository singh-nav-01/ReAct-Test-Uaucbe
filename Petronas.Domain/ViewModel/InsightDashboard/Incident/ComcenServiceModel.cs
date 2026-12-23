using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class ComcenServiceModel
    {
        public string Endorser { get; set; }
        public string DutyManager { get; set; }
        public string Submittor { get; set; }
        public string DepartmentResponsible { get; set; }

        public int? COMCENNo { get; set; }

        public string COMCENRuningNumber { get; set; }

        public string SequenceNo { get; set; }

        public int Tier { get; set; }

        [DefaultValue(false)]
        public bool? IsTierOneWithImpact { get; set; }

        [DefaultValue(false)]
        public bool? IsTierZeroWithImpact { get; set; }

        [DefaultValue(false)]
        public bool? IsTierTwoWithImpact { get; set; }

        [DefaultValue(false)]
        public bool IsInitialType { get; set; }

        [DefaultValue(false)]
        public bool IsUpdateType { get; set; }

        [DefaultValue(false)]
        public bool IsStandDownType { get; set; }

        [DefaultValue(false)]
        public bool IsNothingToReportType { get; set; }

        [DefaultValue(false)]
        public bool IsTemporaryType { get; set; }

        public DateTime? TemporaryDateTime { get; set; }

        [IgnoreDataMember]
        public Guid? DepartmentResponsibleId { get; set; }

        [DefaultValue(false)]
        public bool? IsEmergencyOnshore { get; set; }

        [DefaultValue(false)]
        public bool IsHSEFatality { get; set; }

        [DefaultValue(false)]
        public bool IsHSEEnviroment { get; set; }

        [DefaultValue(false)]
        public bool IsHSEFire { get; set; }

        [DefaultValue(false)]
        public bool IsHSEAssetDamage { get; set; }

        [DefaultValue(false)]
        public bool IsHSEHighPotential { get; set; }

        [DefaultValue(false)]
        public bool IsHSELostOfContainment { get; set; }

        public string HSESpillageRelease { get; set; }

        public string HSERecovered { get; set; }

        [DefaultValue(false)]
        public bool IsSecurityArson { get; set; }

        [DefaultValue(false)]
        public bool? IsSecurityKidnappingHostage { get; set; }

        [DefaultValue(false)]
        public bool? IsSecurityBombThreat { get; set; }

        [DefaultValue(false)]
        public bool? IsSecurityComunityDisturbance { get; set; }

        [DefaultValue(false)]
        public bool? IsSecurityHijack { get; set; }

        [DefaultValue(false)]
        public bool? IsSecurityOther { get; set; }

        [DefaultValue(false)]
        public bool IsHSEProcessOther { get; set; }
        [DefaultValue(false)]
        public bool? IsEncroachment_Intrusion { get; set; }
        [DefaultValue(false)]
        public bool? IsPiracy { get; set; }
        [DefaultValue(false)]
        public bool? IsRobbery { get; set; }
        [DefaultValue(false)]
        public bool? IsDemonstration { get; set; }
        [DefaultValue(false)]

        public bool? IsHostage { get; set; }
        [DefaultValue(false)]
        public bool? IsSeaRobbery { get; set; }
        [DefaultValue(false)]

        public bool? IsMurder { get; set; }
        [DefaultValue(false)]

        public bool? IsTerroristAttack { get; set; }
        public string SecurityOtherDescription { get; set; }

        public string HSEProcessOtherDescription { get; set; }

        [DefaultValue(false)]
        public bool IsTransportLand { get; set; }

        [DefaultValue(false)]
        public bool IsTransportWater { get; set; }

        [DefaultValue(false)]
        public bool IsTransportAir { get; set; }

        public string TransportOther { get; set; }

        public int? TotalInjuredPetronas { get; set; }

        public int? TotalInjuredContractor { get; set; }

        public int? TotalInjuredThirdParty { get; set; }

        public int? TotalFatalityPetronas { get; set; }

        public int? TotalFatalityContractor { get; set; }

        public int? TotalFatalityThirdParty { get; set; }

        public int? TotalMissingPetronas { get; set; }

        public int? TotalMissingContractor { get; set; }

        public int? TotalMissingThirdParty { get; set; }

        [DefaultValue(false)]
        public bool IsEmergencyPotentialUnder { get; set; }

        [DefaultValue(false)]
        public bool IsEmergencyPotentialMayRequire { get; set; }

        [DefaultValue(false)]
        public bool IsEmergencyPotentialAuthorities { get; set; }

        [DefaultValue(false)]
        public bool IsEmergencyPotentialMayTrigger { get; set; }

        public DateTime? AuthoritiesPoliceDate { get; set; }

        public DateTime? AuthoritiesFireDeptDate { get; set; }

        public DateTime? AuthoritiesMedicalDate { get; set; }

        public DateTime? AuthoritiesRegulatorDate { get; set; }

        public DateTime? AuthoritiesOtherDate { get; set; }

        public string AuthoritiesOtherText { get; set; }

        public string BriefDescriptionOfEmegency { get; set; }

        public string ResponseActionToken { get; set; }

        public string CommentInformation { get; set; }

        public DateTime? StandDownDateTime { get; set; }
        [IgnoreDataMember]
        public Guid? SubmittedById { get; set; }

        public DateTime? SubmittedDate { get; set; }
        [IgnoreDataMember]
        public Guid? EndorsorId { get; set; }
        [IgnoreDataMember]
        public Guid? DutyManagerId { get; set; }

        public DateTime? EndorseDate { get; set; }
        public DateTime? DutyManageDate { get; set; }

        public string EndorseName { get; set; }
        public string EndorseTelNo { get; set; }
        public string DutyManageName { get; set; }
        public string DutyManageTelNo { get; set; }

        public string Remark { get; set; }

        public string Status { get; set; }

        [DefaultValue(false)]
        public bool IsMalaysia { get; set; }

        [DefaultValue(false)]
        public bool IsInternational { get; set; }

        [DefaultValue(false)]
        public bool IsHAZMAT { get; set; }

        [DefaultValue(false)]
        public bool IsExplosion { get; set; }

        [DefaultValue(false)]
        public bool IsHSELostOfContainmentGaseous { get; set; }

        [DefaultValue(false)]
        public bool IsSpillage { get; set; }

        [DefaultValue(false)]
        public bool IsImpactPeople { get; set; }

        [DefaultValue(false)]
        public bool IsImpactEnvironment { get; set; }

        [DefaultValue(false)]
        public bool IsImpactAsset { get; set; }

        [DefaultValue(false)]
        public bool IsImpactReputation { get; set; }

        [DefaultValue(false)]
        public bool IsAuthoritiesPolice { get; set; }

        [DefaultValue(false)]
        public bool IsAuthoritiesFireDept { get; set; }

        [DefaultValue(false)]
        public bool IsAuthoritiesMedical { get; set; }

        [DefaultValue(false)]
        public bool IsCivilDefence { get; set; }

        [DefaultValue(false)]
        public bool IsHSERegulator { get; set; }

        [DefaultValue(false)]
        public bool IsFlood { get; set; }

        [DefaultValue(false)]
        public bool IsEarthquake { get; set; }

        [DefaultValue(false)]
        public bool IsTsunami { get; set; }

        public string NaturalDisasterOther { get; set; }

        public string HSERegulatorText { get; set; }
    }
}
