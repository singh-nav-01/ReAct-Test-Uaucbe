using Petronas.Core.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Commands.MasterData.MDTypeOfPerson
{
    public class SearchMDTypeOfPersonCommand : ICommand
    {
        public string Keyword { get; set; }
        public bool IncludeInactive { get; set; } = false;
        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public string Format { get; set; } = "XLSX";
        public bool? IsActive { get; set; }
        public string OrderBy { get; set; }
        public string OrderDirection { get; set; }
    }
}
