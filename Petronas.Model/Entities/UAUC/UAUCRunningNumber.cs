using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities.UAUC
{
    [Table("UAUCRunningNumber")]
    public class UAUCRunningNumber : EntityBase
    {
        public int RunningNumber { get; set; }
        public int ObservationYear { get; set; }
        public Guid MDEnterpriseId { get; set; }
    }
}
