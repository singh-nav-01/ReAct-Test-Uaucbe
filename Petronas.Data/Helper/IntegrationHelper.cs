using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using System;

namespace Petronas.Data.Helper
{
    public static class IntegrationHelper
    {
        public static void InsertIntegrationJob(PetronasDbContext dbContext, IUserIdentity context, string recordType,
            Guid recordId, bool isAdd = true)
        {
            if (recordId != Guid.Empty)
            {
                var schedulerJob = new SchedulerJob
                {
                    Id = Guid.NewGuid(),
                    Status = Constant.SchedulerStatus.Init,
                    RunningTime = DateTime.Now,
                    RecordId = recordId,
                    RecordType = recordType,
                    RecordAction = isAdd
                        ? Constant.IntegrationRecordAction.Create
                        : Constant.IntegrationRecordAction.Update,
                    InsertedAt = DateTime.Now,
                    InsertedById = context?.UserId ?? Guid.Empty,
                    IsDeleted = false,
                    UpdatedAt = DateTime.Now,
                    UpdatedById = context?.UserId ?? Guid.Empty
                };


                dbContext.SchedulerJobs.Add(schedulerJob);
            }
        }

        public static void InsertIntegrationJob(IPetronasUnitOfWork unitOfWork, Guid currentUserId, string recordType,
            Guid recordId, bool isAdd = true)
        {
            if (recordId != Guid.Empty)
            {
                var schedulerJob = new SchedulerJob
                {
                    Id = Guid.NewGuid(),
                    Status = Constant.SchedulerStatus.Init,
                    RunningTime = DateTime.Now,
                    RecordId = recordId,
                    RecordType = recordType,
                    RecordAction = isAdd
                        ? Constant.IntegrationRecordAction.Create
                        : Constant.IntegrationRecordAction.Update,
                    InsertedAt = DateTime.Now,
                    InsertedById = currentUserId,
                    IsDeleted = false,
                    UpdatedAt = DateTime.Now,
                    UpdatedById = currentUserId
                };


                unitOfWork.SchedulerJobRepository.Add(schedulerJob);
                unitOfWork.SaveChanges();
            }
        }
    }
}
