using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class EnterpriseStructureEventGridModel
    {
        public EnterpriseEventGridModel Enterprise { get; set; }
        public EnterpriseTypeEventGridModel EnterpriseType { get; set; }
        public CountryEventGridModel Country { get; set; }
    }

    public class EnterpriseEventGridModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public Guid? EnterpriseTypeId { get; set; }
        public Guid? EnterpriseParentId { get; set; }
        public Guid? CountryId { get; set; }
        public bool? IsDomestic { get; set; }
        public bool IsActive { get; set; }
        public DateTime InsertedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CountryEventGridModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime InsertedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class EnterpriseTypeEventGridModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime InsertedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
