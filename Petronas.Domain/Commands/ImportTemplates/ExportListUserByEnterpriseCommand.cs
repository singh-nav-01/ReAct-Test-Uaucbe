using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.ImportTemplates
{
    public class ExportListUserByEnterpriseCommand : ICommand
    {
        public Guid EnterpriseId { get; set; }
    }
}
