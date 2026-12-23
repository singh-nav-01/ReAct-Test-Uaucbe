using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class UAUCSOColumnChartbyCheckListViewModel
    {
        public UAUCSOColumnChartbyCheckListViewModel()
        {
            Items = new List<UAUCSOColumnChartbyCheckListModel>();
        }

        public List<string> Labels
        {
            get
            {
                return Items.SelectMany(d => d.Data.Select(c => c.Name)).ToList();
            }
        }
        public int Total
        {
            get
            {
                return Items.SelectMany(d => d.Data.Select(c => c.Y)).Sum();
            }
        }
        public List<UAUCSOColumnChartbyCheckListModel> Items { get; set; }
    }

    public class UAUCSOColumnChartbyCheckListModel
    {
        public UAUCSOColumnChartbyCheckListModel()
        {
            Data = new List<UAUCSOColumnChartbyChecklistData>();
        }

        public string Name { get; set; }
        public List<UAUCSOColumnChartbyChecklistData> Data { get; set; }
    }

    public class UAUCSOColumnChartbyChecklistData
    {
        public UAUCSOColumnChartbyChecklistData()
        {
            SubData = new List<UAUCSOColumnChartbySubChecklistData>();
        }

        public string Name { get; set; }
        public int Y { get; set; }
        public string Color { get; set; }

        public string Type { get; set; }
        public List<UAUCSOColumnChartbySubChecklistData> SubData { get; set; }

    }

    public class UAUCSOColumnChartbySubChecklistData
    {
        public string SubName { get; set; }
        public int SubY { get; set; }
    }
}
