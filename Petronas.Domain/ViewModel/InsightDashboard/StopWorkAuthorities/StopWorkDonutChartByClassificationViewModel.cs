using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class StopWorkDonutChartByClassificationViewModel
    {
        public StopWorkDonutChartByClassificationViewModel()
        {
            Items = new List<BaseChartViewModel>();
        }

        public int Count
        {
            get
            {
                if (Items.Any())
                    return Items.Sum(d => d.Value);

                return 0;
            }
        }
        public List<BaseChartViewModel> Items { get; set; }
    }
}
