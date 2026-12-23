using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class NearMissLineChartViewModel
    {
        public NearMissLineChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<NearMissLineChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<NearMissLineChartModel> Items { get; set; }
    }

    [DataContract]
    public class NearMissLineChartModel
    {
        public NearMissLineChartModel()
        {
            Data = new List<NearMissLineChartItem>();
        }

        [DataMember(Name = "enterpriseId")]
        public Guid? EnterpriseId { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "isShow")]
        public bool IsShow { get; set; } = true;

        [DataMember(Name = "data")]
        public List<NearMissLineChartItem> Data { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "count")]
        public int? Count { get; set; }

        private int? _total;
        public int Total
        {
            get
            {
                if (_total == null)
                {
                    _total = 0;
                    if (Data.Any())
                    {
                        _total = Data.Sum(d => d.Value);
                    }
                }

                return _total.Value;
            }
        }
    }

    [DataContract]
    public class NearMissLineChartItem
    {
        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "date")]
        public string Date { get; set; }
    }
}
