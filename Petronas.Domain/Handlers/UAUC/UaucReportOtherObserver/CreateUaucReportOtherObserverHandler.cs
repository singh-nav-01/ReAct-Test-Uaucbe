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

namespace Petronas.Domain.Handlers.UAUC.UaucReportOtherObserver
{
    public class CreateUaucReportOtherObserverHandler : BaseHandler, ICommandHandler<CreateOtherObserverReportCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly ILogRequestService _logRequestService;

        public CreateUaucReportOtherObserverHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager,
          PetronasRoleManager roleManager, ILogRequestService logRequestService) :
          base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _logRequestService = logRequestService;
        }
        public async Task<bool> ExecuteAsync(CreateOtherObserverReportCommand request)
        {
            try
            {
                if (request.IsRegisterUser)
                {
                    var user = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.UserId,
                        request.UserName,
                        request.DisplayName, request.Email, request.FirstName, request.LastName);

                    var uAucReportOtherObserver = await unitOfWork.UAUCReportOtherObserverRepository.GetQuery()
                        .AnyAsync(x => x.UAUCReportId == request.ReportId && x.UserId == user.Id);

                    var role = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCReporter);

                    var isInRole = await _userManager.IsInRoleAsync(user.Id, role.Name);

                    if (!isInRole)
                    {
                        await UserHelper.AddUserRole(unitOfWork, user.Id, role.Name);
                    }

                    if (!uAucReportOtherObserver)
                    {
                        var username = UserHelper.UserNameWithoutDomain(user.UserName);

                        var userQuery = unitOfWork.UserRepository.GetQuery(true).FirstOrDefault(u => u.Id == user.Id);

                        unitOfWork.UAUCReportOtherObserverRepository.Add(new Model.Entities.UAUC.UAUCReportOtherObserver
                        {
                            UserId = user.Id,
                            UAUCReportId = request.ReportId,
                            UserName = username,
                            DisplayName = userQuery?.DisplayName != null ? userQuery.DisplayName : null,
                            IsRegisterUser = request.IsRegisterUser,
                            DepartmentId = request.DepartmentId
                        });

                        var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                        var uAucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.ReportId);
                        if (uAucReport != null)
                        {
                            mdEnterpriseId = uAucReport.MDEnterpriseId;
                        }

                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, mdEnterpriseId);
                        await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCReporter, user.Id, mdEnterpriseId);

                        UaucFunctionHelper.UpdateUserDepartment(unitOfWork, user.Id, request.DepartmentId, mdEnterpriseId);
                    }
                }
                else
                {
                    var uAucReportOtherObserver = await unitOfWork.UAUCReportOtherObserverRepository.GetQuery()
                        .AnyAsync(x => x.UAUCReportId == request.ReportId && x.UserName == request.ReporterText);

                    if (!uAucReportOtherObserver)
                    {

                        unitOfWork.UAUCReportOtherObserverRepository.Add(new Model.Entities.UAUC.UAUCReportOtherObserver
                        {
                            UserId = null,
                            UAUCReportId = request.ReportId,
                            UserName = request.ReporterText,
                            DisplayName = request.ReporterText,
                            IsRegisterUser = request.IsRegisterUser,
                            DepartmentId = request.DepartmentId
                        });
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
