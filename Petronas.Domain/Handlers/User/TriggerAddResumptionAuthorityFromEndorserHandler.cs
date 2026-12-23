using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class TriggerAddResumptionAuthorityFromEndorserHandler : BaseHandler, ICommandHandler<TriggerAddResumptionAuthorityFromEndorserCommand, int>
    {
        private readonly PetronasUserManager _userManager;
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public TriggerAddResumptionAuthorityFromEndorserHandler(IComponentContext componentContext, IPetronasHistoryTrackingUnitOfWork unitOfWork, PetronasUserManager userManager,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<int> ExecuteAsync(TriggerAddResumptionAuthorityFromEndorserCommand request)
        {
            var locationParentIds = unitOfWork.MDLocationRepository.GetQuery().Where(c => c.LocationParentId.HasValue).Select(c => c.LocationParentId).ToList();

            var locations = unitOfWork.MDLocationRepository.GetQuery()
                        .Where(c => !locationParentIds.Contains(c.Id))
                        .Select(c => new LocationChildModel
                        {
                            LocationId = c.Id,
                            LocationName = c.Name,
                            MDEnterpriseId = c.MDEnterpriseId
                        }).ToList();

            var locationIds = locations.Select(c => c.LocationId).ToList();
            var q = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(true)
                       .Where(a => a.RoleGroupProperty.MDLocationId.HasValue && locationIds.Contains(a.RoleGroupProperty.MDLocationId.Value) && a.RoleGroupProperty.Role.Name.Equals(Constant.UserRole.UAUCEndorser));

            int i = 0;
            foreach (var location in locations)
            {
                var roleGroupEndorsers = q.Where(c => c.RoleGroupProperty.MDLocationId == location.LocationId).Select(t => new { t.UserId, t.User.DisplayName }).AsEnumerable().GroupBy(t => t.UserId).Select(t =>
                          new RoleGroupUserLocationViewModel
                          {
                              UserId = t.Key,
                              UserName = t.FirstOrDefault() != null ? t.FirstOrDefault().DisplayName : string.Empty,
                              LocationId = location.LocationId,
                              LocationName = location.LocationName,
                              MDEnterpriseId = location.MDEnterpriseId

                          }).ToList();

                if (roleGroupEndorsers.Count > 0)
                {
                    // check add role group property
                    await UserHelper.AddRoleGroupPropertyLocationOnlyTrigger(unitOfWork, Constant.UserRole.UAUCResumptionAuthority
                                                                                        , location.MDEnterpriseId
                                                                                        , location.LocationId, location.LocationName);
                    foreach (var user in roleGroupEndorsers)
                    {

                        await UserHelper.AddUserRole(unitOfWork, user.UserId, Constant.UserRole.UAUCResumptionAuthority, true);

                        await UserHelper.AddRoleGroupPropertyUserMappingLocationOnlyTrigger(unitOfWork, Constant.UserRole.UAUCResumptionAuthority
                                                                                            , user.UserId, user.MDEnterpriseId
                                                                                            , user.LocationId, user.LocationName);
                        i++;
                    }

                }
            }
            unitOfWork.SaveChanges();
            return i;
        }
    }
}
public class LocationChildModel
{
    public Guid LocationId { get; set; }
    public string LocationName { get; set; }
    public Guid MDEnterpriseId { get; set; }

}

public class RoleGroupUserLocationViewModel
{
    public Guid UserId { get; set; }
    public string UserName { get; set; }

    public Guid LocationId { get; set; }
    public string LocationName { get; set; }
    public Guid MDEnterpriseId { get; set; }

}