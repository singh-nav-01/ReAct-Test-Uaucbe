using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class RateOfClosureStackChartViewModel
    {
        public RateOfClosureStackChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<RateOfClosureStackChartModel>();
        }

        public int Total { get; set; }
        public double Average { get; set; }
        public List<string> Labels { get; set; }
        public List<RateOfClosureStackChartModel> Items { get; set; }
    }

    public class RateOfClosureStackChartModel
    {
        public RateOfClosureStackChartModel()
        {
            Data = new List<int>();
        }

        public string Name { get; set; }
        public List<int> Data { get; set; }
        public string Color { get; set; }
    }
}
