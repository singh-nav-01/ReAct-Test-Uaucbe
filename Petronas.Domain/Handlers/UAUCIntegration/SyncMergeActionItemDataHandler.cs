using AutoMapper;
using IP.Products.Model.UAUCIntegration;
using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataFromHseHandler : BaseHandler,
        ICommandHandler<UAUCIntegrationModel, List<IntegrationResponseModel>>
    {
        public async Task MergeDataActionItem(UAUCIntegrationModel request, List<IntegrationResponseModel> lstResponseStatus)
        {
            try
            {
                foreach (var actionItem in request.ListActionItemIntegration)
                {
                    try
                    {
                        var existActionItem = await unitOfWork.ActionItemRepository.GetQuery()
                            .AnyAsync(a => a.Id == actionItem.Id);
                        if (!existActionItem)
                        {
                            var resultActionItem = await CreateActionItem(actionItem);
                            if (resultActionItem.Id != Guid.Empty)
                            {
                                lstResponseStatus.Add(new IntegrationResponseModel(actionItem.Id,
                                    Constant.UAUCSchedulerJobStatus.Completed));
                            }
                            else
                            {
                                lstResponseStatus.Add(new IntegrationResponseModel(actionItem.Id,
                                    Constant.UAUCSchedulerJobStatus.Failed));
                            }

                            var workflowInstance = await unitOfWork.WorkflowInstanceRepository
                                .GetQuery(x => x.RecordId == resultActionItem.Id).FirstOrDefaultAsync();
                            resultActionItem.WorkflowInstanceId = workflowInstance?.Id ?? Guid.Empty;
                            await unitOfWork.SaveChangesAsync();

                        }
                        else
                        {
                            await UpdateActionItem(actionItem);
                                lstResponseStatus.Add(new IntegrationResponseModel(actionItem.Id,
                                    Constant.UAUCSchedulerJobStatus.Completed));
                        }
                    }
                    catch (Exception ex)
                    {
                        lstResponseStatus.Add(new IntegrationResponseModel(actionItem.Id,
                            Constant.UAUCSchedulerJobStatus.Failed,
                            StringFormatHelper.GetErrorMessage(ex)));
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
