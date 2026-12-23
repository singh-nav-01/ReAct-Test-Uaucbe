using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class TotalUAUCLineChartViewModel
    {
        public TotalUAUCLineChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<TotalUAUCLineChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<TotalUAUCLineChartModel> Items { get; set; }
    }

    [DataContract]
    public class TotalUAUCLineChartModel
    {
        public TotalUAUCLineChartModel()
        {
            Data = new List<TotalUAUCLineChartItem>();
        }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "data")]
        public List<TotalUAUCLineChartItem> Data { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "count")]
        public int? Count { get; set; }
        [DataMember(Name = "tooltip")]
        public string Tooltip { get; set; }
    }

    [DataContract]
    public class TotalUAUCLineChartItem
    {
        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "date")]
        public string Date { get; set; }
    }
}
