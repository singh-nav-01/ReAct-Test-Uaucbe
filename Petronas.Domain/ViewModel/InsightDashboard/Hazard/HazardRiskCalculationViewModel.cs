using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class HazardRiskCalculationViewModel
    {
        public HazardRiskCalculationViewModel()
        {
            Labels = new List<string>();
            ColumnItems = new RiskCalculationColumnItem();
            LineItems = new List<RiskCalculationLineItem>();
        }

        [DataMember(Name = "baseCount")]
        public int BaseCount { get; set; }

        [DataMember(Name = "stretch1Count")]
        public int Stretch1Count { get; set; }

        [DataMember(Name = "stretch2Count")]
        public int Stretch2Count { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public RiskCalculationColumnItem ColumnItems { get; set; }

        [DataMember(Name = "lineItems")]
        public List<RiskCalculationLineItem> LineItems { get; set; }
    }

    [DataContract]
    public class RiskCalculationLineItem
    {
        public RiskCalculationLineItem()
        {
            Data = new List<int?>();
        }

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "data")]
        public List<int?> Data { get; set; }
    }

    [DataContract]
    public class RiskCalculationColumnItem
    {
        public RiskCalculationColumnItem()
        {
            Data = new List<RiskCalculationColumnData>();
        }

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "data")]
        public List<RiskCalculationColumnData> Data { get; set; }
    }

    [DataContract]
    public class RiskCalculationColumnData
    {
        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }
    }
}
