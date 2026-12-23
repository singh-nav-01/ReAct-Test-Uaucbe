using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class LastSubmittedDepartmentViewModel
    {
        public Guid? DepartmentId { get; set; }
        //public string DepartmentName { get; set; }

        public Guid? LocationId { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string CompanyOid { get; set; }
    }
}