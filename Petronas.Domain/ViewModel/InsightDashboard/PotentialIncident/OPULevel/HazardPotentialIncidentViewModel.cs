using Petronas.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class HazardPotentialIncidentViewModel
    {
        public HazardPotentialIncidentViewModel()
        {
            Items = new List<HazardPotentialIncidentModel>();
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
        public List<HazardPotentialIncidentModel> Items { get; set; }
        public bool IsShowCategory { get; set; } = true;
    }

    [DataContract]
    public class HazardPotentialIncidentModel
    {
        [DataMember(Name = "id")]
        public Guid? Id { get; set; }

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
