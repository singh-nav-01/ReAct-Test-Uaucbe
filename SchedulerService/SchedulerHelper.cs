using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SchedulerService
{
    public class SchedulerHelper
    {
        #region Declarations

        private readonly int _maxThread;
        private readonly string _rootUrl;
        private readonly string _key;

        #endregion

        #region Constructors

        public SchedulerHelper()
        {
            _rootUrl = ConfigurationManager.AppSettings[Constant.SchedulerConfiguration.WebApiRootUrl];
            _key = ConfigurationManager.AppSettings[Constant.SchedulerConfiguration.SchedulerKey];
            int.TryParse(ConfigurationManager.AppSettings[Constant.SchedulerConfiguration.MaxThreads],
                out _maxThread);
        }

        #endregion

        #region Properties


        public IPetronasUnitOfWork GetUnitOfWork()
        {
            var userIdentity = new UserIdentityForBackgroundJob();
            return new PetronasUnitOfWork(null, new PetronasDbContext(), userIdentity);
        }

        #endregion

        #region Methods

        public void FindAndRunTasks()
        {
            try
            {
                LoggerHelper.WriteLog("Get all tasks in database...");
                LoggerHelper.WriteLog("Thread count: " + Process.GetCurrentProcess().Threads.Count);

                var schedulers = GetPendingSchedules();

                Parallel.ForEach(schedulers, new ParallelOptions { MaxDegreeOfParallelism = _maxThread }, scheduler =>
                {
                    try
                    {
                        ChangeStatus(scheduler.Id, Constant.SchedulerStatus.InProgress);
                        LoggerHelper.WriteLog("The task (" + scheduler.Url + ") is scheduled to run on " +
                                 scheduler.RunningTime);
                        StartNewScheduleTask(scheduler);
                        LoggerHelper.WriteLog("Thread count: " + Process.GetCurrentProcess().Threads.Count);
                    }
                    catch (Exception ex)
                    {
                        LoggerHelper.WriteLog("Failed to process the schedule task. Scheduler Id: " + scheduler.Id +
                                 " Error Message: " + ex.Message + " Error Stack: " + ex.StackTrace);
                        ChangeStatus(scheduler.Id, Constant.SchedulerStatus.Failed);
                    }

                });
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("Failed to get all tasks in database. Error Message: " + ex.Message + "\r\n" + ex.StackTrace);
            }

        }

        private void StartNewScheduleTask(Schedule schedule)
        {
            try
            {
                //calculate waiting time
                TimeSpan waitingTime = schedule.RunningTime.Subtract(DateTime.Now);
                if (waitingTime > TimeSpan.Zero)
                {
                    LoggerHelper.WriteLog("Sleep for " + waitingTime.TotalSeconds + " second(s)");
                    Thread.Sleep(waitingTime);
                }

                //call web api
                var isValidScheduler = IsValidSchedule(schedule.Id);
                if (isValidScheduler)
                {
                    var url = schedule.Url;
                    if (!url.StartsWith("http"))
                    {
                        url = _rootUrl + schedule.Url;
                    }
                    var response = ApiHelper.Get(url);

                    //display message and change status
                    string message;
                    using (HttpContent content = response.Content)
                    {
                        message = content.ReadAsStringAsync().Result;
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        LoggerHelper.WriteLog("The task (" + schedule.Url + ") is successfully executed. Message: " + message);
                        ChangeStatus(schedule.Id, Constant.SchedulerStatus.Completed);
                    }
                    else
                    {
                        LoggerHelper.WriteLog("Failed to execute the task (" + schedule.Url + "). Message: " + message);
                        ChangeStatus(schedule.Id, Constant.SchedulerStatus.Failed);
                    }

                    //Initialize new task
                    CreateNextRecurrenceTask(schedule);
                }
                else
                {
                    LoggerHelper.WriteLog("Ignored to execute the task (" + schedule.Url + ")");
                }
            }
            catch (TaskCanceledException ex)
            {
                LoggerHelper.WriteLog("Failed to execute the task (" + schedule.Url + "). Error Message: " + "A task was cancelled" + " Error Stack: " + ex.StackTrace);
                ChangeStatus(schedule.Id, Constant.SchedulerStatus.Failed);
                CreateNextRecurrenceTask(schedule);
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("Failed to execute the task (" + schedule.Url + "). Error Message: " + (ex.InnerException != null ? ex.InnerException.Message : ex.Message) + " Error Stack: " + ex.StackTrace);
                ChangeStatus(schedule.Id, Constant.SchedulerStatus.Failed);
                CreateNextRecurrenceTask(schedule);
            }

        }

        private void CreateNextRecurrenceTask(Schedule schedule)
        {
            if (schedule.Type == Constant.SchedulerType.OneTime)
            {
                return;
            }

            var runningTime = schedule.RunningTime;
            switch (schedule.Type)
            {
                case Constant.SchedulerType.Daily:
                    runningTime = runningTime.AddDays(1);
                    break;
                case Constant.SchedulerType.Weekly:
                    runningTime = runningTime.AddDays(7);
                    break;
                case Constant.SchedulerType.Monthly:
                    runningTime = runningTime.AddMonths(1);
                    break;
                case Constant.SchedulerType.Hourly:
                    runningTime = runningTime.AddHours(1);
                    break;
            }

            // Init new task
            Init(schedule.Url, runningTime, schedule.Type);
        }

        public List<Schedule> GetPendingSchedules()
        {
            var checkingTime = DateTime.Now.AddMinutes(5);

            var result = GetUnitOfWork().ScheduleRepository.GetQuery()
                .Where(s => s.Status.Equals(Constant.SchedulerStatus.Init)
                            && s.RunningTime.CompareTo(checkingTime) <= 0)
                .ToList();

            return result;
        }

        public bool Init(string url, DateTime runningTime, string type = Constant.SchedulerType.OneTime)
        {
            var scheduler = new Schedule
            {
                Status = Constant.SchedulerStatus.Init,
                Url = url,
                RunningTime = runningTime,
                Type = type
            };

            var uow = GetUnitOfWork();
            uow.ScheduleRepository.Add(scheduler);
            uow.SaveChangesAsync();

            return true;
        }

        public void DeleteSchedules(Expression<Func<Schedule, bool>> where)
        {
            var uow = GetUnitOfWork();
            uow.ScheduleRepository.Delete(where);
            uow.SaveChangesAsync();
        }

        public bool IsValidSchedule(Guid scheduleId)
        {
            return GetUnitOfWork().ScheduleRepository.GetQuery().Any(t => !t.IsDeleted && t.Id == scheduleId);
        }

        public bool ChangeStatus(Guid id, string status)
        {
            var uow = GetUnitOfWork();
            var item = uow.ScheduleRepository.GetById(id);
            if (item == null) return false;

            item.Status = status;
            uow.ScheduleRepository.Update(item);
            uow.SaveChangesAsync();

            return true;
        }
        #endregion
    }
}
