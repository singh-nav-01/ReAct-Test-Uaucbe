using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class MdLocationViewModel : MasterDataBaseViewModel
    {
        public string Name { get; set; }
        public string OpuName { get; set; }
        public string LocationTypeName { get; set; }
        public string ParentLocationName { get; set; }

        public Guid MDEnterpriseId { get; set; }
        public Guid LocationTypeId { get; set; }
        public Guid? ParentLocationId { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }

        public string EmailTenantCare { get; set; }
        public bool IsChecked { get; set; }
        public Guid? FocalId { get; set; }
        public Guid? HeadOfDepartmentId { get; set; }
        public bool? IsPerformanceReportRequired { get; set; }
        public bool? IsOnShore { get; set; }
        public Guid? IntegratedLocationId { get; set; }
        public bool? IsHideForUAUC { get; set; }
        public Guid? MDEnterprisePdtId { get; set; }
        public bool? IsProcessArea { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsLowestLevel { get; set; }
        public bool IsPdtOpu { get; set; }
    }
}
