using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDLocation
{
    public class CreateUpdateMDLocationCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string EmailTenantCare { get; set; }
        public Guid? HeadOfDepartmentId { get; set; }
        public Guid? FocalId { get; set; }
        public Guid LocationTypeId { get; set; }
        public Guid? ParentLocationId { get; set; }
        public Guid? EnterpriseId { get; set; }
        public bool? IsOnShore { get; set; }
        public bool IsEdit { get; set; }
        public bool IsActive { get; set; }
        public bool? IsPerformanceReportRequired { get; set; }
        public Guid? IntegratedLocationId { get; set; }

        public bool? IsHideForUAUC { get; set; }
        public Guid? MDEnterprisePdtId { get; set; }
        public bool? IsProcessArea { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
