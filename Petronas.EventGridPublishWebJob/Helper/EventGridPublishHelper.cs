using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.EventGridPublishWebJob.Helper
{
    public class EventGridPublishHelper
    {
        private IPetronasUnitOfWork _unitOfWork;
        public IPetronasUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null)
                {
                    _unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), new UserIdentityForBackgroundJob());
                }
                return _unitOfWork;
            }
        }

        public async Task SendWorkflowTask()
        {
            try
            {
                LoggerHelper.WriteLog("Workflow Task Sender Starting...!");

                //get AppSetting value
                var noOfTaskText = CommonHelper.GetAppSetting(Constant.EventGridPublishWebJobConstant.NoOfTask);
                var noOfTask = !string.IsNullOrEmpty(noOfTaskText)
                    ? int.Parse(noOfTaskText)
                    : 1;

                //order by time
                var listEventGridLogItem = await UnitOfWork.EventGridLogRepository.GetQuery()
                    .OrderBy(m => m.UpdatedAt)
                    .Take(noOfTask)
                    .ToListAsync();

                if (listEventGridLogItem.Any())
                {
                    await UnitOfWork.EventGridLogRepository.SendToAzureEventGrid(listEventGridLogItem);
                    await UnitOfWork.SaveChangesAsync();
                }

                LoggerHelper.WriteLog("Published events to Event Grid.");

                LoggerHelper.WriteLog("Workflow Task Sender Stopped!");
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog(ex.Message, ex);
            }
        }
    }
}
