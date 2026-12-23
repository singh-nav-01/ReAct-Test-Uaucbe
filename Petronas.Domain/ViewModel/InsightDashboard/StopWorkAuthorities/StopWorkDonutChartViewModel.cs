using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class StopWorkDonutChartViewModel
    {
        public StopWorkDonutChartViewModel()
        {
            Items = new List<StopWorkDonutChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "items")]
        public List<StopWorkDonutChartModel> Items { get; set; }
    }

    [DataContract]
    public class StopWorkDonutChartModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }
    }
}
