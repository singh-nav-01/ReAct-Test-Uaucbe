using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class CreateMDEnterpriseCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }
        public Guid MDEnterpriseTypeId { get; set; }
        public Guid? EnterpriseParentId { get; set; }
        public bool IsActive { get; set; }
        public Guid UhseTenantId { get; set; }
        public string ColorCode { get; set; }
    }
}
