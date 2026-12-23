using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    [DataContract]
    public class OverallSubmissionDetailViewModel : ViewModel.BaseDataTableViewModel
    {
        [DataMember(Name = "reporterEmail")]
        public string ReporterEmail { get; set; }

        public string OracleCompanyName { get; set; }

        public string DepartmentName { get; set; }

        [DataMember(Name = "departmentName")]
        public string DepartmentExtend
        {
            get
            {
                if (!string.IsNullOrEmpty(OracleCompanyName))
                    return OracleCompanyName;

                if (!string.IsNullOrEmpty(DepartmentName))
                    return DepartmentName;

                return string.Empty;
            }
        }

        [DataMember(Name = "subDepartmentName")]
        public string SubDepartmentName { get; set; }

        [DataMember(Name = "totalUnsafeAct")]
        public int TotalUnsafeAct { get; set; }

        [DataMember(Name = "totalUnsafeCondition")]
        public int TotalUnsafeCondition { get; set; }

        [DataMember(Name = "totalSafeAct")]
        public int TotalSafeAct { get; set; }

        [DataMember(Name = "totalWorkFromHome")]
        public int TotalWorkFromHome { get; set; }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        public string Reporter { get; set; }
    }
}
