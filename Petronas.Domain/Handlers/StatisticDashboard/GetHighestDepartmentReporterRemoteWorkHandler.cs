using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class GetHighestDepartmentReporterRemoteWorkHandler : BaseStatisticDashboardHandler, ICommandHandler<GetHighestDepartmentReporterRemoteWorkCommand, HighestDepartmentReporterRemoteWorkViewModel>
    {
        public GetHighestDepartmentReporterRemoteWorkHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<HighestDepartmentReporterRemoteWorkViewModel> ExecuteAsync(GetHighestDepartmentReporterRemoteWorkCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var result = new HighestDepartmentReporterRemoteWorkViewModel();

            var query = unitOfWork.UAUCReportRepository.GetQuery(u => u.IsWFH);
            query = this.ApplyFilter(query, request);

            var joinedQuery = query.Select(t => new
            {
                Department = !string.IsNullOrEmpty(t.Department)
                    ? t.Department
                    : (t.SponsoringDepartmentId.HasValue ? t.SponsoringDepartment.Name : string.Empty)
            });

            var highestDepartmentQuery = from u in joinedQuery
                                         where !string.IsNullOrEmpty(u.Department)
                                         group u by u.Department
                                    into g
                                         orderby g.Count() descending
                                         select new HighestDepartmentReporterRemoteWorkModel()
                                         {
                                             Id = Guid.NewGuid(),
                                             Name = g.Key,
                                             Value = g.Count(),
                                             Type = Constant.UAUC.DashboardBoxType.Department
                                         };
            var highestDepartments = highestDepartmentQuery.Take(10).ToList();
            if (highestDepartments.Any())
            {
                result.Items = highestDepartments;
                result.MaxValue = highestDepartments.Max(x => x.Value);
            }

            return result;
        }
    }
}
