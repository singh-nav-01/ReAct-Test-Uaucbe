using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class UAUCByLevelDonutChartViewModel
    {
        public UAUCByLevelDonutChartViewModel()
        {
            Items = new List<UAUCByLevelDonutChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "items")]
        public List<UAUCByLevelDonutChartModel> Items { get; set; }
    }

    [DataContract]
    public class UAUCByLevelDonutChartModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }
    }
}
