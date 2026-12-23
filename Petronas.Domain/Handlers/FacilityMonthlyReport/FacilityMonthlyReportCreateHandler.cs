using System;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FacilityMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.FacilityMonthlyReport;

namespace Petronas.Domain.Handlers.FacilityMonthlyReport
{
    public class FacilityMonthlyReportCreateHandler : BaseHandler, ICommandHandler<FacilityMonthlyReportCreateCommand, FacilityMonthlyReportViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public FacilityMonthlyReportCreateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public FacilityMonthlyReportViewModel Execute(FacilityMonthlyReportCreateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<FacilityMonthlyReportViewModel> ExecuteAsync(FacilityMonthlyReportCreateCommand request)
        {
            Guid currentEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            bool result = await GeneratePerfomanceReportHelper.CreateFacilityReport(unitOfWork, _componentContext, request, currentEnterpriseId);

            return request.Data;
        }
    }
}
