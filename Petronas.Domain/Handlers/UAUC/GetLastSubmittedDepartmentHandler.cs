using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class GetLastSubmittedDepartmentHandler : BaseHandler, ICommandHandler<GetLastSubmittedDepartmentCommand, LastSubmittedDepartmentViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetLastSubmittedDepartmentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<LastSubmittedDepartmentViewModel> ExecuteAsync(GetLastSubmittedDepartmentCommand request)
        {
            var currentUserId = _signInManager.CurrentUserId;
            var enterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var lastUaucReport = await unitOfWork.UAUCReportRepository.GetQuery(d => d.InsertedById == currentUserId
                    && d.MDEnterpriseId == enterpriseId)
                .OrderByDescending(d => d.InsertedAt)
                .Select(t => new { t.LocationId, t.SponsoringDepartmentId, t.SubDepartmentId, t.CompanyOid })
                .FirstOrDefaultAsync();

            var user = await unitOfWork.UserRepository.GetByIdAsync(currentUserId);
            var departmentId = UaucFunctionHelper.GetUserDepartmentId(unitOfWork, currentUserId, enterpriseId);
            var result = new LastSubmittedDepartmentViewModel
            {
                DepartmentId = departmentId ?? lastUaucReport?.SponsoringDepartmentId,
                SubDepartmentId = lastUaucReport?.SubDepartmentId ?? user?.SubDepartmentId,
                LocationId = lastUaucReport?.LocationId,
                CompanyOid = lastUaucReport?.CompanyOid ?? user?.CompanyOid,
            };

            return result;
        }
    }
}
