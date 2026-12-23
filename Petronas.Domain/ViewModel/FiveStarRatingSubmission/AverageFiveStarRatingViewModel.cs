using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class AverageFiveStarRatingViewModel
    {
        public AverageFiveStarRatingViewModel()
        {
            Items = new List<StarRatingSubmissionViewModel>();
        }

        public int TotalFeedback { get; set; }

        [DataMember(Name = "total")]
        public decimal Total
        {
            get
            {
                var totalRecord = Items.Sum(d => d.TotalValue);

                if (Items.Any())
                    return TotalFeedback == 0 ? 0 : Math.Round((decimal)totalRecord / TotalFeedback, 1);

                return 0;
            }
        }

        [DataMember(Name = "items")]
        public IEnumerable<StarRatingSubmissionViewModel> Items { get; set; }
    }

    [DataContract]
    public class StarRatingSubmissionViewModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "percentVaue")]
        public decimal? PercentVaue { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        public int TotalValue { get; set; }
    }
}
