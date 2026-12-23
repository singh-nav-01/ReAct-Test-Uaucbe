using System;

namespace Petronas.Model
{
    public interface ISingleEnterpriseBase : IEntityBase
    {
        Guid MDEnterpriseId { get; set; }
    }
}
