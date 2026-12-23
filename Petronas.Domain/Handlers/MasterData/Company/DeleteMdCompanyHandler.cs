using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Company
{
    public class DeleteMdCompanyHandler : BaseHandler, ICommandHandler<DeleteMdCompanyByIdCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public DeleteMdCompanyHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(DeleteMdCompanyByIdCommand request)
        {
            var company = await unitOfWork.OracleCompanyRepository.GetByIdAsync(request.Id);

            if (company == null)
                return false;

            unitOfWork.OracleCompanyRepository.Delete(company);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
