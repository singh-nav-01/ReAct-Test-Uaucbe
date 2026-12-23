using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class IncidentServiceModel
    {
        public IEnumerable<ComcenServiceModel> ComcenList { get; set; }
        public IEnumerable<LessonLearntServiceModel> LessonLearntList { get; set; }
        public IEnumerable<InvestigationServiceModel> InvestigationList { get; set; }

        public string LocationName { get; set; }

        public string Tier { get; set; }

        public string IncidentNo { get; set; }

        public string IncidentTitle { get; set; }

        public string IncidentDescription { get; set; }

        public DateTime? IncidentDateTime { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public string ExactLocationText { get; set; }
        // EnumerationItem
        [IgnoreDataMember]
        public Guid? TierDeclaredId { get; set; }
        [IgnoreDataMember]
        public Guid? InjuredDataId { get; set; }
        //[IgnoreDataMember]
        [IgnoreDataMember]
        public Guid? FatalityDataId { get; set; }
        //[IgnoreDataMember]
        [IgnoreDataMember]
        public Guid? MissingDataId { get; set; }
        //[IgnoreDataMember]

        public string ReportedBy { get; set; }

        public DateTime? ReportedAt { get; set; }

        public bool? IsRecordable { get; set; }
        [IgnoreDataMember]
        public Guid? HSEExecutiveId { get; set; }

        //root of location will display on incident number
        public string LocationRoot { get; set; }

        public bool IsSubmittedOffline { get; set; }
        [IgnoreDataMember]
        public Guid? LocationId { get; set; }

        public string Status { get; set; }

        public Guid TenantId { get; set; }
    }
}
