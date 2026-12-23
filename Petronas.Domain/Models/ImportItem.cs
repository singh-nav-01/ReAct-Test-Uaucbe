using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    [Serializable]
    public class ImportItem
    {
        public int No { get; set; }
        public string HazzardClassification { get; set; }
        public string PetronasStaff { get; set; }
        public string Reporter { get; set; }
        public string Department { get; set; }
        public string SponsoringDepartment { get; set; }
        public string OracleCompany { get; set; }
        public string Location { get; set; }
        public Guid? LocationId { get; set; }
        public string ExactLocation { get; set; }
        public string ObservationDateTime { get; set; }
        public string Observation { get; set; }
        public string HazardDescription { get; set; }
        public string CorrectionImmediateAction { get; set; }
        public string CorrectionImmediateActionStatus { get; set; }
        public string IsUnsafeAct { get; set; }
        public string IsUnsafeCondition { get; set; }
        public string SafeAct { get; set; }
        public string Endorser { get; set; }
        public string RegisteredUser { get; set; }
        public string Company { get; set; }
        public string ErrorMessage { get; set; }
        public Guid UAUCId { get; set; }
        public string StopWork { get; set; }
        public string SWACategory { get; set; }
        public string Activity { get; set; }
        public Guid? ActivityId { get; set; }
        public string ActivityPerformedBy { get; set; }
        public string Level { get; set; }
        public string PTWRelated { get; set; }
        public string PTWNumber { get; set; }
        public string ResumptionAuthority { get; set; }
        public string Remark { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public ObservationTypeItem ObservationTypeItem { get; set; } = new ObservationTypeItem();
        public UAUCReportOtherObserverItem UaucReportOtherObserverItem { get; set; } = new UAUCReportOtherObserverItem();
        public string ClosureRemark { get; set; }
        public List<Guid> ListChecklistId { get; set; } = new List<Guid>();
    }

    public class ObservationTypeItem
    {
        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsSafeAct { get; set; }
        public string ObservationTypeName { get; set; }
    }

    public class UAUCReportOtherObserverItem
    {
        public string UserName { get; set; }
        public bool IsRegisterUser { get; set; }
    }
}
