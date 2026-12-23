using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDTypeOfPerson;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfPerson
{
    public class SearchMDTypeOfPersonHandler : BaseHandler, ICommandHandler<SearchMDTypeOfPersonCommand, PaginatedResult<MDTypeOfPersonViewModel>>
    {
        public SearchMDTypeOfPersonHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<PaginatedResult<MDTypeOfPersonViewModel>> ExecuteAsync(SearchMDTypeOfPersonCommand request)
        {
            var listTypeOfPerson = unitOfWork.MDTypeOfPersonRepository.GetQuery(request.IncludeInactive);
            //filter data
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                listTypeOfPerson = listTypeOfPerson.Where(c => c.TypeOfPerson.Contains(request.Keyword));
            }

            if (request.IsActive.HasValue)
            {
                listTypeOfPerson = listTypeOfPerson.Where(c => c.IsActive == request.IsActive.Value);
            }

            //get result
            var totalCount = await listTypeOfPerson.CountAsync();

            var selectedTypeOfPerson = listTypeOfPerson.Select(x => new MDTypeOfPersonViewModel
            {
                TypeOfPerson = x.TypeOfPerson,
                Description = x.Description,
                Id = x.Id,
                IsActive = x.IsActive
            });
           
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                selectedTypeOfPerson = selectedTypeOfPerson.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                selectedTypeOfPerson = selectedTypeOfPerson.OrderBy(o => o.TypeOfPerson);
            }

            var results = selectedTypeOfPerson;
            if (request.PageSize != 0)
            {
                results = selectedTypeOfPerson.Skip(request.PageNumber * request.PageSize).Take(request.PageSize);
            }

            return new PaginatedResult<MDTypeOfPersonViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                results.ToList());
        }
    }
}
