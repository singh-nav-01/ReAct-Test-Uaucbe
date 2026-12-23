using Hangfire;
using Hangfire.Dashboard;
using Hangfire.Logging;
using Hangfire.SqlServer;
using Microsoft.Owin;
using Owin;
using Petronas.Core.Common;
using Petronas.Domain.Handlers;
using Petronas.Domain.Handlers.Services;
using Petronas.WebApi.TimerJob;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;

namespace Petronas.WebApi
{
    /// <summary>
    /// Config hang-fire.
    /// </summary>
    public class HangFireConfig
    {
        /// <summary>
        /// Register hang-fire configurations.
        /// </summary>
        public static void Register(IAppBuilder app)
        {
            app.UseHangfireAspNet(GetHangfireServers);
            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] { new HangFireAuthorizationFilter() }
            });

            RecurringJob.AddOrUpdate(nameof(ICleanSyncJob), (ICleanSyncJob job) => job.RunAsync(), Cron.Weekly(DayOfWeek.Saturday, 23, 00), TimeZoneInfo.Local);
            RecurringJob.AddOrUpdate(nameof(IOracleSyncJob), (IOracleSyncJob job) => job.ExecuteAsync(), Cron.Daily(1, 30), TimeZoneInfo.Local); // ToDo: Change time

            #region UAUC Insight
            // Sync Incident for Dashboard
            RecurringJob.AddOrUpdate(nameof(IIncidentSyncJob), (IIncidentSyncJob job) => job.RunAsync(), Cron.Daily(1, 0), TimeZoneInfo.Local);
            RecurringJob.AddOrUpdate(nameof(IEmailToEndorserJob), (IEmailToEndorserJob job) => job.RunAsync(), Cron.Hourly, TimeZoneInfo.Local);

            // Sync Hazard for Dashboard: Run on 0AM 6AM 12PM 18PM daily - 3 exec storeprocedure: 9 mins
            RecurringJob.AddOrUpdate(nameof(IHazardSyncJob), (IHazardSyncJob job) => job.RunAsync(), "0 30 */6 ? * *", TimeZoneInfo.Local);

            // Sync NearRepeat for Dashboard: Run on 0AM 6AM 12PM 18PM daily - 3 exec storeprocedure: 9 mins
            RecurringJob.AddOrUpdate(nameof(INearRepeatSyncJob), (INearRepeatSyncJob job) => job.RunAsync(), "0 39 */6 ? * *", TimeZoneInfo.Local);

            // Sync Zeto for Dashboard: Run on 0AM 6AM 12PM 18PM daily - 2 exec storeprocedure: 6 mins
            RecurringJob.AddOrUpdate(nameof(IZetoSyncJob), (IZetoSyncJob job) => job.RunAsync(), "0 48 */6 ? * *", TimeZoneInfo.Local);

            // Sync Preprocessing for Dashboard: Run on 0AM 6AM 12PM 18PM daily - 3 exec storeprocedure: 15 mins - Longest
            RecurringJob.AddOrUpdate(nameof(IPreprocessingCategorySyncJob), (IPreprocessingCategorySyncJob job) => job.RunAsync(), "0 54 */6 ? * *", TimeZoneInfo.Local);

            // Update Caculate UAUCReport: Daily - 3 exec storeprocedure: 9 mins
            RecurringJob.RemoveIfExists(nameof(IReportUpdateJob));
            //RecurringJob.AddOrUpdate(nameof(IReportUpdateJob), (IReportUpdateJob job) => job.RunAsync(), Cron.Daily(0, 20), TimeZoneInfo.Local);

            // Incremental for Dashboard: run each 1hour on workingtime daily
            RecurringJob.AddOrUpdate(nameof(ICrementialSyncJob), (ICrementialSyncJob job) => job.RunAsync(), "0 0 8-18 ? * * ", TimeZoneInfo.Local);

            // Manhour for Dashboard: daily
            RecurringJob.AddOrUpdate(nameof(IManHourSyncJob), (IManHourSyncJob job) => job.RunAsync(), Cron.Daily(0, 25), TimeZoneInfo.Local);

            // Feed ManHour from UHSE Online _ HSSE MARS: daily
            //RecurringJob.AddOrUpdate(nameof(IFeedManhourJob), (IFeedManhourJob job) => job.RunAsync(), Cron.Daily(0, 25), TimeZoneInfo.Local);

            // Feed Incident from HSSE IM: daily
            //RecurringJob.AddOrUpdate(nameof(IFeedIncidentJob), (IFeedIncidentJob job) => job.RunAsync(), Cron.Daily(0, 25), TimeZoneInfo.Local); 
            #endregion


            // Location Job
            RecurringJob.AddOrUpdate(nameof(ILocationDateTimeJob), (ILocationDateTimeJob job) => job.RunAsync(), Cron.Hourly, TimeZoneInfo.Local);

            // NearRepeat And Duplicate Send Email
            RecurringJob.AddOrUpdate(nameof(IEmailNearRepeatAndDuplicateJob), (IEmailNearRepeatAndDuplicateJob job) => job.RunAsync(), Cron.Weekly(DayOfWeek.Monday, 8, 0), TimeZoneInfo.Local);

            // Potential Zeto Send Email Notification
            RecurringJob.AddOrUpdate(nameof(IEmailNotificationForPotentialZetoJob), (IEmailNotificationForPotentialZetoJob job) => job.RunAsync(), Cron.Weekly(DayOfWeek.Monday, 0, 0), TimeZoneInfo.Local);
        }

        protected static IEnumerable<IDisposable> GetHangfireServers()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["backgroundJobDbContext"].ConnectionString;

            GlobalConfiguration.Configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    UsePageLocksOnDequeue = true,
                    DisableGlobalLocks = true
                }).UseLogProvider(new NoLoggingProvider());

            yield return new BackgroundJobServer();
        }

        public class NoLoggingProvider : ILogProvider
        {
            public ILog GetLogger(string name)
            {
                return new NoLoggingLogger();
            }
        }

        public class NoLoggingLogger : ILog
        {
            public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null)
            {
                return false;
            }
        }
    }

    public class HangFireAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            var owinContext = new OwinContext(context.GetOwinEnvironment());
            var request = owinContext.Request;

            var showHangfire = request.Cookies[Constant.Configuration.ShowHangfire];
            bool isShowDashboard;
            bool.TryParse(showHangfire, out isShowDashboard);

            return HttpContext.Current.Request.IsLocal || isShowDashboard;
        }
    }
}