using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class UAUCByLevelTabViewModel
    {
        public UAUCByLevelTabViewModel()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        [DataMember(Name = "buId")]
        public Guid? BuId { get; set; }
        [DataMember(Name = "opuId")]
        public Guid? OpuId { get; set; }
        [DataMember(Name = "childLocationId")]
        public Guid? ChildLocationId { get; set; }
        [DataMember(Name = "childLocationLeafIds")]
        public List<Guid> ChildLocationLeafIds { get; set; }
        [DataMember(Name = "organization")]
        public string Organization { get; set; }
        [DataMember(Name = "count")]
        public int Count { get; set; }

        [DataMember(Name = "overdue")]
        public int Overdue { get; set; }
        [DataMember(Name = "overdueActionItem")]
        public int OverdueActionItem { get; set; }

        [DataMember(Name = "overdueOpenLessDays")]
        public int OverdueOpenLessDays { get; set; }
        [DataMember(Name = "overdueOpenLessDaysActionItem")]
        public int OverdueOpenLessDaysActionItem { get; set; }

        [DataMember(Name = "overdueOpenHigherDays")]
        public int OverdueOpenHigherDays { get; set; }
        [DataMember(Name = "overdueOpenHigherDaysActionItem")]
        public int OverdueOpenHigherDaysActionItem { get; set; }

        [DataMember(Name = "closedWithActionItem")]
        public int ClosedWithActionItem { get; set; }
        [DataMember(Name = "closedActionItem")]
        public int ClosedActionItem { get; set; }

        [DataMember(Name = "closedWithoutActionItem")]
        public int ClosedWithoutActionItem
        {
            get
            {
                return Closed - ClosedWithActionItem;
            }
        }

        public int Closed { get; set; }
    }
}
