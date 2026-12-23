using Petronas.Domain.Commands.MasterData.UserSetting;
using Petronas.Domain.Services.Impl.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    /// <summary>
    /// 
    /// </summary>
    public class UserSettingController : BaseController
    {
        private readonly IUserSettingService _userSettingService;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userSettingService"></param>
        public UserSettingController(IUserSettingService userSettingService)
        {
            _userSettingService = userSettingService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/user-setting")]
        public async Task<IHttpActionResult> CreateAsync(List<UserSettingViewModel> command)
        {
            var result = await _userSettingService.Save(command);
            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("v1/user-setting")]
        public async Task<IHttpActionResult> GetListAsync(string type)
        {
            var result = await _userSettingService.GetList(new GetUserSettingCommand { Type = type });
            return Ok(result);
        }
    }
}
