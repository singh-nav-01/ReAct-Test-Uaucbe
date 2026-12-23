using Autofac;
using EntityFramework.DynamicFilters;
using Microsoft.AspNet.Identity.EntityFramework;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Migrations;
using Petronas.Model;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities.MasterData;
using Petronas.Model.Entities.UAUC;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Petronas.Data
{
    public delegate void TableUpdated(IEnumerable<DbEntityEntry> entities);
    public delegate void LogHistoryTracker(IEnumerable<DbEntityEntry> entities);

    public class PetronasDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid, ApplicationUserLogin, ApplicationUserRole, ApplicationUserClaim>, IPetronasDbContext
    {
        public TableUpdated TableUpdatedEvent { get; set; }
        public LogHistoryTracker LogHistoryTrackerEvent { get; set; }
        public IComponentContext Container { get; set; }

        public DbSet<AuditClient> AuditClients { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }
        public DbSet<EmailQueue> EmailQueues { get; set; }
        public DbSet<EmailSent> EmailSents { get; set; }
        public DbSet<CredentialSource> CredentialSources { get; set; }
        public DbSet<HistoryTracking> HistoryTrackings { get; set; }
        public DbSet<HistoryTrackingValue> HistoryTrackingValues { get; set; }
        public DbSet<SchedulerJob> SchedulerJobs { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<UserTemplateUploadHistory> UserTemplateUploadHistories { get; set; }
        public DbSet<ImportTemplateUploadHistory> ImportTemplateUploadHistories { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<FiveStarRatingSubmission> FiveStarRatingSubmissions { get; set; }
        public DbSet<Captcha> Captchas { get; set; }


        #region UAUC
        public DbSet<UAUCReport> UAUCReports { get; set; }

        public DbSet<UAUCRunningNumber> UAUCRunningNumbers { get; set; }

        public DbSet<Finding> Findings { get; set; }

        public DbSet<ActionItem> ActionItems { get; set; }

        public DbSet<ActionItemOtherActionParty> ActionItemOtherActionPartys { get; set; }

        public DbSet<ActionItemRecommendedLocation> ActionItemRecommendedLocations { get; set; }

        public DbSet<NearMissReport> NearMissReports { get; set; }

        public DbSet<NearMissRootCauseCategory> NearMissRootCauseCategorys { get; set; }

        public DbSet<UAUCReportChecklist> UAUCReportChecklists { get; set; }

        public DbSet<UAUCReportActivity> UAUCReportActivities { get; set; }


        public DbSet<UAUCReportOtherEndorser> UAUCReportOtherEndorsers { get; set; }

        public DbSet<UAUCReportOtherResumptionAuthority> UAUCReportOtherResumptionAuthorities { get; set; }

        public DbSet<UAUCReportOtherObserver> UAUCReportOtherObservers { get; set; }

        public DbSet<ActionVerifier> ActionVerifiers { get; set; }
        public DbSet<UAUCReportElement> UaucReportElements { get; set; }
        public DbSet<UAUCInvestigation> UAUCInvestigations { get; set; }
        public DbSet<UAUCRootCauseCategory> UAUCRootCauseCategories { get; set; }
        #endregion

        #region UAUC Insight

        public DbSet<UAUCAnalytic> UAUCAnalytics { get; set; }
        public DbSet<UAUCAnalyticNR> UAUCAnalyticNRs { get; set; }
        public DbSet<UAUCAnalyticRid> UAUCAnalyticRid { get; set; }
        public DbSet<UAUCAnalyticPreprocessing> UAUCAnalyticPreprocessings { get; set; }
        public DbSet<UAUCAnalyticZeto> UAUCAnalyticZetos { get; set; }
        public DbSet<UAUCIncident> UAUCIncidents { get; set; }
        public DbSet<UAUCAnalyticTS> UAUCAnalyticTS { get; set; }
        public DbSet<QualityCheckingCriteria> QualityCheckingCriterias { get; set; }
        public DbSet<UAUCAnalyticSafe> UAUCAnalyticSafes { get; set; }
        public DbSet<UAUCAnalyticManhour> UAUCAnalyticManhours { get; set; }
        public DbSet<UAUCManhour> UAUCManhours { get; set; }
        public DbSet<UAUCAnalyticROC> UAUCAnalyticROCs { get; set; }
        public DbSet<UAUCAnalyticRisk> UAUCAnalyticRisks { get; set; }
        public DbSet<UAUCNearRepeatEmail> UAUCNearRepeatEmails { get; set; }
        public DbSet<UAUCPotentialZetoEmail> UAUCPotentialZetoEmails { get; set; }
        public DbSet<SummaryHazard> SummaryHazards { get; set; }
        public DbSet<SummaryHazardPotentialIncident> SummaryHazardPotentialIncidents { get; set; }
        public DbSet<SummaryZeto> SummaryZetos { get; set; }
        public DbSet<SummaryZetoPotentialIncident> SummaryZetoPotentialIncidents { get; set; }
        public DbSet<SummaryNearRepeat> SummaryNearRepeats { get; set; }
        //public DbSet<SummaryNearRepeatPotentialIncident> SummaryNearRepeatPotentialIncidents { get; set; }
        //public DbSet<SummaryNearRepeatParentChecklist> SummaryNearRepeatParentChecklists { get; set; }
        //public DbSet<SummaryNearRepeatObservation> SummaryNearRepeatObservations { get; set; }
        public DbSet<SummaryNearRepeatDetails> SummaryNearRepeatDetails { get; set; }
        public DbSet<SummaryNearRepeatParentChecklistDetails> SummaryNearRepeatParentChecklistDetails { get; set; }
        public DbSet<SummaryPotentialIncidentCategory> SummaryPotentialIncidentCategories { get; set; }
        public DbSet<SummaryHazardCategory> SummaryHazardCategories { get; set; }
        public DbSet<SummaryZetoCategory> SummaryZetoCategories { get; set; }
        public DbSet<UAUCAnalyticSubcategory> UAUCAnalyticSubcategories { get; set; }
        public DbSet<SummaryManhour> SummaryManhours { get; set; }
        public DbSet<SummaryHazardPotentialIncidentSubcategory> SummaryHazardPotentialIncidentSubcategorys { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<UAUCAnalyticNearRepeat> UAUCAnalyticNearRepeats { get; set; }

        public DbSet<SummaryHazardExtension> SummaryHazardExtensions { get; set; }
        public DbSet<SummaryHazardCategoryExtension> SummaryHazardCategoryExtensions { get; set; }
        public DbSet<SummaryHazardPotentialIncidentExtension> SummaryHazardPotentialIncidentExtensions { get; set; }
        public DbSet<UAUCAnalyticNRDate> UAUCAnalyticNRDates { get; set; }
        public DbSet<UAUCAnalyticPotentialIncident> UaucAnalyticPotentialIncidents { get; set; }

        #endregion

        #region Master Data
        public DbSet<MDAccessRight> AccessRights { get; set; }
        public DbSet<RoleAccessRightMapping> RoleAccessRightMappings { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Enumeration> Enumerations { get; set; }
        public DbSet<EnumerationItem> EnumerationItems { get; set; }
        public DbSet<MDEnterprise> MDEnterprises { get; set; }
        public DbSet<MDEnterpriseUserMapping> MDEnterpriseUserMappings { get; set; }
        public DbSet<MDLocation> MDLocations { get; set; }
        public DbSet<MDRoleGroupProperty> MDRoleGroupProperties { get; set; }
        public DbSet<RoleGroupPropertyUserMapping> RoleGroupPropertyUserMappings { get; set; }
        public DbSet<MDCheckListEnterpriseMapping> MdCheckListEnterpriseMappings { get; set; }
        public DbSet<MDEmailSetting> MdEmailSettings { get; set; }
        public DbSet<MDCheckList> CheckLists { get; set; }
        public DbSet<MDActivity> Activities { get; set; }
        public DbSet<MDMobileVersion> MdMobileVersions { get; set; }
        public DbSet<MDFindingCategory> MDFindingCategories { get; set; }
        public DbSet<MDSWACategory> MDSWACategories { get; set; }
        public DbSet<Priority> Priorities { get; set; }
        public DbSet<RootCause> RootCauses { get; set; }
        public DbSet<MDLocationType> LocationTypes { get; set; }
        public DbSet<MDOrganization> MDOrganizations { get; set; }
        public DbSet<AnalyticTooltip> AnalyticTooltips { get; set; }
        public DbSet<PotentialSubCategory> PotentialSubCategories { get; set; }
        public DbSet<MDLocationMarsMapping> MDLocationMarsMappings { get; set; }
        public DbSet<UserSetting> UserSettings { get; set; }
        public DbSet<MDCompulsorySetting> MDCompulsorySettings { get; set; }
        public DbSet<MDKeyword> MDKeywords { get; set; }
        public DbSet<MDElement> MdElements { get; set; }
        public DbSet<MDKeywordMapping> MDKeywordMappings { get; set; }
        public DbSet<MDTypeOfEmergencyResponse> MDTypeOfEmergencyResponses { get; set; }
        public DbSet<LogRequest> LogRequest { get; set; }
        public DbSet<MDFiveStarRating> MDFiveStarRatings { get; set; }
        public DbSet<MDFiveStarTenant> MDFiveStarTenants { get; set; }
        public DbSet<MDQrCode> QrCodes { get; set; }
        public DbSet<UserDepartmentMapping> UserDepartmentMappings { get; set; }

        #endregion

        #region Workflow Entities

        public DbSet<WorkflowConfiguration> WorkflowConfigurations { get; set; }
        public DbSet<WorkflowActor> WorkflowActors { get; set; }
        public DbSet<WorkflowState> WorkflowStates { get; set; }
        public DbSet<WorkflowControl> WorkflowControls { get; set; }
        public DbSet<WorkflowParameter> WorkflowParameters { get; set; }
        public DbSet<WorkflowStateCommand> WorkflowStateCommands { get; set; }
        public DbSet<WorkflowStateCommandAuthorize> WorkflowStateCommandAuthorizes { get; set; }
        public DbSet<WorkflowStateControl> WorkflowStateControls { get; set; }
        public DbSet<WorkflowStateControlAuthorize> WorkflowStateControlAuthorizes { get; set; }
        public DbSet<WorkflowStateEmail> WorkflowStateEmails { get; set; }
        public DbSet<WorkflowStateEmailAuthorize> WorkflowStateEmailAuthorizes { get; set; }
        public DbSet<WorkflowStateTask> WorkflowStateTasks { get; set; }
        public DbSet<WorkflowStateTaskAuthorize> WorkflowStateTaskAuthorizes { get; set; }
        public DbSet<WorkflowTaskView> WorkflowTaskViews { get; set; }
        public DbSet<WorkflowTaskViewAuthorize> WorkflowTaskViewAuthorizes { get; set; }
        public DbSet<WorkflowHistory> WorkflowHistories { get; set; }
        public DbSet<WorkflowInstance> WorkflowInstances { get; set; }
        public DbSet<EventGridLog> EventGridLogs { get; set; }

        #endregion

        #region Oracle
        public DbSet<OracleCompany> OracleCompanies { get; set; }
        public DbSet<OracleOrganizationUnit> OracleOrganizationUnits { get; set; }
        public DbSet<OracleEmployeeBasic> OracleEmployeeBasics { get; set; }
        #endregion

        public PetronasDbContext()
            : base("Name=PetronasDbContext")
        {
            var isMigrateDatabaseToLatestVersion = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.MigrateDatabaseToLatestVersion);
            if (isMigrateDatabaseToLatestVersion)
            {
                Database.SetInitializer(new MigrateDatabaseToLatestVersion<PetronasDbContext, Configuration>());
            }
            else
            {
                Database.SetInitializer<PetronasDbContext>(null);
            }
            this.Database.CommandTimeout = 360;
            this.Database.Log = (command) =>
            {
                try
                {
                    File.AppendAllText("d:\\Log_SQL_UAUC.log", command);
                }
                catch
                {

                }
            };
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //add filter to get only IsDeleted = false for all tables
            modelBuilder.Filter(Constant.EntityFrameworkConfiguration.FilterIsDelete, (IEntityBase d) => d.IsDeleted, false);
            modelBuilder.DisableFilterGlobally(Constant.EntityFrameworkConfiguration.FilterIsDelete);

            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

            modelBuilder.Entity<ApplicationUser>()
                .HasOptional(c => c.CredentialSource)
                .WithMany(t => t.AspNetUsers)
                .HasForeignKey(m => m.CredentialSourceId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<WorkflowStateCommand>()
                .HasRequired(c => c.WorkflowState)
                .WithMany(t => t.WorkflowStateCommands)
                .HasForeignKey(m => m.WorkflowStateId)
                .WillCascadeOnDelete(false);
            modelBuilder.Entity<WorkflowStateCommand>()
                .HasRequired(c => c.NextState)
                .WithMany(t => t.WorkflowRelatedStateCommands)
                .HasForeignKey(m => m.NextStateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MDEnterpriseUserMapping>()
                .HasRequired(c => c.User)
                .WithMany(c => c.MDEnterpriseUserMappings)
                .HasForeignKey(m => m.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RoleGroupPropertyUserMapping>()
               .HasRequired(c => c.User)
               .WithMany(c => c.RoleGroupPropertyUserMappings)
               .HasForeignKey(m => m.UserId)
               .WillCascadeOnDelete(false);

            modelBuilder.Entity<RoleAccessRightMapping>()
              .HasRequired(c => c.Role)
              .WithMany(c => c.RoleAccessRightMappings)
              .HasForeignKey(m => m.RoleId)
              .WillCascadeOnDelete(false);

            modelBuilder.Entity<RoleAccessRightMapping>()
               .HasRequired(c => c.MDAccessRight)
               .WithMany(c => c.RoleAccessRightMappings)
               .HasForeignKey(m => m.MDAccessRightId)
               .WillCascadeOnDelete(false);

            modelBuilder.Entity<UAUCReport>()
               .HasOptional(c => c.Analytic)
               .WithRequired(c => c.Report);

            modelBuilder.Entity<UAUCReport>()
               .HasOptional(c => c.AnalyticNR)
               .WithRequired(c => c.Report);

            modelBuilder.Entity<UAUCReport>()
               .HasOptional(c => c.AnalyticPreprocessing)
               .WithRequired(c => c.Report);

            modelBuilder.Entity<MDEnterprise>()
               .HasOptional(c => c.QualityCheckingCriteria)
               .WithRequired(c => c.BU);

            modelBuilder.Entity<UAUCReport>()
               .HasOptional(c => c.AnalyticSafe)
               .WithRequired(c => c.Report);

            modelBuilder.Entity<UAUCReport>()
              .HasOptional(c => c.UAUCAnalyticSubcategory)
              .WithRequired(c => c.Report);

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            SaveChangeDetail();
            return base.SaveChanges();
        }

        public int SaveChangesWithoutDetail()
        {
            Configuration.AutoDetectChangesEnabled = false;
            var res = base.SaveChanges();
            Configuration.AutoDetectChangesEnabled = true;
            return res;
        }

        public override Task<int> SaveChangesAsync()
        {
            SaveChangeDetail();
            return base.SaveChangesAsync();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangeDetail();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SaveChangeDetail()
        {
            ChangeTracker.DetectChanges();
            var changedEntities = ChangeTracker.Entries().ToList();
            // Maybe clear cache for unchanged entites I don't filter unchange
            if (TableUpdatedEvent != null) TableUpdatedEvent(changedEntities);
            // NO need log history, delete workflow for unchange entities
            changedEntities = changedEntities.Where(t => t.State != EntityState.Unchanged).ToList();

            if (LogHistoryTrackerEvent != null) LogHistoryTrackerEvent(changedEntities);
        }
    }
}
