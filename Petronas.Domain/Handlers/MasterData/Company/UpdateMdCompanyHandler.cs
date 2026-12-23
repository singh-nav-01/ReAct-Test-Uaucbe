using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Company
{
    public class UpdateMdCompanyHandler : BaseHandler, ICommandHandler<UpdateMdCompanyCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public UpdateMdCompanyHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(UpdateMdCompanyCommand request)
        {
            var query = unitOfWork.OracleCompanyRepository.GetQuery();

            var companyQuery = query.Where(x => x.Id != request.Id);

            var duplicateName = await companyQuery.Where(x => x.Name.ToLower() == request.Name.ToLower()).AnyAsync();

            if (duplicateName)
                throw new ArgumentException(Constant.ErrorFromServer + $"This company name {request.Name} is already exists.");

            var companyById = await query
                                        .Where(x => x.Id == request.Id)
                                        .FirstOrDefaultAsync();

            companyById.Name = request.Name;
            companyById.Description = request.Description;
            companyById.UpdatedAt = DateTime.Now;

            unitOfWork.OracleCompanyRepository.Update(companyById);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
