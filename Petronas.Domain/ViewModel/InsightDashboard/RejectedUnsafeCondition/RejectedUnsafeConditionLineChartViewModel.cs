using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class RejectedUnsafeConditionColumnChartViewModel
    {
        public RejectedUnsafeConditionColumnChartViewModel()
        {
            Items = new List<RejectedUnsafeConditionColumnChartModel>();
        }

        [DataMember(Name = "total")]
        public int Count
        {
            get
            {
                if (Items.Any())
                    return Items.Sum(d => d.Value);

                return 0;
            }
        }

        [DataMember(Name = "items")]
        public IEnumerable<RejectedUnsafeConditionColumnChartModel> Items { get; set; }
    }

    [DataContract]
    public class RejectedUnsafeConditionColumnChartModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }
    }
}
