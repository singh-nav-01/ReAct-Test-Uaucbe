using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDOrganization;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDOrganization
{
    public class UpdateMdOrganizationHandler : BaseHandler, ICommandHandler<UpdateMdOrganizationCommand, bool>
    {

        #region Methods

        public UpdateMdOrganizationHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        #endregion

        #region Methods

        public bool Execute(UpdateMdOrganizationCommand request)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Execute edit organization action.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> ExecuteAsync(UpdateMdOrganizationCommand request)
        {
            var entity = await unitOfWork.MDOrganizationRepository.GetQuery(true).FirstOrDefaultAsync(m => m.Id == request.Id);
            if (entity == null) return false;  //no entity found

            //update data
            entity.Name = request.OrganizationName;
            entity.ShortName = request.OrganizationShortName;
            entity.OrganizationType = request.OrganizationType;
            entity.Code = request.OrganizationCode;
            entity.Description = request.Description;
            entity.OrganizationStatus = request.IsActive ? "Active" : "InActive";
            entity.RegistrationNumber = request.RegistrationNumber;
            entity.RegistrationDate = request.RegistrationDate;
            entity.ContactNumber = request.ContactNumber;
            entity.FaxNumber = request.FaxNumber;
            entity.Url = request.Url;

            unitOfWork.MDOrganizationRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion
    }
}
