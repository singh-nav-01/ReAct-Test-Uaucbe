using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.OwinContext;
using Petronas.Data.RequestModel;
using Petronas.Data.ResponseModel;
using Petronas.Model.Entities.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Domain.Handlers.User
{
    public class CheckIsValidUserHandler : ICommandHandler<AuthenticationRequest, ResponseModel>
    {
        private readonly IPetronasUnitOfWork _unitOfWork;

        public CheckIsValidUserHandler(IPetronasUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        private ApplicationRoleManager _roleManager;

        public ApplicationRoleManager RoleManager
        {
            get
            {
                return _roleManager ?? HttpContext.Current.GetOwinContext().Get<ApplicationRoleManager>();
            }
            private set
            {
                _roleManager = value;
            }
        }

        private ApplicationUserManager _userManager;

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.Current.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public async Task<ResponseModel> ExecuteAsync(AuthenticationRequest request)
        {
            try
            {
                var isValidUser = false;
                var isUserExist = true;
                var userName = request.UserName;
                var ssoToken = string.Empty;

                var userManager = HttpContext.Current.GetOwinContext().GetUserManager<ApplicationUserManager>();
                var singInManger = HttpContext.Current.GetOwinContext().Get<ApplicationSignInManager>();

                //DB
                var user = userManager.FindByName(request.UserName);
                if (user != null)
                {
                    isUserExist = true;
                    var isValid = singInManger.UserManager.CheckPassword(user, request.Password);
                    if (isValid)
                    {
                        isValidUser = true;
                        userName = user.UserName;
                        singInManger.SignIn(user, true, true);
                    }
                    else
                        isValidUser = false;
                }
                else
                {
                    isUserExist = false;
                }

                var currentUser = userManager.FindByName(request.UserName);
                var data = new AuthenticationResponse()
                {
                    IsUserExist = true,
                    IsValid = true,
                    UserName = currentUser.UserName
                };

                AddCurrentUserData(currentUser, data);


                return new ResponseModel()
                {
                    Data = data
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel(ex);
            }
        }

        public void AddCurrentUserData(ApplicationUser user, AuthenticationResponse response)
        {

            var roleIds = user.Roles.Select(t => t.RoleId).ToList();
            response.UserName = user.UserName;
            response.DisplayName = user.DisplayName ?? string.Empty;
            response.UserId = user.Id;
            response.RoleNames = string.Join(";", UserManager.GetRoles(user.Id).ToList()) ?? string.Empty;
            response.RoleIds = string.Join(";", roleIds) ?? string.Empty;
            response.Email = user.Email ?? string.Empty;
        }
    }
}
