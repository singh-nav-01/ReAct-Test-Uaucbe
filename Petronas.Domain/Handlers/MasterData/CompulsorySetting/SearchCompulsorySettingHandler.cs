using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData.CompulsorySetting;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.CompulsorySetting
{
    public class SearchCompulsorySettingHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MDCompulsorySettingViewModel>>
    {
        private readonly List<string> LstField = new List<string>()
        {
            "Company","Department"
        };

        private readonly IApplicationSignInManager _signInManager;
        public SearchCompulsorySettingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<MDCompulsorySettingViewModel>> ExecuteAsync(SearchCommand request)
        {
            var enterpriseSelectedId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var lstEnterpriseTemp = new List<Guid>()
            {
                enterpriseSelectedId
            };

            var lstEnterpriseParentId = EnterpriseHelper.GetListEnterpriseParentId(enterpriseSelectedId, lstEnterpriseTemp);
            if (lstEnterpriseParentId.Any())
                lstEnterpriseTemp.AddRange(lstEnterpriseParentId);
            else
            {
                var lstEnterpriseChildId = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseSelectedId);
                if (lstEnterpriseChildId.Any())
                    lstEnterpriseTemp.AddRange(lstEnterpriseChildId);
            }

            var query = unitOfWork.MDCompulsorySettingRepository.GetQuery(true)
                        .Where(x => lstEnterpriseTemp.Contains(x.EnterpriseId.Value));

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                query = query.OrderByDescending(t => t.InsertedAt);
            }
            else
            {
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var result = await query.Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var compulsorySetting = result.Select(t => new MDCompulsorySettingViewModel()
            {
                Id = t.Id,
                Name = t.Name,
                Type = !string.IsNullOrEmpty(t.Type) ? t.Type.Split(',').ToList() : new List<string>(),
                IsCompulsory = t.IsCompulsory,
                UpdatedAt = t.UpdatedAt,
                UpdatedBy = t.UpdatedBy.DisplayName,
                IsActive = t.IsActive,
                LastUpdateAt = t.UpdatedAt.ToString("dd MMM yyyy h:mm tt"),
                EnterpriseId = t.EnterpriseId
            });

            var data = new List<MDCompulsorySettingViewModel>();

            foreach (var field in LstField)
            {
                foreach (var parentId in lstEnterpriseTemp)
                {
                    var compulsorySettingByEnterpriseId = compulsorySetting.FirstOrDefault(x => x.Name == field && x.EnterpriseId == parentId);
                    if (compulsorySettingByEnterpriseId != null)
                    {
                        data.Add(compulsorySettingByEnterpriseId);
                        break;
                    }
                }
            }

            return new PaginatedResult<MDCompulsorySettingViewModel>(request.PageNumber, request.PageSize, query.Count(),
                data);
        }
    }
}
