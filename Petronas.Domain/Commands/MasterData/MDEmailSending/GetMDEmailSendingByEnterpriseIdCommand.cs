
using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDEmailSending
{
    public class GetMDEmailSendingByEnterpriseIdCommand : ICommand
    {
        public Guid? MDEnterpriseId { get; set; }
    }
}
