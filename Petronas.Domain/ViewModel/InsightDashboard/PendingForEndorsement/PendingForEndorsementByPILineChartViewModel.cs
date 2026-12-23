using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PendingForEndorsementByPILineChartViewModel
    {
        public PendingForEndorsementByPILineChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<PendingForEndorsementByPILineChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total
        {
            get
            {
                if (LineItem.Data.Any())
                    return LineItem.Data.Sum();

                return 0;
            }
        }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<PendingForEndorsementByPILineChartModel> Items { get; set; }

        [DataMember(Name = "lineItem")]
        public PendingForEndorsementByPILineChartModel LineItem { get; set; }
    }

    [DataContract]
    public class PendingForEndorsementByPILineChartModel
    {
        public PendingForEndorsementByPILineChartModel()
        {
            Data = new List<int>();
        }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "data")]
        public List<int> Data { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }
    }
}
