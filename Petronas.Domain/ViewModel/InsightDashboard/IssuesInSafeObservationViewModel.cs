using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class IssuesInSafeObservationViewModel
    {
        public IssuesInSafeObservationViewModel()
        {
            Items = new List<IssuesInSafeObservationModel>();
        }

        [DataMember(Name = "maxValue")]
        public int MaxValue
        {
            get
            {
                if (Items.Any())
                    return Items.Max(d => d.Value);

                return 0;
            }
        }

        [DataMember(Name = "items")]
        public List<IssuesInSafeObservationModel> Items { get; set; }
    }

    [DataContract]
    public class IssuesInSafeObservationModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "value")]
        public int Value { get; set; }
    }
}
