using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class MDEnterpriseViewModel : MasterDataBaseViewModel
    {
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }
        public Guid MDEnterpriseTypeId { get; set; }
        public string MdEnterpriseType { get; set; }
        public Guid? EnterpriseParentId { get; set; }
        public string EnterpriseParentName { get; set; }
        public Guid UhseTenantId { get; set; }
        public bool? IsTenantCare { get; set; }

    }
}
