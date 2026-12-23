using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class TypeOfIncidentServiceModel
    {
        public string Name { get; set; }

        public IEnumerable<ExtraEntryFieldServiceModel> ExtraEntryFields { get; set; }

        public string Classification { get; set; }
        [IgnoreDataMember]
        public Guid? ClassificationId { get; set; }

        [IgnoreDataMember]
        public Guid TypeOfIncidentId { get; set; }
    }

    public class ExtraEntryFieldServiceModel
    {
        public string Name { get; set; }
        public string Value { get; set; }
        [IgnoreDataMember]
        public Guid IncidentTypeExtraEntryFieldId { get; set; }
    }
}
