using Petronas.Core.Common;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class HazardViewModel
    {
        public HazardViewModel()
        {
            Items = new List<HazardModel>();
        }

        [DataMember(Name = "maxValue")]
        public int MaxValue
        {
            get
            {
                if (Items.Any())
                    return Items.Max(d => d.Value);

                return 0;
            }
        }
        [DataMember(Name = "items")]
        public List<HazardModel> Items { get; set; }
    }

    [DataContract]
    public class HazardModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "category")]
        public string Category
        {
            get
            {
                if (HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct) return "UA";
                return "UC";
            }
        }

        public string HazardClassification { get; set; }

        [DataMember(Name = "value")]
        public int Value { get; set; }
    }
}
