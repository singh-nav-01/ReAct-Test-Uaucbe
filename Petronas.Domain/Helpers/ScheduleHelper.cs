using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public static class ScheduleHelper
    {
        public static async Task<bool> InitNewSchedule(IPetronasUnitOfWork unitOfWork, string url, DateTime runningTime, string type = Constant.SchedulerType.OneTime)
        {
            var scheduler = new Schedule
            {
                Status = Constant.SchedulerStatus.Init,
                Url = url,
                RunningTime = runningTime,
                Type = type
            };

            unitOfWork.ScheduleRepository.Add(scheduler);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        public static void ChangeStatus(IPetronasUnitOfWork unitOfWork, Guid id, bool isSuccess, string errorMsg = null)
        {
            var scheduler = unitOfWork.SchedulerJobRepository.GetById(id);
            if (scheduler != null)
            {
                var status = Constant.SchedulerStatus.Completed;
                if (!isSuccess && (!scheduler.RetryCount.HasValue || scheduler.RetryCount < 3))
                {
                    status = Constant.SchedulerStatus.Retry;
                    scheduler.RetryCount = scheduler.RetryCount.HasValue ? scheduler.RetryCount + 1 : 1;
                    scheduler.RetryTime = GetRetryTime(scheduler.RetryCount.Value);
                }
                else if (!isSuccess)
                {
                    status = Constant.SchedulerStatus.Failed;
                }
                scheduler.Status = status;
                scheduler.UpdatedAt = DateTime.Now;
                scheduler.Log = errorMsg;
                unitOfWork.SaveChanges();
            }
        }


        private static DateTime GetRetryTime(int retryCount)
        {
            switch (retryCount)
            {
                case 1: return DateTime.Now;
                case 2: return DateTime.Now.AddMinutes(10);
                case 3: return DateTime.Now.AddHours(1);
                default: return DateTime.Now;
            }
        }
    }
}