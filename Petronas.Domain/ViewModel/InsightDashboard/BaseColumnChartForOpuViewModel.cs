using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class BaseColumnChartForOpuViewModel
    {
        public BaseColumnChartForOpuViewModel()
        {
            Items = new List<ColumnViewModel>();
        }

        public string Type { get; set; }
        public bool IsShowCategory { get; set; } = false;

        public int MaxValue
        {
            get
            {
                if (Items.Any())
                    return Items.Max(d => d.Value);

                return 0;
            }
        }

        public List<ColumnViewModel> Items { get; set; }
    }

    public class ColumnViewModel
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
