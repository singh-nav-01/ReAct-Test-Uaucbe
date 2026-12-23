using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDOrganization;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDOrganization
{
    public class GetMdOrganizationByIdHandler : BaseHandler, ICommandHandler<GetOrganizationByIdCommand, GetMdOrganizationViewModel>
    {
        public GetMdOrganizationByIdHandler(IPetronasUnitOfWork unitOfWork) :
          base(unitOfWork)
        {
        }

        public GetMdOrganizationViewModel Execute(GetOrganizationByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<GetMdOrganizationViewModel> ExecuteAsync(GetOrganizationByIdCommand request)
        {
            var result = await unitOfWork.MDOrganizationRepository.GetQuery(true).Where(o => o.Id == request.Id)
                .Select(o => new GetMdOrganizationViewModel
                {
                    Id = o.Id,
                    OrganizationName = o.Name,
                    OrganizationShortName = o.ShortName,
                    OrganizationType = o.OrganizationType,
                    OrganizationCode = o.Code,
                    Description = o.Description,
                    IsActive = o.OrganizationStatus == Constant.STATUS_ACTIVE ? true : false,
                    RegistrationNumber = o.RegistrationNumber,
                    RegistrationDate = o.RegistrationDate,
                    ContactNumber = o.ContactNumber,
                    FaxNumber = o.FaxNumber,
                    Url = o.Url
                }).FirstOrDefaultAsync();

            return result;
        }
    }
}
