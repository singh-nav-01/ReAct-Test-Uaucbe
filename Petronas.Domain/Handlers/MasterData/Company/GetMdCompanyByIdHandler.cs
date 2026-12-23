using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Company
{
    internal class GetMdCompanyByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, MdCompanyViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetMdCompanyByIdHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<MdCompanyViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var company = await unitOfWork.OracleCompanyRepository.GetQuery()
                               .Where(x => x.Id == request.Id)
                               .FirstOrDefaultAsync();

            return company != null ? new MdCompanyViewModel
            {
                Id = company.Id,
                Name = company.Name,
                Oid = company.Oid,
                Description = company.Description,
                UpdatedAt = company.UpdatedAt,
            } : null;
        }
    }
}
