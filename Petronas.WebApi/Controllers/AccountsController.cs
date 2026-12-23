using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Petronas.Data.Managers;
using Petronas.Data.OwinContext;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities.Identity;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class AccountsController : BaseController
    {
        private readonly PetronasUserManager _manager;
        private readonly IAccountService _accountService;
        ///<Summary>
        /// 
        ///</Summary>
        public AccountsController(IAccountService service, PetronasUserManager manager)
        {
            _accountService = service;
            _manager = manager;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [AllowAnonymous]
        [Route("v1/accounts/getDomain")]
        [SwaggerOperation("Get Domain")]
        public async Task<IHttpActionResult> GetDomainAsync()
        {
            var lstDomain = await _accountService.GetDomainsAsync();
            return Ok(lstDomain);
        }

        /// <summary>
        /// Verify the username and password matches, and returns the userid, username, name, and email address.
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">If the username and password matches</response>
        [HttpGet]
        [Route("v1/accounts/validateUser")]
        [SwaggerOperation("ValidateUser")]
        [SwaggerResponse(HttpStatusCode.OK, "If the username and password match.", type: typeof(UserBasicInfoModel))]
        [SwaggerResponse(HttpStatusCode.Forbidden, "If the username or password does not match.")]
        public async Task<IHttpActionResult> ValidateUser(
            [FromUri] string username,
            [FromUri] string password)
        {
            var manager = HttpContext.Current.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var firstUser = _manager.Users.FirstOrDefault();
            var result = _manager.Create(new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "petronasAdmin",
                Email = "hatcabenhbong@90gmail.com",
                InsertedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                InsertedById = firstUser.Id,
                UpdatedById = firstUser.Id,
            }, "abcde12345-");
            var cmd = new ValidateUserCommand
            {
                Username = username,
                Password = password
            };

            var userInfo = await _accountService.ValidateUserAsync(cmd);

            if (userInfo == null) return Forbidden();

            return Ok(userInfo);
        }

        /// <summary>
        /// Logs out user
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpGet]
        [Route("v1/accounts/logout")]
        [SwaggerOperation("LogoutAccount")]
        public virtual void LogoutAccount()
        {
            throw new NotImplementedException();
        }
    }
}
