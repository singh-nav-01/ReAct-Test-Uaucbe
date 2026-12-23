using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class HazardTrendSpikeColumnChartViewModel
    {
        public HazardTrendSpikeColumnChartViewModel()
        {
            TrendSpikeData = new List<HazardTrendSpikeColumnChartModel>();
        }

        [DataMember(Name = "items")]
        public List<HazardTrendSpikeColumnChartModel> TrendSpikeData { get; set; }
    }

    [DataContract]
    public class HazardTrendSpikeColumnChartModel
    {
        public HazardTrendSpikeColumnChartModel()
        {
            TrendSpikeColumnChartItems = new List<HazardTrendSpikeColumnChartChartItem>();
        }

        [DataMember(Name = "label")]
        public string Label { get; set; }

        [DataMember(Name = "data")]
        public List<HazardTrendSpikeColumnChartChartItem> TrendSpikeColumnChartItems { get; set; }
    }

    [DataContract]
    public class HazardTrendSpikeColumnChartChartItem
    {
        [DataMember(Name = "y")]
        public int Count { get; set; }

        [DataMember(Name = "category")]
        public string Category { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "date")]
        public string Date { get; set; }
    }
}
