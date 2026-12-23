using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class UAUCByLevelColumnChartViewModel
    {
        public UAUCByLevelColumnChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<UAUCByLevelColumnChartModel>();
        }

        public List<string> Labels { get; set; }
        public List<UAUCByLevelColumnChartModel> Items { get; set; }
    }

    public class UAUCByLevelColumnChartModel
    {
        public UAUCByLevelColumnChartModel()
        {
            Data = new List<double>();
        }

        public string Name { get; set; }
        public string Color { get; set; }
        public List<double> Data { get; set; }
    }
}
