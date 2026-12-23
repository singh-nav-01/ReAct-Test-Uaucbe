using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class SubmisstionByWeekViewModel
    {
        public SubmisstionByWeekViewModel()
        {
            Labels = new List<string>();
            Items = new List<SubmisstionByWeekModel>();
        }
        public int Total { get; set; }
        public List<string> Labels { get; set; }
        public List<SubmisstionByWeekModel> Items { get; set; }
    }

    public class SubmisstionByWeekModel
    {
        public string Name { get; set; }
        public SubmisstionByWeekModel()
        {
            Data = new List<SubmisstionByWeekData>();
        }
        public List<SubmisstionByWeekData> Data { get; set; }

    }

    public class SubmisstionByWeekData
    {
        public string Name { get; set; }
        public int Y { get; set; }
        public string Color { get; set; }
    }
}

