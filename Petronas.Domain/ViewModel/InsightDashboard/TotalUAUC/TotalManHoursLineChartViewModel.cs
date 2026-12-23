using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class TotalManHoursLineChartViewModel
    {
        public TotalManHoursLineChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<TotalManHoursLineChartModel>();
        }

        [DataMember(Name = "total")]
        public decimal? Total { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<TotalManHoursLineChartModel> Items { get; set; }
    }

    [DataContract]
    public class TotalManHoursLineChartModel
    {
        public TotalManHoursLineChartModel()
        {
            Data = new List<TotalManHoursLineChartItem>();
        }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "data")]
        public List<TotalManHoursLineChartItem> Data { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }
    }

    [DataContract]
    public class TotalManHoursLineChartItem
    {
        [DataMember(Name = "y")]
        public decimal? Manhours1000 { get; set; }

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "date")]
        public string Date { get; set; }

        [DataMember(Name = "countUAUC")]
        public int? CountUauc { get; set; }
    }
}
