using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class InvestigationClassificationServiceModel
    {
        public string Name { get; set; }
        public string Rating { get; set; }

        [IgnoreDataMember]
        public Guid? RatingId { get; set; }
        [IgnoreDataMember]
        public Guid ClassificationId { get; set; }
    }
}
