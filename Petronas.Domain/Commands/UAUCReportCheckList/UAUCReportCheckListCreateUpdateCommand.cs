using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUCReportCheckList
{
    public class UAUCReportCheckListCreateUpdateCommand : ICommand
    {
        public Guid UAUCReportId { get; set; }

        public List<Guid> CheckListId { get; set; }

        public string Others { get; set; }

        public string Checklist { get; set; }
    }
}
