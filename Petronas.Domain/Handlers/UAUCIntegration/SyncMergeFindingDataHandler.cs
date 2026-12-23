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
        public async Task MergeDataFinding(UAUCIntegrationModel request,
            List<IntegrationResponseModel> lstResponseStatus)
        {
            foreach (var findingItem in request.ListFindingIntegration)
            {
                try
                {
                    var existFindingItem = await unitOfWork.FindingRepository.GetQuery()
                        .AnyAsync(a => a.Id == findingItem.Id);
                    if (!existFindingItem)
                    {
                        var resultFinding = await CreateFinding(findingItem);
                        if (resultFinding.Id != Guid.Empty)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(findingItem.Id,
                                Constant.UAUCSchedulerJobStatus.Completed));
                        }
                        else
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(findingItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                        var workflowInstance = await unitOfWork.WorkflowInstanceRepository
                            .GetQuery(x => x.RecordId == resultFinding.Id).FirstOrDefaultAsync();
                        resultFinding.WorkflowInstanceId = workflowInstance?.Id ?? Guid.Empty;
                        await unitOfWork.SaveChangesAsync();

                    }
                    else
                    {
                        await UpdateFinding(findingItem);
                        lstResponseStatus.Add(new IntegrationResponseModel(findingItem.Id,
                            Constant.UAUCSchedulerJobStatus.Completed));
                    }
                }
                catch (Exception ex)
                {
                    lstResponseStatus.Add(new IntegrationResponseModel(findingItem.Id,
                        Constant.UAUCSchedulerJobStatus.Failed,
                        ex.InnerException != null ? ex.InnerException.Message : ex.Message));
                }
            }


        }
    }
}
