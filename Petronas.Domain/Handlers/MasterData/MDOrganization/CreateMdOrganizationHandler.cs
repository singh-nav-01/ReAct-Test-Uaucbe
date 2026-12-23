using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDOrganization;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDOrganization
{
    public class CreateMdOrganizationHandler : BaseHandler, ICommandHandler<CreateMDOrganizationCommand, bool>
    {

        #region Constructor

        private readonly IApplicationSignInManager _signInManager;

        public CreateMdOrganizationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        #endregion
        #region Methods
        /// <summary>
        ///     Execute command to create organization master data into system.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual async Task<bool> ExecuteAsync(CreateMDOrganizationCommand request)
        {
            var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var organizationRepository = unitOfWork.MDOrganizationRepository;

            // validate
            var exist = await organizationRepository.GetQuery().AnyAsync(x => x.Name == request.OrganizationName);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The organization name already exists.");
            }

            var entity = new Petronas.Model.Entities.MasterData.MDOrganization();
            entity.Id = Guid.NewGuid();
            entity.Name = request.OrganizationName;
            entity.Description = request.Description;
            entity.OrganizationStatus = request.IsActive ? "Active" : "InActive";
            entity.ShortName = request.OrganizationShortName;
            entity.OrganizationType = request.OrganizationType;
            entity.Code = request.OrganizationCode;
            entity.RegistrationNumber = request.RegistrationNumber;
            entity.RegistrationDate = request.RegistrationDate;
            entity.ContactNumber = request.ContactNumber;
            entity.FaxNumber = request.FaxNumber;
            entity.Url = request.Url;
            entity.IsActive = true;
            entity.MDEnterpriseId = mdEnterpriseId;

            organizationRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion
    }
}
