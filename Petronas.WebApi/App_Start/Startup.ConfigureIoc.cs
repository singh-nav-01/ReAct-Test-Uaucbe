using Autofac;
using Autofac.Integration.WebApi;
using Hangfire;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Owin;
using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Infrastructure.DapperRepo;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.AccessRight;
using Petronas.Domain.Commands.RoleGroupProperty;
using Petronas.Domain.Commands.RoleGroupPropertyUserMapping;
using Petronas.Domain.Handlers;
using Petronas.Domain.Handlers.ImportTemplates;
using Petronas.Domain.Handlers.Role;
using Petronas.Domain.Handlers.Services;
using Petronas.Domain.Jobs;
using Petronas.Domain.Jobs.Implementations;
using Petronas.Domain.Services;
using Petronas.Domain.Services.Impl;
using Petronas.Domain.Services.Impl.MasterData;
using Petronas.Domain.Services.Impl.Services;
using Petronas.Domain.Services.Impl.Workflow;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.NotMapping.HistoryTracking;
using Petronas.WebApi.Filters;
using Petronas.WebApi.TimerJob;
using Petronas.Workflow.Base;
using System;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Http;
using GlobalConfiguration = Hangfire.GlobalConfiguration;

namespace Petronas.WebApi
{
    ///<Summary>
    /// 
    ///</Summary>
    public partial class Startup
    {
        private static IContainer _container;

        private static IContainer GetContainer(HttpConfiguration config, IAppBuilder app)
        {
            if (_container != null) return _container;

            var builder = new ContainerBuilder();
            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());  //Register your Web API controllers.

            builder.RegisterType<ApiCommandProcessor>().As<ICommandProcessor>().InstancePerRequest();
            builder.RegisterType<AttachmentService>().As<IAttachmentService>().InstancePerLifetimeScope();

            builder.RegisterType<SampleCrudService>().As<ISampleCrudService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowConfigurationService>().As<IWorkflowConfigurationService>().InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Workflow.UAUC")).As(typeof(WorkflowActorBase))
                .Keyed(k => k.FullName, typeof(WorkflowActorBase))
                .InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Workflow.UAUC")).As(typeof(WorkflowStateBase))
                .Keyed(k => k.FullName, typeof(WorkflowStateBase))
                .InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Workflow.UAUC")).As(typeof(WorkflowTaskBase))
                .Keyed(k => k.FullName, typeof(WorkflowTaskBase))
                .InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Workflow.UAUC")).As(typeof(WorkflowEmailBase))
                .Keyed(k => k.FullName, typeof(WorkflowEmailBase))
                .InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Workflow.UAUC")).As(typeof(WorkflowControlBase))
                .Keyed(k => k.FullName, typeof(WorkflowControlBase))
                .InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Workflow.UAUC")).As(typeof(WorkflowStateCommandBase))
                .Keyed(k => k.FullName, typeof(WorkflowStateCommandBase))
                .InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Workflow.UAUC")).As(typeof(WorkflowParamBase))
                .Keyed(k => k.FullName, typeof(WorkflowParamBase))
                .InstancePerLifetimeScope();

            builder.RegisterType<CommonDataService>().As<ICommonDataService>().InstancePerLifetimeScope();

            builder.RegisterType<WorkflowControlService>().As<IWorkflowControlService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowStateService>().As<IWorkflowStateService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowStateControlService>().As<IWorkflowStateControlService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowStateTaskService>().As<IWorkflowStateTaskService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowStateEmailService>().As<IWorkflowStateEmailService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowStateCommandService>().As<IWorkflowStateCommandService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowTrackingService>().As<IWorkflowTrackingService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowActorService>().As<IWorkflowActorService>().InstancePerLifetimeScope();
            builder.RegisterType<WorkflowParameterService>().As<IWorkflowParameterService>().InstancePerLifetimeScope();

            builder.RegisterType<MDEnterpriseService>().As<IMDEnterpriseService>().InstancePerLifetimeScope();
            builder.RegisterType<MDLocationService>().As<IMDLocationService>().InstancePerLifetimeScope();
            builder.RegisterType<ManageColorService>().As<IManageColorService>().InstancePerLifetimeScope();
            builder.RegisterType<EnumerationService>().As<IEnumerationService>().InstancePerLifetimeScope();
            builder.RegisterType<MDLocationTypeService>().As<IMDLocationTypeService>().InstancePerLifetimeScope();
            builder.RegisterType<AnalyticTooltipService>().As<IAnalyticTooltipService>().InstancePerLifetimeScope();
            builder.RegisterType<MDZetoAnalyticService>().As<IMDZetoAnalyticService>().InstancePerLifetimeScope();

            builder.RegisterType<UserRoleService>().As<IUserRoleService>().InstancePerLifetimeScope();
            builder.RegisterType<UserService>().As<IUserService>().InstancePerLifetimeScope();
            builder.RegisterType<ImportTemplateService>().As<IImportTemplateService>().InstancePerLifetimeScope();

            builder.RegisterType<RoleService>().As<IRoleService>().InstancePerLifetimeScope();
            builder.RegisterType<AccountService>().As<IAccountService>().InstancePerLifetimeScope();
            builder.RegisterType<EmailTemplateService>().As<IEmailTemplateService>().InstancePerLifetimeScope();
            builder.RegisterType<FeedbackService>().As<IFeedbackService>().InstancePerLifetimeScope();
            builder.RegisterType<UserSettingService>().As<IUserSettingService>().InstancePerLifetimeScope();
            builder.RegisterType<MDCompulsorySettingService>().As<IMDCompulsorySettingService>().InstancePerLifetimeScope();
            builder.RegisterType<MDKeywordsService>().As<IMDKeywordsService>().InstancePerLifetimeScope();

            builder.RegisterType<PetronasDbContext>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<StorageDbContext>().AsSelf().InstancePerLifetimeScope();

            builder.RegisterType<PetronasUnitOfWork>().As<IPetronasUnitOfWork>().InstancePerLifetimeScope();
            builder.RegisterType<StorageUnitOfWork>().As<IStorageUnitOfWork>().InstancePerLifetimeScope();

            builder.RegisterType<MyTaskService>().As<IMyTaskService>().InstancePerLifetimeScope();
            builder.RegisterType<LogRequestService>().As<ILogRequestService>().InstancePerLifetimeScope();
            builder.RegisterType<UserIdentity>().AsImplementedInterfaces().InstancePerRequest();

            builder.RegisterType<ApplicationSignInManager>().AsImplementedInterfaces().InstancePerRequest();

            builder.RegisterType<PetronasUserManager>().AsSelf().InstancePerRequest();
            builder.RegisterType<PetronasRoleManager>().AsSelf().InstancePerRequest();

            builder.RegisterType<PetronasUserStore>().AsSelf().InstancePerRequest().PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
            builder.RegisterType<PetronasRoleStore>().AsSelf().InstancePerRequest().PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
            builder.RegisterType<IdentityRole>().AsSelf().InstancePerRequest();
            builder.Register(c => HttpContext.Current.GetOwinContext().Authentication).As<IAuthenticationManager>().InstancePerRequest();

            builder.RegisterType<DropDownListService>().As<IDropDownListService>().InstancePerLifetimeScope();
            builder.RegisterType<OrgaSynchronizationService>().As<IOrgaSynchronizationService>().InstancePerLifetimeScope();
            builder.RegisterType<RoleGroupPropertyUserMappingService>().As<ICrudServiceBase<RoleGroupPropertyUserMappingViewModel, CreateRoleGroupPropertyUserMappingCommand, UpdateRoleGroupPropertyUserMappingCommand, SearchRoleGroupPropertyUserMappingCommand>>().InstancePerLifetimeScope();
            builder.RegisterType<RoleGroupPropertyService>().As<ICrudServiceBase<RoleGroupPropertyViewModel, CreateRoleGroupPropertyCommand, UpdateRoleGroupPropertyCommand, SearchRoleGroupPropertyCommand>>().InstancePerLifetimeScope();

            builder.RegisterType<MDAccessRightService>().As<ICrudServiceBase<MDAccessRightViewModel, CreateMDAccessRightCommand, UpdateMDAccessRightCommand, SearchCommand>>().As<IMDAccessRightService>().InstancePerLifetimeScope();

            builder.Register(c => new IdentityFactoryOptions<PetronasUserManager>
            {
                DataProtectionProvider = new Microsoft.Owin.Security.DataProtection.DpapiDataProtectionProvider("PetronasAPI​")
            });
            builder.Register(c => new IdentityFactoryOptions<PetronasRoleManager>
            {
                DataProtectionProvider = new Microsoft.Owin.Security.DataProtection.DpapiDataProtectionProvider("PetronasAPI​")
            });
            builder.RegisterType<DirectoryManager>().AsImplementedInterfaces().InstancePerRequest();

            //History Tracking
            builder.RegisterType<PetronasUnitOfWork>().As<IPetronasUnitOfWork>()
                .OnPreparing(p => p.Parameters = p.Parameters.Concat(new[] { new NamedParameter("container", null) }))
                .InstancePerLifetimeScope();

            builder.RegisterType<PetronasUnitOfWork>().As<IPetronasHistoryTrackingUnitOfWork>()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.GetAssemblies())
                .Where(a =>
                    a.FullName.StartsWith("Petronas.Domain.Handlers") ||
                    a.FullName.StartsWith("Petronas.Workflow.Handlers") ||
                    a.FullName.StartsWith("Petronas.Domain.Services")
                )
                .AsImplementedInterfaces()
                .InstancePerRequest();

            builder.RegisterAssemblyTypes(Assembly.Load("Petronas.Domain"))
                .As(typeof(RepositoryBaseImplementation))
                .Keyed(k => k.FullName, typeof(RepositoryBaseImplementation))
                .InstancePerRequest();
            builder.RegisterType<TaskRepository>().AsSelf().InstancePerRequest();
            builder.RegisterType<DeleteAllRolesByIdHandler>().As<ICommandHandler<DeleteAllRolesByIdCommand, int>>().InstancePerRequest();

            // background job
            builder.RegisterType<BackgroundJobClient>().AsImplementedInterfaces();

            // Background jobs registration.
            builder.RegisterType<ImportUserTemplateJob>().AsImplementedInterfaces();
            builder.RegisterType<ImportChecklistJob>().AsImplementedInterfaces();
            builder.RegisterType<ImportLocationStructureJob>().AsImplementedInterfaces();
            builder.RegisterType<IncidentSyncJob>().AsImplementedInterfaces();
            builder.RegisterType<EmailToEndorserJob>().AsImplementedInterfaces();
            builder.RegisterType<ImportUsersToUpdateDepartmentHandler>();
            builder.RegisterType<HazardSyncJob>().AsImplementedInterfaces();
            builder.RegisterType<NearRepeatSyncJob>().AsImplementedInterfaces();
            builder.RegisterType<ZetoSyncJob>().AsImplementedInterfaces();
            //builder.RegisterType<ReportUpdateJob>().AsImplementedInterfaces();
            builder.RegisterType<PreprocessingCategorySyncJob>().AsImplementedInterfaces();
            builder.RegisterType<CrementialSyncJob>().AsImplementedInterfaces();
            builder.RegisterType<ManHourSyncJob>().AsImplementedInterfaces();
            //builder.RegisterType<FeedManhourJob>().AsImplementedInterfaces();
            //builder.RegisterType<FeedIncidentJob>().AsImplementedInterfaces();
            builder.RegisterType<LocationDateTimeJob>().AsImplementedInterfaces();
            builder.RegisterType<EmailNearRepeatAndDuplicateJob>().AsImplementedInterfaces();
            builder.RegisterType<EmailNotificationForPotentialZetoJob>().AsImplementedInterfaces();
            builder.RegisterType<ResetOrganizationTreeJob>().AsImplementedInterfaces();
            builder.RegisterType<CleanSyncJob>().AsImplementedInterfaces();
            builder.RegisterType<OracleSyncJob>().AsImplementedInterfaces();
            builder.RegisterType<SyncDataToUhseJob>().AsImplementedInterfaces();
            builder.RegisterType<OrgaSynchronizationService>().AsImplementedInterfaces();
            builder.RegisterType<ClearCaptchaJob>().AsImplementedInterfaces();

            // Register the action filter
            builder.RegisterType<UserActivityLogAttribute>()
                .AsWebApiActionFilterFor<ApiController>() // This ensures the filter is used in Web API controllers
                .InstancePerRequest();

            // Register Web API filter provider for Autofac to resolve filters
            builder.RegisterWebApiFilterProvider(config);
            // Background job 
            _container = builder.Build();

            GlobalConfiguration.Configuration.UseAutofacActivator(_container);

            return _container;
        }
        ///<Summary>
        /// 
        ///</Summary>
        public static IContainer ConfigureIoc(HttpConfiguration config, IAppBuilder app)
        {
            var container = GetContainer(config, app);
            config.DependencyResolver = new AutofacWebApiDependencyResolver(container);

            return container;
        }
    }
}
