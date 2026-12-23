using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataFromHseHandler : BaseHandler,
        ICommandHandler<UAUCIntegrationModel, List<IntegrationResponseModel>>
    {
        public async Task MergeDataUauc(UAUCIntegrationModel request, List<IntegrationResponseModel> lstResponseStatus
            )
        {
            try
            {
                foreach (var uaucReportItem in request.ListUAUCReportIntegration)
                {
                    try
                    {
                        var existUaucReportItem = await unitOfWork.UAUCReportRepository.GetQuery()
                            .AnyAsync(a => a.Id == uaucReportItem.Id);
                        if (!existUaucReportItem)
                        {
                            var resultReport = await CreateUaucReport(uaucReportItem, true);
                            if (resultReport.Id != Guid.Empty)
                            {
                                lstResponseStatus.Add(new IntegrationResponseModel(uaucReportItem.Id,
                                    Constant.UAUCSchedulerJobStatus.Completed));
                            }
                            else
                            {
                                lstResponseStatus.Add(new IntegrationResponseModel(uaucReportItem.Id,
                                    Constant.UAUCSchedulerJobStatus.Failed));
                            }

                            var workflowInstance = await unitOfWork.WorkflowInstanceRepository
                                .GetQuery(x => x.RecordId == resultReport.Id).FirstOrDefaultAsync();
                            resultReport.WorkflowInstanceId = workflowInstance?.Id;
                            await unitOfWork.SaveChangesAsync();

                        }
                        else
                        {
                            await UpdateUaucReport(uaucReportItem);
                            lstResponseStatus.Add(new IntegrationResponseModel(uaucReportItem.Id,
                                Constant.UAUCSchedulerJobStatus.Completed));
                        }
                    }
                    catch (Exception ex)
                    {
                        lstResponseStatus.Add(new IntegrationResponseModel(uaucReportItem.Id,
                            Constant.UAUCSchedulerJobStatus.Failed,
                            ex.InnerException != null ? ex.InnerException.Message : ex.Message));
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

    }

}
