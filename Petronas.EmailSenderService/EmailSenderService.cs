using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.ServiceProcess;
using System.Timers;

namespace Petronas.EmailSenderService
{
    partial class EmailSenderService : ServiceBase
    {
        private readonly Timer _timer = new Timer();

        public EmailSenderService()
        {
            try
            {
                LoggerHelper.WriteLog("Initialize Email Sender Service...");
                EventLog.Log = CommonHelper.GetAppSetting(Constant.EmailConfiguration.EventLog);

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

        public void RunAsConsole(string[] args)
        {
            OnStart(args);
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
            OnStop();
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                LoggerHelper.WriteLog("Email Sender Service is started..." + DateTime.Now);

                //Handle Elapsed event 
                _timer.Elapsed += new ElapsedEventHandler(Timer_Elapsed);

                //Set interval to 1 minute (= 60,000 milliseconds)
                _timer.Interval = CommonHelper.GetAppSettingIntValue(Constant.EmailConfiguration.ServiceInterval);

                //Enabling the timer
                _timer.Enabled = true;

                LoggerHelper.WriteLog("Timer is ready...");

                base.OnStart(args);
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("Failed to process the email queue.", ex);

                //Stop the service.
                Stop();
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                //Stop the timer to prevent trigger double instances.
                _timer.Stop();

                LoggerHelper.WriteLog("Start Event: " + DateTime.Now);

                using (var emailHelper = new EmailHelper())
                {
                    try
                    {
                        emailHelper.SendEmails();
                    }
                    catch (Exception ex)
                    {
                        LoggerHelper.WriteLog("Failed to process the email queue.", ex);
                    }
                }

                LoggerHelper.WriteLog("Send emails completed.");

                //Restart the timer.
                _timer.Start();
            }
            catch (Exception ex)
            {
                //Restart the timer.
                _timer.Start();

                LoggerHelper.WriteLog("Failed to process the email queue.", ex);
            }
        }

        protected override void OnStop()
        {
            _timer.Enabled = false;

            LoggerHelper.WriteLog("Email Sender Service is stop...");

            base.OnStop();
        }


    }
}
