using Petronas.Core.Common;
using System.ComponentModel;
using System.Configuration;
using System.Configuration.Install;
using System.Reflection;

namespace Petronas.EmailSenderService
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : Installer
    {
        public ProjectInstaller()
        {
            InitializeComponent();
            serviceInstaller.Description = GetConfigValue(Constant.EmailConfiguration.ServiceDescription);
            serviceInstaller.DisplayName = GetConfigValue(Constant.EmailConfiguration.ServiceDisplayName);
            serviceInstaller.ServiceName = GetConfigValue(Constant.EmailConfiguration.ServiceName);
        }

        public string GetConfigValue(string key)
        {
            var config = ConfigurationManager.OpenExeConfiguration(Assembly.GetAssembly(typeof(ProjectInstaller)).Location);
            return config.AppSettings.Settings[key].Value;
        }

        private void serviceInstaller_AfterInstall(object sender, InstallEventArgs e)
        {

        }
    }
}
