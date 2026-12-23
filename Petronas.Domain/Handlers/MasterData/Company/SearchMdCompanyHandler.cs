using DocumentFormat.OpenXml.ExtendedProperties;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Company
{
    internal class SearchMdCompanyHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MdCompanyViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public SearchMdCompanyHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<MdCompanyViewModel>> ExecuteAsync(SearchCommand request)
        {
            var q = unitOfWork.OracleCompanyRepository.GetQuery();

            if (!string.IsNullOrWhiteSpace(request.Name))
                q = q.Where(c => c.Name.Contains(request.Name));

            var totalCount = await q.CountAsync();

            var query = q.Select(x => new MdCompanyViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Oid = x.Oid,
                Description = x.Description,
                UpdatedAt = x.UpdatedAt,
               
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var results = await query.Skip(request.PageNumber * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<MdCompanyViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
