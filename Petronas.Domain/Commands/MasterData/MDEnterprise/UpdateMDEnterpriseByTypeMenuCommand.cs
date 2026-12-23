using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class UpdateMDEnterpriseByTypeMenuCommand : ICommand
    {
        public List<Guid> ListEnterpriseId { get; set; }
        public string EnterpriseByTypeMenu { get; set; }
    }
}
