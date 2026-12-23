using System;

namespace Petronas.Domain.ViewModel
{
    public class UAUCPotentialZetoEmailViewModel
    {
        #region Properties

        public string ReportNo { get; set; }
        public string Observation { get; set; }
        public string ObservationType { get; set; }
        public string Classification { get; set; }
        public string Description { get; set; }
        public string StopWork { get; set; }
        public string SWALevel { get; set; }
        public string SWACategory { get; set; }
        public string SWAPermitNo { get; set; }
        public string ReporterName { get; set; }
        public Guid? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Department { get; set; }
        public DateTime? ObservationDate { get; set; }
        public DateTime? ObservationTime { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public Guid? BuId { get; set; }
        public string BusinessUnit { get; set; }
        public Guid? MdEnterpriseId { get; set; }
        public string OPU { get; set; }
        public string ParentLocation { get; set; }
        public Guid? LocationId { get; set; }
        public string LocationName { get; set; }
        public string ExactLocation { get; set; }
        public string ReportStatus { get; set; }
        public string EndorserName { get; set; }
        public string Activity { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string ReasonForRejection { get; set; }
        public string IsNearRepeats { get; set; }
        public string IsDuplicate { get; set; }
        public string TrendingInSafeObservation { get; set; }
        public string IsNearMiss { get; set; }
        public string UniquelyRejected { get; set; }
        public string PotentialZeto { get; set; }
        public string IllnessInjuiry { get; set; }
        public string FireExplosion { get; set; }
        public string LOPC { get; set; }
        public string ActionTaken { get; set; }
        public Guid? ReporterId { get; set; }
        public string ReporterEmail { get; set; }
        public string SuperiorEmail { get; set; }
        #endregion
    }
}
