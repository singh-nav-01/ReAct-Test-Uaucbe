using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class GetUserOracleCompanyHandler : BaseHandler, ICommandHandler<GetUserOracleCompanyCommand, UserOracleCompanyViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetUserOracleCompanyHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<UserOracleCompanyViewModel> ExecuteAsync(GetUserOracleCompanyCommand request)
        {
            var currentUser = _signInManager.CurrentUser;
            //var result = await unitOfWork.UAUCReportRepository.GetQuery(d => d.InsertedById == currentUser.Id
            //    && !string.IsNullOrEmpty(d.CompanyOid)
            //    && d.Status != Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft)
            //    .OrderByDescending(d => d.InsertedAt)
            //    .Select(d => new UserOracleCompanyViewModel
            //    {
            //        CompanyOid = d.CompanyOid,
            //        CompanyName = d.OracleCompanyName
            //    })
            //    .FirstOrDefaultAsync();
            //if (result == null)
            //{
            var result = await unitOfWork.UserRepository.GetQueryWithInactive(d => d.Id == currentUser.Id)
                .Select(d => new UserOracleCompanyViewModel()
                {
                    CompanyOid = d.CompanyOid,
                    CompanyName = d.OracleCompanyName
                })
               .FirstOrDefaultAsync();
            if (result != null && string.IsNullOrEmpty(result.CompanyOid))
            {
                result = await unitOfWork.OracleEmployeeBasicRepository.GetQuery(d => d.Email == currentUser.Email || currentUser.UserName.EndsWith(d.ADUsername))
                   .Select(d => new UserOracleCompanyViewModel()
                   {
                       CompanyOid = d.CompanyOid,
                       CompanyName = d.CompanyName
                   })
                   .FirstOrDefaultAsync();
            }
            //}

            return result;
        }
    }
}
