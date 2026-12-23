using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class RejectedUnsafeConditionViewModel
    {
        public RejectedUnsafeConditionViewModel()
        {
            Items = new List<RejectedUnsafeConditionModel>();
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
        public IEnumerable<RejectedUnsafeConditionModel> Items { get; set; }
    }

    [DataContract]
    public class RejectedUnsafeConditionModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }
    }
}
