using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class QualityCheckingChartViewModel
    {
        public QualityCheckingChartViewModel()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        [DataMember(Name = "chartId")]
        public string ChartId
        {
            get
            {
                return "chQualityId_" + Guid.NewGuid().ToString("n");
            }
        }

        [DataMember(Name = "title")]
        public string Title { get; set; }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "data")]
        public List<BaseChartViewModel> Data { get; set; }

        [DataMember(Name = "buId")]
        public Guid? BuId { get; set; }

        [DataMember(Name = "opuId")]
        public Guid? OpuId { get; set; }

        [DataMember(Name = "childLocationId")]
        public Guid? ChildLocationId { get; set; }

        [DataMember(Name = "childLocationLeafIds")]
        public List<Guid> ChildLocationLeafIds { get; set; }
    }
}
