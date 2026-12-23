using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class InvestigationServiceModel
    {
        public InvestigationServiceModel()
        {
            TypeOfIncidents = new List<TypeOfIncidentServiceModel>();
        }

        public IEnumerable<FindingServiceModel> FindingList { get; set; }

        public string TeamLeader { get; set; }
        public string Approver { get; set; }

        public string TypeOfIncident { get; set; }
        public string DetailedCategory { get; set; }
        public string DirectCause { get; set; }
        public string SubDirectCause { get; set; }
        public string ActivityInvolved { get; set; }
        public string TypeOfOperation { get; set; }
        public string AreaOfIncident { get; set; }
        public int? InvestigationNo { get; set; }

        [NotMapped]
        public string InvestigationRuningNumber { get; set; }

        [IgnoreDataMember]
        public Guid? TeamLeaderId { get; set; }

        public DateTime? DueDate { get; set; }

        [IgnoreDataMember]
        public Guid? InvestigationTypeId { get; set; }

        public string ExternalTeamMembers { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
        [IgnoreDataMember]
        public Guid? DirectCauseId { get; set; }
        [IgnoreDataMember]
        public Guid? SubDirectCauseId { get; set; }
        [IgnoreDataMember]
        public Guid? DetailedCategoryId { get; set; }
        [IgnoreDataMember]
        public Guid? ActivityInvolvedId { get; set; }

        public string Remarks { get; set; }
        [IgnoreDataMember]
        public Guid? TypeOfOperationId { get; set; }
        [IgnoreDataMember]
        public Guid? AreaOfIncidentId { get; set; }

        public bool? IsPSMRelatedIncident { get; set; }

        public string AreaOwnerId { get; set; }

        public int? IncidentRating { get; set; }

        public string RootCauseAnalysisData { get; set; }

        public string RootCauseAnalysisDescription { get; set; }

        public string TripodBetaData { get; set; }

        public string BasicRiskFactorId { get; set; }
        [IgnoreDataMember]
        public Guid? ApproverId { get; set; }

        public DateTime? ApproveDateTime { get; set; }

        public bool? PetronasStaff { get; set; }

        public bool? Contractor { get; set; }

        public bool? ThirdParty { get; set; }

        public string ContractorSpecify { get; set; }

        //To mark an investigaiton is current or previous investigation
        public bool? IsCurrentInvestigation { get; set; }

        //To check case send email when auto create investigation: send email id 03
        public bool? IsSendmail { get; set; }

        public string Status { get; set; }

        public IEnumerable<TypeOfIncidentServiceModel> TypeOfIncidents { get; set; }

        public IEnumerable<InvestigationClassificationServiceModel> Classifications { get; set; }
    }
}
