using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class StopWorkStackChartViewModel
    {
        public StopWorkStackChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<StopWorkStackChartModel>();
        }
        public int Total
        {
            get
            {
                if (Items.Any())
                    return Items.Sum(x => x.Data.Sum());
                return 0;
            }
        }
        public List<string> Labels { get; set; }
        public List<StopWorkStackChartModel> Items { get; set; }
    }
    public class StopWorkStackChartModel
    {
        public StopWorkStackChartModel()
        {
            Data = new List<int>();
        }

        public string Name { get; set; }
        public List<int> Data { get; set; }
        public string Color { get; set; }
    }
}
