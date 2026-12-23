using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities.MasterData;
using Petronas.Model.Entities.UAUC;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Threading;
using System.Threading.Tasks;

namespace Petronas.Data
{
    public interface IPetronasDbContext : IDisposable
    {
        DbSet<AuditClient> AuditClients { get; set; }
        DbSet<EmailTemplate> EmailTemplates { get; set; }
        DbSet<EmailQueue> EmailQueues { get; set; }
        DbSet<EmailSent> EmailSents { get; set; }
        DbSet<RefreshToken> RefreshTokens { get; set; }
        DbSet<CredentialSource> CredentialSources { get; set; }

        DbSet<HistoryTracking> HistoryTrackings { get; set; }
        DbSet<HistoryTrackingValue> HistoryTrackingValues { get; set; }
        DbSet<Schedule> Schedules { get; set; }

        DbSet<UserTemplateUploadHistory> UserTemplateUploadHistories { get; set; }
        DbSet<FiveStarRatingSubmission> FiveStarRatingSubmissions { get; set; }

        DbSet<Captcha> Captchas { get; set; }

        #region UAUC
        DbSet<UAUCReport> UAUCReports { get; set; }

        DbSet<UAUCRunningNumber> UAUCRunningNumbers { get; set; }

        DbSet<Finding> Findings { get; set; }

        DbSet<ActionItem> ActionItems { get; set; }

        DbSet<ActionItemOtherActionParty> ActionItemOtherActionPartys { get; set; }

        DbSet<ActionItemRecommendedLocation> ActionItemRecommendedLocations { get; set; }

        DbSet<NearMissReport> NearMissReports { get; set; }

        DbSet<NearMissRootCauseCategory> NearMissRootCauseCategorys { get; set; }

        DbSet<UAUCReportChecklist> UAUCReportChecklists { get; set; }

        DbSet<UAUCReportActivity> UAUCReportActivities { get; set; }


        DbSet<UAUCReportOtherEndorser> UAUCReportOtherEndorsers { get; set; }

        DbSet<UAUCReportOtherResumptionAuthority> UAUCReportOtherResumptionAuthorities { get; set; }

        DbSet<UAUCReportOtherObserver> UAUCReportOtherObservers { get; set; }

        DbSet<ActionVerifier> ActionVerifiers { get; set; }
        DbSet<UAUCInvestigation> UAUCInvestigations { get; set; }
        DbSet<UAUCRootCauseCategory> UAUCRootCauseCategories { get; set; }
        #endregion

        #region UAUC Insight
        DbSet<UAUCAnalytic> UAUCAnalytics { get; set; }
        DbSet<UAUCAnalyticNR> UAUCAnalyticNRs { get; set; }
        DbSet<UAUCAnalyticPreprocessing> UAUCAnalyticPreprocessings { get; set; }
        DbSet<UAUCAnalyticZeto> UAUCAnalyticZetos { get; set; }
        DbSet<UAUCIncident> UAUCIncidents { get; set; }
        DbSet<UAUCAnalyticTS> UAUCAnalyticTS { get; set; }
        DbSet<QualityCheckingCriteria> QualityCheckingCriterias { get; set; }
        DbSet<UAUCAnalyticSafe> UAUCAnalyticSafes { get; set; }
        DbSet<UAUCAnalyticManhour> UAUCAnalyticManhours { get; set; }
        DbSet<UAUCManhour> UAUCManhours { get; set; }
        DbSet<UAUCAnalyticROC> UAUCAnalyticROCs { get; set; }
        DbSet<UAUCAnalyticRisk> UAUCAnalyticRisks { get; set; }
        DbSet<UAUCNearRepeatEmail> UAUCNearRepeatEmails { get; set; }
        DbSet<UAUCPotentialZetoEmail> UAUCPotentialZetoEmails { get; set; }
        DbSet<SummaryHazard> SummaryHazards { get; set; }
        DbSet<SummaryHazardPotentialIncident> SummaryHazardPotentialIncidents { get; set; }
        DbSet<SummaryZeto> SummaryZetos { get; set; }
        DbSet<SummaryZetoPotentialIncident> SummaryZetoPotentialIncidents { get; set; }
        DbSet<SummaryNearRepeat> SummaryNearRepeats { get; set; }
        //DbSet<SummaryNearRepeatPotentialIncident> SummaryNearRepeatPotentialIncidents { get; set; }
        //DbSet<SummaryNearRepeatParentChecklist> SummaryNearRepeatParentChecklists { get; set; }
        //DbSet<SummaryNearRepeatObservation> SummaryNearRepeatObservations { get; set; }
        DbSet<SummaryNearRepeatDetails> SummaryNearRepeatDetails { get; set; }
        DbSet<SummaryNearRepeatParentChecklistDetails> SummaryNearRepeatParentChecklistDetails { get; set; }
        DbSet<SummaryPotentialIncidentCategory> SummaryPotentialIncidentCategories { get; set; }
        DbSet<SummaryHazardCategory> SummaryHazardCategories { get; set; }
        DbSet<SummaryZetoCategory> SummaryZetoCategories { get; set; }
        DbSet<UAUCAnalyticSubcategory> UAUCAnalyticSubcategories { get; set; }
        DbSet<SummaryManhour> SummaryManhours { get; set; }
        DbSet<SummaryHazardPotentialIncidentSubcategory> SummaryHazardPotentialIncidentSubcategorys { get; set; }
        DbSet<Favorite> Favorites { get; set; }

        DbSet<SummaryHazardExtension> SummaryHazardExtensions { get; set; }
        DbSet<SummaryHazardCategoryExtension> SummaryHazardCategoryExtensions { get; set; }
        DbSet<SummaryHazardPotentialIncidentExtension> SummaryHazardPotentialIncidentExtensions { get; set; }
        DbSet<UAUCAnalyticPotentialIncident> UaucAnalyticPotentialIncidents { get; set; }
        #endregion

        #region Master Data
        DbSet<MDAccessRight> AccessRights { get; set; }
        DbSet<Country> Countries { get; set; }
        DbSet<Enumeration> Enumerations { get; set; }
        DbSet<EnumerationItem> EnumerationItems { get; set; }
        DbSet<MDEnterprise> MDEnterprises { get; set; }
        DbSet<MDEnterpriseUserMapping> MDEnterpriseUserMappings { get; set; }
        DbSet<MDLocation> MDLocations { get; set; }
        DbSet<MDRoleGroupProperty> MDRoleGroupProperties { get; set; }
        DbSet<RoleGroupPropertyUserMapping> RoleGroupPropertyUserMappings { get; set; }
        DbSet<MDCheckListEnterpriseMapping> MdCheckListEnterpriseMappings { get; set; }
        DbSet<MDMobileVersion> MdMobileVersions { get; set; }
        DbSet<MDEmailSetting> MdEmailSettings { get; set; }
        DbSet<MDCheckList> CheckLists { get; set; }
        DbSet<MDActivity> Activities { get; set; }
        DbSet<MDFindingCategory> MDFindingCategories { get; set; }
        DbSet<MDSWACategory> MDSWACategories { get; set; }
        DbSet<Priority> Priorities { get; set; }
        DbSet<RootCause> RootCauses { get; set; }

        DbSet<MDOrganization> MDOrganizations { get; set; }
        DbSet<AnalyticTooltip> AnalyticTooltips { get; set; }
        DbSet<PotentialSubCategory> PotentialSubCategories { get; set; }
        DbSet<MDCompulsorySetting> MDCompulsorySettings { get; set; }
        DbSet<MDKeyword> MDKeywords { get; set; }
        DbSet<MDKeywordMapping> MDKeywordMappings { get; set; }
        DbSet<MDTypeOfEmergencyResponse> MDTypeOfEmergencyResponses { get; set; }

        DbSet<MDFiveStarRating> MDFiveStarRatings { get; set; }
        DbSet<MDFiveStarTenant> MDFiveStarTenants { get; set; }

        DbSet<MDQrCode> QrCodes { get; set; }

        DbSet<UserDepartmentMapping> UserDepartmentMappings { get; set; }
        #endregion

        #region Workflow Entities

        DbSet<WorkflowConfiguration> WorkflowConfigurations { get; set; }
        DbSet<WorkflowActor> WorkflowActors { get; set; }
        DbSet<WorkflowState> WorkflowStates { get; set; }
        DbSet<WorkflowControl> WorkflowControls { get; set; }
        DbSet<WorkflowParameter> WorkflowParameters { get; set; }
        DbSet<WorkflowStateCommand> WorkflowStateCommands { get; set; }
        DbSet<WorkflowStateCommandAuthorize> WorkflowStateCommandAuthorizes { get; set; }
        DbSet<WorkflowStateControl> WorkflowStateControls { get; set; }
        DbSet<WorkflowStateControlAuthorize> WorkflowStateControlAuthorizes { get; set; }
        DbSet<WorkflowStateEmail> WorkflowStateEmails { get; set; }
        DbSet<WorkflowStateEmailAuthorize> WorkflowStateEmailAuthorizes { get; set; }
        DbSet<WorkflowStateTask> WorkflowStateTasks { get; set; }
        DbSet<WorkflowStateTaskAuthorize> WorkflowStateTaskAuthorizes { get; set; }
        DbSet<WorkflowTaskView> WorkflowTaskViews { get; set; }
        DbSet<WorkflowTaskViewAuthorize> WorkflowTaskViewAuthorizes { get; set; }
        DbSet<WorkflowHistory> WorkflowHistories { get; set; }
        DbSet<WorkflowInstance> WorkflowInstances { get; set; }
        DbSet<EventGridLog> EventGridLogs { get; set; }

        #endregion

        #region Oracle
        DbSet<OracleCompany> OracleCompanies { get; set; }
        DbSet<OracleOrganizationUnit> OracleOrganizationUnits { get; set; }
        DbSet<OracleEmployeeBasic> OracleEmployeeBasics { get; set; }
        #endregion

        int SaveChanges();
        Task<int> SaveChangesAsync();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        DbChangeTracker ChangeTracker { get; }
        DbContextConfiguration Configuration { get; }
        Database Database { get; }
        DbEntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
        DbEntityEntry Entry(object entity);

        IEnumerable<DbEntityValidationResult> GetValidationErrors();

        DbSet Set(Type entityType);
        DbSet<TEntity> Set<TEntity>() where TEntity : class;
        string ToString();

        int SaveChangesWithoutDetail();
    }
}
