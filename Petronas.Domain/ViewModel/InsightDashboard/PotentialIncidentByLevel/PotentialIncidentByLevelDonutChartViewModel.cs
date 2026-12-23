using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PotentialIncidentByLevelDonutChartViewModel
    {
        public PotentialIncidentByLevelDonutChartViewModel()
        {
            Items = new List<PotentialIncidentByLevelDonutChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "items")]
        public List<PotentialIncidentByLevelDonutChartModel> Items { get; set; }
    }

    [DataContract]
    public class PotentialIncidentByLevelDonutChartModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }
    }
}
