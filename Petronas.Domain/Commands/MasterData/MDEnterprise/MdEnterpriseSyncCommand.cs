using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class MdEnterpriseSyncCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Guid? ParentEnterpriseId { get; set; }

        public Guid EnterpriseTypeId { get; set; }

        public bool IsActive { get; set; }

        public bool? IsDomestic { get; set; }

        public Guid? CountryId { get; set; }

        public int Sequence { get; set; }

        public Guid? LogoId { get; set; }
        public string SHIELDValue { get; set; }
    }
}
