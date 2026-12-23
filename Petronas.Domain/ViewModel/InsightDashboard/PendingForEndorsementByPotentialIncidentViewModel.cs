using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PendingForEndorsementByPotentialIncidentViewModel
    {

        public PendingForEndorsementByPotentialIncidentViewModel()
        {
            Items = new List<PendingForEndorsementByPotentialIncidentModel>();
        }

        [DataMember(Name = "total")]
        public int Total
        {
            get
            {
                if (Items.Any())
                    return Items.Sum(d => d.Value);

                return 0;
            }
        }

        [DataMember(Name = "items")]
        public List<PendingForEndorsementByPotentialIncidentModel> Items { get; set; }
    }

    [DataContract]
    public class PendingForEndorsementByPotentialIncidentModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "value")]
        public int Value { get; set; }
    }
}
