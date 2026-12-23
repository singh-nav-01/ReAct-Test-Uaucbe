using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands
{
    public class SearchActionItemByReportCommand : ICommand
    {
        public Guid ReportId { get; set; }

        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public string OrderBy { get; set; }
        public string OrderDirection { get; set; }
    }
}
