using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("UAUCAnalyticNearRepeat")]
    public class UAUCAnalyticNearRepeat : EntityBase
    {
        [Column(TypeName = "bigint")]
        public int? Rid { get; set; }
        public string Description { get; set; }
        public bool? Duplication { get; set; }
        public string Location { get; set; }
        public Guid? LocationId { get; set; }
        public string Checklist { get; set; }
        public Guid? ChecklistId { get; set; }
        public string EntityStack { get; set; }
        public string ActivityStack { get; set; }
        public string LocationStack { get; set; }
        public string PeopleStack { get; set; }
        public string IssueStack { get; set; }

    }
}
