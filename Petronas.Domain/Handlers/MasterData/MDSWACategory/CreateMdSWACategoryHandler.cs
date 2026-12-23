using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDSWACategory;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDSWACategory
{
    public class CreateMdSwaCategoryHandler : BaseHandler, ICommandHandler<CreateMDSwaCategoryCommand, bool>
    {
        #region Constructor

        private readonly IApplicationSignInManager _signInManager;

        public CreateMdSwaCategoryHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        #endregion

        #region Methods

        public bool Execute(CreateMDSwaCategoryCommand request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Execute command to create finding category master data into system.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual async Task<bool> ExecuteAsync(CreateMDSwaCategoryCommand request)
        {
            var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            Guid userId = _signInManager.CurrentUserId;

            List<Guid> CurrentuserRoleIds = await unitOfWork.UserRepository.GetQuery()
                .Where(t => t.Id == userId)
                .SelectMany(t => t.Roles.Select(r => r.RoleId))
                .ToListAsync();

            List<string> lstCurrentUserRoleName = await unitOfWork.RoleRepository.GetQuery()
                .Where(a => CurrentuserRoleIds.Contains(a.Id))
                .Select(b => b.Name).ToListAsync();

            var swaCategoryRepository = unitOfWork.MDSWACategoryRepository;

            var opu = await unitOfWork.MDEnterpriseRepository.GetByIdAsync(mdEnterpriseId);

            var lstOpuIds = new List<Guid>()
            {
                opu.Id
            };

            while (true)
            {
                if (opu.EnterpriseParentId.HasValue)
                {
                    lstOpuIds.Add(opu.EnterpriseParentId.Value);
                    opu = opu.EnterpriseParent;
                }
                else
                {
                    break;
                }
            }

            if (lstOpuIds.Count == 1 && lstCurrentUserRoleName.Contains(Constant.UserRole.UAUCAdministrator))
            {
                var exist = await swaCategoryRepository.GetQuery(true).AnyAsync(x => x.Name == request.Name);
                if (exist)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + "The swa category name already exists.");
                }
                var entity = new Petronas.Model.Entities.MDSWACategory();
                entity.Id = Guid.NewGuid();
                entity.Name = request.Name;
                entity.Description = request.Description;
                entity.IsActive = request.IsActive;
                entity.Type = request.Type;
                entity.MDEnterpriseId = mdEnterpriseId;
                entity.ColorCode = request.Color;

                swaCategoryRepository.Add(entity);

                await unitOfWork.SaveChangesAsync();

                return true;
            }
            else
            {
                throw new ArgumentException($"Current user doesn't have permission or is not being PETRONAS Group level so this SWA Category cannot be added or edited! Please try again!");
            }
        }

        #endregion
    }
}