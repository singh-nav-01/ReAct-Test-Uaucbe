using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class GetHighestReporterRemoteWorkHandler : BaseStatisticDashboardHandler, ICommandHandler<GetHighestReporterRemoteWorkCommand, List<HighestReporterRemoteWorkViewModel>>
    {
        public GetHighestReporterRemoteWorkHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<HighestReporterRemoteWorkViewModel>> ExecuteAsync(GetHighestReporterRemoteWorkCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var result = new List<HighestReporterRemoteWorkViewModel>();

            var userQuery = unitOfWork.UserRepository.GetQuery(true);
            var query = unitOfWork.UAUCReportRepository.GetQuery(u => u.IsWFH);
            query = this.ApplyFilter(query, request);

            var tempQuery = from r in query
                            select new
                            {
                                Name = r.ReporterId != null
                                        ? userQuery.Where(c => c.Id == r.ReporterId).Select(x => x.DisplayName).FirstOrDefault()
                                        : r.Reporter,
                                Type = r.IsStaff ? Constant.UAUC.DashboardBoxType.Reporter : Constant.UAUC.DashboardBoxType.Contractor,
                                ReporterId = r.ReporterId != null ? r.ReporterId : null
                            };

            var highestReporterQuery = tempQuery.GroupBy(x => new { x.Name, x.Type, x.ReporterId })
                .OrderByDescending(x => x.Count())
                .Select(c => new HighestReporterRemoteWorkModel()
                {
                    Id = Guid.NewGuid(),
                    Name = c.Key.Name,
                    Type = c.Key.Type,
                    ReporterId = c.Key.ReporterId,
                    Value = c.Count()
                });

            // Reporter
            var lstHighestReporter = highestReporterQuery.Where(c => c.Type == Constant.UAUC.DashboardBoxType.Reporter).Take(10).ToList();
            if (lstHighestReporter.Any())
            {
                var highestReporters = new HighestReporterRemoteWorkViewModel();
                highestReporters.ReporterType = "Staff";
                highestReporters.Items = lstHighestReporter;
                highestReporters.MaxValue = lstHighestReporter.Max(x => x.Value);
                result.Add(highestReporters);
            }

            // Contractor
            var lstHighestContractor = highestReporterQuery.Where(c => c.Type == Constant.UAUC.DashboardBoxType.Contractor).Take(10).ToList();
            if (lstHighestContractor.Any())
            {
                var highestContractors = new HighestReporterRemoteWorkViewModel();
                highestContractors.ReporterType = "Contractor";
                highestContractors.Items = lstHighestContractor;
                highestContractors.MaxValue = lstHighestContractor.Max(x => x.Value);
                result.Add(highestContractors);
            }

            return result;
        }
    }
}
