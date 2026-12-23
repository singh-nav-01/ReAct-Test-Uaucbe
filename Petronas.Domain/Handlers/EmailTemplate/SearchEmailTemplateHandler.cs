using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.EmailTemplate
{
    public class SearchEmailTemplateHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<EmailTemplateViewModel>>
    {
        public SearchEmailTemplateHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<EmailTemplateViewModel>> ExecuteAsync(SearchCommand request)
        {
            var q = unitOfWork.EmailTemplateRepository.GetQuery();

            //filter data
            if (!string.IsNullOrWhiteSpace(request.Keyword))
                q = q.Where(c => c.Name.Contains(request.Keyword));

            if (request.IsActive.HasValue)
                q = q.Where(c => c.IsActive == request.IsActive.Value);

            //get result
            var totalCount = await q.CountAsync();

            var query = q
                .Select(m => new EmailTemplateViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    EmailSubject = m.EmailSubject,
                    EmailBody = m.EmailBody,
                    Description = m.Description,
                    UpdatedAt = m.UpdatedAt,
                    UpdatedBy = m.UpdatedBy.DisplayName
                    //IsActive = s.IsActive
                });

            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var results = await query.Skip(request.PageNumber * request.PageSize).Take(request.PageSize).ToListAsync();

            return new PaginatedResult<EmailTemplateViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
