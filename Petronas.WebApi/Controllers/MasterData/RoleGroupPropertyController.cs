using Petronas.Domain.Commands.RoleGroupProperty;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.MasterData;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/roleGroupProperty")]
    public class RoleGroupPropertyController : CrudBaseController<RoleGroupPropertyViewModel, CreateRoleGroupPropertyCommand, UpdateRoleGroupPropertyCommand, SearchRoleGroupPropertyCommand>
    {
        ///<Summary>
        /// 
        ///</Summary>
        public RoleGroupPropertyController(ICrudServiceBase<RoleGroupPropertyViewModel, CreateRoleGroupPropertyCommand, UpdateRoleGroupPropertyCommand, SearchRoleGroupPropertyCommand> service) : base(service)
        {
        }
    }
}