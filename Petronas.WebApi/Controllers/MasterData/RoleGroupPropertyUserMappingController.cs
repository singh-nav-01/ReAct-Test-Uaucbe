using Petronas.Domain.Commands.RoleGroupPropertyUserMapping;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.MasterData;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/roleGroupPropertyUserMapping")]
    public class RoleGroupPropertyUserMappingController : CrudBaseController<RoleGroupPropertyUserMappingViewModel, CreateRoleGroupPropertyUserMappingCommand, UpdateRoleGroupPropertyUserMappingCommand, SearchRoleGroupPropertyUserMappingCommand>
    {
        ///<Summary>
        /// 
        ///</Summary>
        public RoleGroupPropertyUserMappingController(ICrudServiceBase<RoleGroupPropertyUserMappingViewModel, CreateRoleGroupPropertyUserMappingCommand, UpdateRoleGroupPropertyUserMappingCommand, SearchRoleGroupPropertyUserMappingCommand> service) : base(service)
        {
        }
    }
}
