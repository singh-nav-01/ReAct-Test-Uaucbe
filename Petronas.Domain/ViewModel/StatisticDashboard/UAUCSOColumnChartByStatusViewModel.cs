using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class UAUCSOColumnChartByStatusViewModel
    {
        public UAUCSOColumnChartByStatusViewModel()
        {
            Labels = new List<string>();
            Items = new List<UAUCSOColumnChartByStatusModel>();
        }

        public List<string> Labels { get; set; }
        public List<UAUCSOColumnChartByStatusModel> Items { get; set; }
    }

    public class UAUCSOColumnChartByStatusModel
    {
        public UAUCSOColumnChartByStatusModel()
        {
            Data = new List<double>();
        }

        public string Name { get; set; }
        public string Color { get; set; }
        public List<double> Data { get; set; }
    }
}
