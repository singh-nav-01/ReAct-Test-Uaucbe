using System.Collections.Generic;

namespace Petronas.Domain.Commands.StatisticDashboard
{
    public class ExportToExcelCLCommand
    {
        public ExportToExcelCLCommand()
        {
            Data = new List<UAUCSOColumnChartbyChecklistDataCommand>();
        }

        public string Name { get; set; }
        public List<UAUCSOColumnChartbyChecklistDataCommand> Data { get; set; }
    }

    public class UAUCSOColumnChartbyChecklistDataCommand
    {
        public UAUCSOColumnChartbyChecklistDataCommand()
        {
            SubData = new List<UAUCSOColumnChartbySubChecklistDataCommand>();
        }

        public string Name { get; set; }
        public int Y { get; set; }
        public string Color { get; set; }
        public List<UAUCSOColumnChartbySubChecklistDataCommand> SubData { get; set; }
    }

    public class UAUCSOColumnChartbySubChecklistDataCommand
    {
        public UAUCSOColumnChartbySubChecklistDataCommand()
        {
        }

        public string SubName { get; set; }
        public int SubY { get; set; }
    }
}

