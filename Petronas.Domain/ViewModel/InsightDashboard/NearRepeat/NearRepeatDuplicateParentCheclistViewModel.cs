using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class NearRepeatDuplicateParentCheclistViewModel
    {
        public NearRepeatDuplicateParentCheclistViewModel()
        {
            Items = new List<List<BaseChartViewModel>>();
        }

        [DataMember(Name = "maxValue")]
        public int MaxValue
        {
            get
            {
                if (Items.Any() && Items.Any(d => d.Any()))
                    return Items.SelectMany(d => d).Max(d => d.Value);

                return 0;
            }
        }

        [DataMember(Name = "items")]
        public List<List<BaseChartViewModel>> Items { get; set; }
    }
}
