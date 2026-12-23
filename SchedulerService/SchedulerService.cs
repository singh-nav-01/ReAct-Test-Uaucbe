using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Configuration;
using System.ServiceProcess;
using System.Timers;

namespace SchedulerService
{
    partial class SchedulerService : ServiceBase
    {
        private readonly Timer _timer = new Timer();

        public SchedulerService()
        {
            try
            {
                LoggerHelper.WriteLog("Initialize Scheduler Service...");

                ServiceName = ConfigurationManager.AppSettings.Get(Constant.SchedulerConfiguration.ServiceName);
                EventLog.Log = ConfigurationManager.AppSettings.Get(Constant.SchedulerConfiguration.EventLog);

                // These Flags set whether or not to handle that specific
                //  type of event. Set to true if you need it, false otherwise.
                CanHandlePowerEvent = true;
                CanHandleSessionChangeEvent = true;
                CanPauseAndContinue = false;
                CanShutdown = true;
                CanStop = true;

                InitializeComponent();
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("Failed to initialize the service. Error: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                LoggerHelper.WriteLog("Scheduler Service is started..." + DateTime.Now);

                //Handle Elapsed event 
                _timer.Elapsed += new ElapsedEventHandler(Timer_Elapsed);

                //Set interval to 1 minute (= 60,000 milliseconds)
                _timer.Interval = int.Parse(ConfigurationManager.AppSettings[Constant.SchedulerServiceConstant.oneMinute]);

                //Enabling the timer
                _timer.Enabled = true;

                LoggerHelper.WriteLog("Timer is ready...");

                base.OnStart(args);
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("Failed to process the schedule task.", ex);

                //Stop the service. 
                Stop();
            }
        }

        public void RunAsConsole(string[] args)
        {
            OnStart(args);
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
            OnStop();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                LoggerHelper.WriteLog("Start Event: " + DateTime.Now);
                //Stop the timer to prevent trigger double instances.
                _timer.Stop();

                LoggerHelper.WriteLog("Retrieve schedule task from database.");

                new SchedulerHelper().FindAndRunTasks();

                LoggerHelper.WriteLog("Run schedule tasks completed.");

                //Restart the timer.
                _timer.Start();
            }
            catch (Exception ex)
            {
                //Restart the timer.
                _timer.Start();

                LoggerHelper.WriteLog("Failed to process the schedule task.", ex);
            }
        }

        protected override void OnStop()
        {
            _timer.Enabled = false;

            LoggerHelper.WriteLog("Scheduler Service is stop...");

            base.OnStop();
        }
    }
}
