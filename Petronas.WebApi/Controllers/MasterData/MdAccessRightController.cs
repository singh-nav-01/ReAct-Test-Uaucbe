using Petronas.Domain.Commands;
using Petronas.Domain.Commands.AccessRight;
using Petronas.Domain.Services;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/mdAccessRight")]
    public class MDAccessRightController : CrudBaseController<MDAccessRightViewModel, CreateMDAccessRightCommand, UpdateMDAccessRightCommand, SearchCommand>
    {
        readonly IMDAccessRightService _iMDAccessRightService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDAccessRightController(ICrudServiceBase<MDAccessRightViewModel, CreateMDAccessRightCommand, UpdateMDAccessRightCommand, SearchCommand> service, IMDAccessRightService iMDAccessRightService) : base(service)
        {
            _iMDAccessRightService = iMDAccessRightService;
        }
    }
}