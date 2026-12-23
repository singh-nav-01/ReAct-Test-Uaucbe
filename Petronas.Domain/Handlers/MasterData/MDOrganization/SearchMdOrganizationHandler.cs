using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDOrganization;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDOrganization
{
    public class SearchMdOrganizationHandler : BaseHandler, ICommandHandler<SearchMdOrganizationCommand, PaginatedResult<MDOrganizationViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchMdOrganizationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
           base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<MDOrganizationViewModel> Execute(SearchMdOrganizationCommand request)
        {
            throw new NotImplementedException();
        }
        public async Task<PaginatedResult<MDOrganizationViewModel>> ExecuteAsync(SearchMdOrganizationCommand request)
        {

            var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var q = unitOfWork.MDOrganizationRepository.GetQuery(true).Where(o => o.MDEnterpriseId == mdEnterpriseId);

            //filter data
            if (request.IsActiveOrganization != null)
            {
                q = q.Where(c => c.OrganizationStatus == request.IsActiveOrganization);
            }

            if (request.OrganizationName != null)
            {
                q = q.Where(c => c.Name.Contains(request.OrganizationName));
            }

            if (request.OrganizationType != null)
            {
                q = q.Where(c => c.OrganizationType == request.OrganizationType);
            }

            if (request.Description != null)
            {
                q = q.Where(c => c.Description.Contains(request.Description));
            }

            //get result
            var totalCount = await q.CountAsync();

            var query = q
                .Select(o => new MDOrganizationViewModel()
                {
                    Id = o.Id,
                    OrganizationName = o.Name,
                    OrganizationShortName = o.ShortName,
                    OrganizationType = o.OrganizationType,
                    Description = o.Description,
                    OrganizationStatus = o.OrganizationStatus == Constant.STATUS_ACTIVE ? "ACTIVE" : "INACTIVE",
                    OrganizationCode = o.Code,
                    RegistrationNumber = o.RegistrationNumber,
                    RegistrationDate = o.RegistrationDate,
                    ContactNumber = o.ContactNumber
                });

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                query = query.OrderBy(o => o.OrganizationName);
            }
            else
            {
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            IQueryable<MDOrganizationViewModel> organizations = query;
            if (request.PageSize != 0)
            {
                organizations = query.Skip(request.PageNumber * request.PageSize).Take(request.PageSize);
            }

            return new PaginatedResult<MDOrganizationViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                organizations.ToList());
        }
    }
}
