using Petronas.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PotentialIncidentLineChartViewModel
    {
        public PotentialIncidentLineChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<PotentialIncidentLineChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<PotentialIncidentLineChartModel> Items { get; set; }
    }

    [DataContract]
    public class PotentialIncidentLineChartModel
    {
        public PotentialIncidentLineChartModel()
        {
            Data = new List<PotentialIncidentLineChartItem>();
        }
        [DataMember(Name = "enterpriseId")]
        public Guid? EnterpriseId { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "isShow")]
        public bool IsShow { get; set; } = true;

        [DataMember(Name = "data")]
        public List<PotentialIncidentLineChartItem> Data { get; set; }

        private string _color;
        [DataMember(Name = "color")]
        public string Color
        {
            get
            {
                if (_color == null)
                {
                    _color = Util.RandomColor();
                }

                return _color;
            }
            set
            {
                _color = value;
            }
        }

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
    public class PotentialIncidentLineChartItem
    {
        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "date")]
        public string Date { get; set; }
    }
}
