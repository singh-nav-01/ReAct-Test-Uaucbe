using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class StopWorkDonutChartByPTWRelatedViewModel : StopWorkDonutChartByCategoryViewModel
    {
        public StopWorkDonutChartByPTWRelatedViewModel()
        {
            Items = new List<BaseChartViewModel>();
        }

        public string Level { get; set; }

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
