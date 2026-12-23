using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class NearRepeatDuplicateDonutChartViewModel
    {
        public NearRepeatDuplicateDonutChartViewModel()
        {
            Items = new List<BaseChartViewModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "items")]
        public List<BaseChartViewModel> Items { get; set; }
    }
}
