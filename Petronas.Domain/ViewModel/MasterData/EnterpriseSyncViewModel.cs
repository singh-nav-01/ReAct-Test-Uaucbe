using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class EnterpriseSyncViewModel
    {
        public List<CountrySyncModel> Countries { get; set; }
        public List<EnterpriseTypeSyncModel> EnterpriseTypes { get; set; }
        public List<EnterpriseSyncModel> Enterprises { get; set; }

        public string LastUpdateAt { get; set; }
    }

    public class EnterpriseSyncModel
    {
        public Guid Id { get; set; }
        public int Order { get; set; }
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }
        public Guid EnterpriseTypeId { get; set; }
        public string EnterpriseTypeName { get; set; }
        public Guid? EnterpriseParentId { get; set; }
        public string EnterpriseParentName { get; set; }
        public Guid? CountryId { get; set; }
        public string CountryName { get; set; }
        public bool? IsDomestic { get; set; }
        public bool IsActive { get; set; }
        public string UpdatedAt { get; set; }
        public string InsertedAt { get; set; }
    }

    public class CountrySyncModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string UpdatedAt { get; set; }
        public string InsertedAt { get; set; }
    }

    public class EnterpriseTypeSyncModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string UpdatedAt { get; set; }
        public string InsertedAt { get; set; }
    }
}
