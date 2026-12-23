
using Petronas.Domain.ViewModel.MasterData;
using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class UaucReportOtherResumptionAuthorityViewModel : MasterDataBaseViewModel
    {
        public string RoleName { get; set; }
        public Guid? UAUCReportId { get; set; }
        public Guid? UserId { get; set; }
        public string Email { get; set; }
        public string LocationName { get; set; }
        public string OpuName { get; set; }
        public string RoleGroupPropertyName { get; set; }
        public string UserName { get; set; }
        public string Description { get; set; }
        public string DepartmentName { get; set; }
    }
}