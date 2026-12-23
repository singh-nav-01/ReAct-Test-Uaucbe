using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.Services;
using Petronas.Model.Entities;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class CreateUAUCReportOtherResumptionAuthorityHandler : BaseHandler, ICommandHandler<CreateUAUCReportOtherResumptionAuthorityCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly ILogRequestService _logRequestService;

        public CreateUAUCReportOtherResumptionAuthorityHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager, PetronasUserManager userManager, PetronasRoleManager roleManager, ILogRequestService logRequestService) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _logRequestService = logRequestService;
        }
        public bool Execute(CreateUAUCReportOtherResumptionAuthorityCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateUAUCReportOtherResumptionAuthorityCommand request)
        {
            try
            {
                var user = await unitOfWork.UserRepository.GetQuery().Where(c => c.Id == request.UserId).FirstOrDefaultAsync();

                if (user != null)
                {
                    var isuaucReportOtherEndorser = await unitOfWork.UAUCReportOtherResumptionAuthorityRepository.GetQuery()
                    .AnyAsync(x => x.UAUCReportId == request.UAUCReportId &&
                                   x.UserId == request.UserId);

                    if (!isuaucReportOtherEndorser)
                    {
                        var username = UserHelper.UserNameWithoutDomain(user.UserName);

                        unitOfWork.UAUCReportOtherResumptionAuthorityRepository.Add(new UAUCReportOtherResumptionAuthority
                        {
                            UserId = user.Id,
                            UAUCReportId = request.UAUCReportId,
                            //only for sync data to HSE
                            UserName = username,
                            DepartmentId = request.DepartmentId
                        });

                        //update role and enterprise for endorserid
                        var role = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCResumptionAuthority);

                        var isInRole = await _userManager.IsInRoleAsync(user.Id, role.Name);

                        if (!isInRole)
                        {
                            await UserHelper.AddUserRole(unitOfWork, user.Id, role.Name);
                        }

                        var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                        var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
                        if (uaucReport != null)
                        {
                            mdEnterpriseId = uaucReport.MDEnterpriseId;
                        }

                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, mdEnterpriseId);
                        await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCResumptionAuthority, user.Id, mdEnterpriseId);
                        UaucFunctionHelper.UpdateUserDepartment(unitOfWork, user.Id, request.DepartmentId, mdEnterpriseId);
                    }
                }

                await unitOfWork.SaveChangesAsync();


                return true;
            }
            catch (Exception ex)
            {
                await _logRequestService.Log(request, ex);
                return true;
            }
        }
    }
}
