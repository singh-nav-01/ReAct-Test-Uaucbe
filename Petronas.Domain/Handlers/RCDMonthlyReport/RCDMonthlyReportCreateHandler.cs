using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RCDMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;
using Petronas.Domain.ViewModel.RCDMonthlyReport;

namespace Petronas.Domain.Handlers.RCDMonthlyReport
{
    public class RCDMonthlyReportCreateHandler : BaseHandler, ICommandHandler<RCDMonthlyReportCreateCommand, RCDMonthlyReportViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public RCDMonthlyReportCreateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public RCDMonthlyReportViewModel Execute(RCDMonthlyReportCreateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<RCDMonthlyReportViewModel> ExecuteAsync(RCDMonthlyReportCreateCommand request)
        {
            Guid currentEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var result = await GeneratePerfomanceReportHelper.CreateRcdMonthlyReport(unitOfWork, _componentContext, request, currentEnterpriseId);
            return result;
        }
    }
}
