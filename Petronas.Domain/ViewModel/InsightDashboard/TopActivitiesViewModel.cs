using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class TopActivitiesViewModel
    {
        public TopActivitiesViewModel()
        {
            Items = new List<TopActivitiesModel>();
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
        public List<TopActivitiesModel> Items { get; set; }
    }

    [DataContract]
    public class TopActivitiesModel
    {
        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "value")]
        public int Value { get; set; }
    }
}
