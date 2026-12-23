using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Company
{
    internal class CreateMdCompanyHandler : BaseHandler, ICommandHandler<CreateMdCompanyCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public CreateMdCompanyHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(CreateMdCompanyCommand request)
        {
            var exists = await unitOfWork.OracleCompanyRepository.GetQuery().AnyAsync(x => x.Name == request.Name);

            if (exists)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The Company name already exists.");
            }

            var id = Guid.NewGuid();

            var entity = new Model.Entities.OracleCompany
            {
                Id = id,
                Name = request.Name,
                Oid = id.ToString(),
                Description = request.Description,
                InsertedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            unitOfWork.OracleCompanyRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
