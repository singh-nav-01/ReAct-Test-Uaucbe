using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RoleGroupPropertyUserMapping;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using UserHelper = Petronas.Domain.Helpers.UserHelper;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupPropertyUserMapping
{

    public class CreateRoleGroupPropertyUserMappingHandler : BaseHandler, ICommandHandler<CreateRoleGroupPropertyUserMappingCommand, RoleGroupPropertyUserMappingViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        public CreateRoleGroupPropertyUserMappingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            PetronasUserManager userManager, PetronasRoleManager roleManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<RoleGroupPropertyUserMappingViewModel> ExecuteAsync(CreateRoleGroupPropertyUserMappingCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            Model.Entities.MDRoleGroupProperty roleGroupProperty = null;

            //if (opuId == null)
            //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect user opu. Please try again!");

            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == request.RoleId);

            if (request.MdLocationId.HasValue)
            {
                return await AddUserIntoListLocation(request);
            }

            if (!request.RoleGroupPropertyId.HasValue)
            {

                if (role != null && role.MDRoleGroupProperties != null && !role.MDRoleGroupProperties.Any(x => x.MDLocationId == request.MdLocationId && x.RoleId == request.RoleId && x.MDEnterpriseId == opuId))
                {
                    var enterpriseName = await unitOfWork.MDEnterpriseRepository.GetQuery()
                          .Where(x => x.Id == opuId)
                          .Select(x => x.Name).FirstOrDefaultAsync();

                    var roleGroupPropertyName = enterpriseName + "_" + role.Name;
                    if (request.MdLocationId.HasValue)
                    {
                        var locationName = await unitOfWork.MDLocationRepository.GetQuery()
                             .Where(x => x.Id == request.MdLocationId.Value)
                             .Select(x => x.Name).FirstOrDefaultAsync();
                        roleGroupPropertyName = enterpriseName + "_" + locationName + "_" + role.Name;
                    }
                    //Create RoleGroupProperty
                    roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = Guid.NewGuid(),
                        Name = roleGroupPropertyName,
                        Description = roleGroupPropertyName,
                        RoleId = role.Id,
                        MDEnterpriseId = opuId,
                        MDLocationId = request.MdLocationId,
                        RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                        IsActive = true,
                    };

                    role.MDRoleGroupProperties.Add(roleGroupProperty);
                    await unitOfWork.SaveChangesAsync();
                }
            }

            //Get RoleGroupProperty by Id
            if (roleGroupProperty == null)
            {
                if (request.MdLocationId != null && request.MdLocationId != Guid.Empty)
                {
                    roleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(true).FirstOrDefaultAsync(x => x.Id == request.RoleGroupPropertyId || (x.MDLocationId == request.MdLocationId && x.RoleId == request.RoleId && x.MDEnterpriseId == opuId));
                }
                else
                {
                    roleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(true).FirstOrDefaultAsync(x => x.Id == request.RoleGroupPropertyId || (x.MDLocationId == null && x.RoleId == request.RoleId && x.MDEnterpriseId == opuId));
                }
            }


            if (roleGroupProperty == null)
                return null;

            //// only petronas user can be endorser
            //var credentialSourceList = unitOfWork.CredentialSourceRepository.GetQuery().Select(c => c.DomainName + "\\").ToList();
            //if (string.IsNullOrEmpty(request.UserName) || credentialSourceList.Contains(request.UserName))
            //{
            //    return null;
            //}


            if (string.IsNullOrEmpty(request.UserName) && request.UserId == Guid.Empty)
            {
                return null;
            }

            var user = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.UserId, request.UserName,
              request.DisplayName, request.Email, request.FirstName, request.LastName);

            //validate
            var exist = roleGroupProperty.RoleGroupPropertyUserMappings.Any(x => x.UserId == user.Id && x.RoleGroupPropertyId == roleGroupProperty.Id);

            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "Not allow duplicates role group user property mapping.");
            }

            var entity = new RoleGroupPropertyUserMapping
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                RoleGroupPropertyId = roleGroupProperty.Id,
                IsActive = request.IsActive
            };

            unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);

            //
            if (role != null)
            {
                var isInRole = await _userManager.IsInRoleAsync(user.Id, role.Name);

                if (!isInRole)
                {
                    await UserHelper.AddUserRole(unitOfWork, user.Id, role.Name);
                }
            }

            await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, opuId);

            await unitOfWork.SaveChangesAsync();

            return new RoleGroupPropertyUserMappingViewModel { Id = entity.Id };

        }


        public async Task<RoleGroupPropertyUserMappingViewModel> AddUserIntoListLocation(
            CreateRoleGroupPropertyUserMappingCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();


            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == request.RoleId);

            var enterpriseName = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(x => x.Id == opuId)
                .Select(x => x.Name).FirstOrDefaultAsync();

            var lstLocations = await unitOfWork.MDLocationRepository.GetQuery(t => t.MDEnterpriseId == opuId).Select(
                t => new
                {
                    t.Id,
                    t.LocationParentId,
                    t.Name
                }).ToListAsync();

            var lstMappings = lstLocations.Select(t => new LocationParentIdModel()
            {
                Id = t.Id,
                LocationParentId = t.LocationParentId
            }).ToList();

            var lstLocationIds = new List<Guid>();

            if (request.MdLocationId.HasValue)
            {
                lstLocationIds = EnterpriseLocationHelper.GetAllChildLocationIds(lstMappings, request.MdLocationId.Value,
                    lstLocationIds);
            }

            if (string.IsNullOrEmpty(request.UserName) && request.UserId == Guid.Empty)
            {
                return null;
            }

            var user = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.UserId,
                request.UserName,
                request.DisplayName, request.Email, request.FirstName, request.LastName);

            Guid? newEntityId = null;

            var lstRoleGroupProperties = await unitOfWork.MDRoleGroupPropertyRepository
                .GetQuery(t => t.RoleId == request.RoleId && t.MDEnterpriseId == opuId).Select(t => new
                {
                    t.Id,
                    t.MDLocationId,
                    t.RoleId,
                    t.MDEnterpriseId
                }).ToListAsync();


            foreach (var locationId in lstLocationIds)
            {
                Model.Entities.MDRoleGroupProperty roleGroupProperty = null;
                if (!request.RoleGroupPropertyId.HasValue)
                {

                    if (role != null && !lstRoleGroupProperties.Any(x =>
                            x.MDLocationId == locationId && x.RoleId == request.RoleId &&
                            x.MDEnterpriseId == opuId))
                    {
                        var locationName = lstLocations
                            .Where(x => x.Id == locationId)
                            .Select(x => x.Name).FirstOrDefault();
                        var roleGroupPropertyName = enterpriseName + "_" + locationName + "_" + role.Name;
                        //Create RoleGroupProperty
                        roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                        {
                            Id = Guid.NewGuid(),
                            Name = roleGroupPropertyName,
                            Description = roleGroupPropertyName,
                            RoleId = role.Id,
                            MDEnterpriseId = opuId,
                            MDLocationId = locationId,
                            RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                            IsActive = true,
                        };

                        role.MDRoleGroupProperties.Add(roleGroupProperty);
                        await unitOfWork.SaveChangesAsync();
                    }
                }

                //Get RoleGroupProperty by Id
                if (roleGroupProperty == null)
                {
                    if (locationId != Guid.Empty)
                    {
                        roleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(true)
                            .FirstOrDefaultAsync(x =>
                                x.Id == request.RoleGroupPropertyId || (x.MDLocationId == locationId &&
                                                                        x.RoleId == request.RoleId &&
                                                                        x.MDEnterpriseId == opuId));
                    }
                }

                if (roleGroupProperty == null)
                    return null;

                //validate
                var exist = roleGroupProperty.RoleGroupPropertyUserMappings.Any(x =>
                    x.UserId == user.Id && x.RoleGroupPropertyId == roleGroupProperty.Id);

                if (exist)
                {
                    continue;
                }

                var entity = new RoleGroupPropertyUserMapping
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    RoleGroupPropertyId = roleGroupProperty.Id,
                    IsActive = request.IsActive
                };

                if (!newEntityId.HasValue)
                {
                    newEntityId = entity.Id;
                }

                unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);

            }
            if (role != null)
            {
                var isInRole = await _userManager.IsInRoleAsync(user.Id, role.Name);

                if (!isInRole)
                {
                    await UserHelper.AddUserRole(unitOfWork, user.Id, role.Name);
                }
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, opuId);
            await unitOfWork.SaveChangesAsync();

            return new RoleGroupPropertyUserMappingViewModel { Id = newEntityId.Value };

        }
    }
}
