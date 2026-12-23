using System.Collections.Generic;

namespace Petronas.Domain.Commands.StatisticDashboard
{
    public class GetListActionItemDoughnutCommand : StatisticDashboardBaseCommand
    {
        public string Status { get; set; }
        public string Name { get; set; }
        public string Keyword { get; set; }
        public bool IncludeInactive { get; set; } = false;
        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public string Format { get; set; } = "XLSX";    //default to excel format
        public string DefaultRole { get; set; }
        public bool? IsActive { get; set; }
        public string OrderBy { get; set; }
        public string OrderDirection { get; set; }
        public List<string> Fields { get; set; }
        public List<string> Fieldvalues { get; set; }
        public bool IsExport { get; set; }
    }
}
