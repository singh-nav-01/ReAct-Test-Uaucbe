using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    [DataContract]
    public class OverallSubmissionViewModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }
        [DataMember(Name = "title")]
        public string Title { get; set; }

        [DataMember(Name = "totalSubmitter")]
        public int TotalSubmitter { get; set; }

        [DataMember(Name = "totalSubmitByDepartment")]
        public int TotalSubmitByDepartment { get; set; }

        [DataMember(Name = "totalRecord")]
        public int TotalRecord { get; set; }
    }
}
