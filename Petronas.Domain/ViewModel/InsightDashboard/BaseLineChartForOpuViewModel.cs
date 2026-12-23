using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class BaseLineChartForOpuViewModel
    {
        public BaseLineChartForOpuViewModel()
        {
            Items = new List<LineChartForOpuModel>();
            Labels = new List<string>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<LineChartForOpuModel> Items { get; set; }
    }

    [DataContract]
    public class LineChartForOpuModel
    {
        public LineChartForOpuModel()
        {
            Datas = new List<LineChartForOpuItem>();
        }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "data")]
        public List<LineChartForOpuItem> Datas { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }
    }

    [DataContract]
    public class LineChartForOpuItem
    {
        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "date")]
        public string Date { get; set; }
    }
}
