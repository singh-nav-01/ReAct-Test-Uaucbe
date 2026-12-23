using Petronas.Data.Common;
using Petronas.Model;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities.MasterData;
using Petronas.Model.Entities.UAUC;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public interface IPetronasUnitOfWork : IDisposable
    {
        PetronasDbContext DataContext { get; }

        IUserRepository UserRepository { get; }
        IMdRepository<AuditClient> AuditClientRepository { get; }
        IRepository<RefreshToken> RefreshTokenRepository { get; }

        IRepository<HistoryTracking> HistoryTrackingRepository { get; }
        IRepository<HistoryTrackingValue> HistoryTrackingValueRepository { get; }

        IRepository<EmailQueue> EmailQueueRepository { get; }
        IRepository<EmailSent> EmailSentRepository { get; }
        IRepository<EmailTemplate> EmailTemplateRepository { get; }
        IRepository<CredentialSource> CredentialSourceRepository { get; }
        IRepository<Schedule> ScheduleRepository { get; }

        EventGridLogRepository EventGridLogRepository { get; }

        IRepository<WorkflowHistory> WorkflowHistoryRepository { get; }
        IRepository<WorkflowTaskView> WorkflowTaskViewRepository { get; }
        IRepository<WorkflowTaskViewAuthorize> WorkflowTaskViewAuthorizeRepository { get; }

        IRepository<WorkflowControl> WorkflowControlRepository { get; }
        IRepository<WorkflowStateControl> WorkflowStateControlRepository { get; }
        IRepository<WorkflowStateTask> WorkflowStateTaskRepository { get; }
        IRepository<WorkflowStateEmail> WorkflowStateEmailRepository { get; }

        IRepository<WorkflowStateControlAuthorize> WorkflowStateControlAuthorizeRepository { get; }
        IRepository<WorkflowStateEmailAuthorize> WorkflowStateEmailAuthorizeRepository { get; }
        IRepository<WorkflowStateTaskAuthorize> WorkflowStateTaskAuthorizeRepository { get; }
        IRepository<WorkflowStateCommandAuthorize> WorkflowStateCommandAuthorizeRepository { get; }
        IRepository<WorkflowConfiguration> WorkflowConfigurationRepository { get; }
        IRepository<WorkflowState> WorkflowStateRepository { get; }
        IRepository<WorkflowStateCommand> WorkflowStateCommandRepository { get; }
        IRepository<WorkflowActor> WorkflowActorRepository { get; }
        IRepository<WorkflowParameter> WorkflowParameterRepository { get; }
        IRepository<WorkflowInstance> WorkflowInstanceRepository { get; }
        IRepository<SchedulerJob> SchedulerJobRepository { get; }
        IRepository<UserTemplateUploadHistory> UserTemplateUploadHistoryRepository { get; }

        IRepository<ImportTemplateUploadHistory> ImportTemplateUploadHistoriesRepository { get; }
        IRepository<Feedback> FeedbackRepository { get; }
        IRepository<FiveStarRatingSubmission> FiveStarRatingSubmissionRepository { get; }

        IRepository<Captcha> CaptchaRepository { get; }

        #region UAUC
        IIntegrationRepository<UAUCReport> UAUCReportRepository { get; }

        IIntegrationRepository<UAUCRunningNumber> UAUCRunningNumberRepository { get; }


        IIntegrationRepository<Finding> FindingRepository { get; }

        IIntegrationRepository<ActionItem> ActionItemRepository { get; }

        IIntegrationRepository<ActionItemOtherActionParty> ActionItemOtherActionPartyRepository { get; }

        IRepository<ActionItemRecommendedLocation> ActionItemRecommendedLocationRepository { get; }

        IRepository<NearMissReport> NearMissReportRepository { get; }

        IRepository<NearMissRootCauseCategory> NearMissRootCauseCategoryRepository { get; }

        IRepository<UAUCReportChecklist> UAUCReportChecklistRepository { get; }

        IRepository<UAUCReportActivity> UAUCReportActivityRepository { get; }

        IRepository<UAUCReportOtherEndorser> UAUCReportOtherEndorserRepository { get; }

        IRepository<UAUCReportOtherResumptionAuthority> UAUCReportOtherResumptionAuthorityRepository { get; }

        IRepository<UAUCReportOtherObserver> UAUCReportOtherObserverRepository { get; }

        IIntegrationRepository<ActionVerifier> ActionVerifierRepository { get; }

        IRepository<UAUCNearRepeatEmail> UAUCNearRepeatEmailRepository { get; }

        IRepository<UAUCPotentialZetoEmail> UAUCPotentialZetoEmailRepository { get; }
        IRepository<UAUCInvestigation> UAUCInvestigationRepository { get; }
        IRepository<UAUCRootCauseCategory> UAUCRootCauseCategoryRepository { get; }
        #endregion

        #region UAUC Insight
        IRepository<UAUCAnalytic> UAUCAnalyticRepository { get; }
        IRepository<UAUCAnalyticPreprocessing> UAUCAnalyticPreprocessingRepository { get; }
        IRepository<UAUCAnalyticZeto> UAUCAnalyticZetoRepository { get; }
        IRepository<UAUCIncident> UAUCIncidentRepository { get; }
        IRepository<UAUCAnalyticTS> UAUCAnalyticTSRepository { get; }
        IRepository<QualityCheckingCriteria> QualityCheckingCriteriaRepository { get; }
        IRepository<UAUCAnalyticSafe> UAUCAnalyticSafeRepository { get; }
        IRepository<UAUCAnalyticManhour> UAUCAnalyticManhourRepository { get; }
        IRepository<UAUCManhour> UAUCManhourRepository { get; }
        IRepository<UAUCAnalyticRisk> UAUCAnalyticRiskRepository { get; }
        IRepository<UAUCAnalyticSubcategory> UAUCAnalyticSubcategoryRepository { get; }

        ICoreRepository<SummaryHazard> SummaryHazardRepository { get; }
        ICoreRepository<SummaryHazardPotentialIncident> SummaryHazardPotentialRepository { get; }
        ICoreRepository<SummaryZeto> SummaryZetoRepository { get; }
        ICoreRepository<SummaryZetoPotentialIncident> SummaryZetoPotentialIncidentRepository { get; }
        ICoreRepository<SummaryNearRepeat> SummaryNearRepeatRepository { get; }
        //ICoreRepository<SummaryNearRepeatPotentialIncident> SummaryNearRepeatPotentialIncidentRepository { get; }
        //ICoreRepository<SummaryNearRepeatParentChecklist> SummaryNearRepeatParentChecklistRepository { get; }
        //ICoreRepository<SummaryNearRepeatObservation> SummaryNearRepeatObservationRepository { get; }
        ICoreRepository<SummaryNearRepeatDetails> SummaryNearRepeatDetailsRepository { get; }
        ICoreRepository<SummaryNearRepeatParentChecklistDetails> SummaryNearRepeatParentChecklistDetailsRepository { get; }
        ICoreRepository<SummaryPotentialIncidentCategory> SummaryPotentialIncidentCategoriesRepository { get; }
        ICoreRepository<SummaryHazardCategory> SummaryHazardCategoriesRepository { get; }
        ICoreRepository<SummaryZetoCategory> SummaryZetoCategoriesRepository { get; }
        ICoreRepository<SummaryManhour> SummaryManhourRepository { get; }
        ICoreRepository<SummaryHazardPotentialIncidentSubcategory> SummaryHazardPotentialIncidentSubcategoryRepository { get; }
        IRepository<Favorite> FavoriteRepository { get; }

        ICoreRepository<SummaryHazardExtension> SummaryHazardExtensionRepository { get; }
        ICoreRepository<SummaryHazardCategoryExtension> SummaryHazardCategoryExtensionRepository { get; }
        ICoreRepository<SummaryHazardPotentialIncidentExtension> SummaryHazardPotentialIncidentExtensionRepository { get; }
        IRepository<UAUCAnalyticPotentialIncident> UAUCAnalyticPotentialIncidentRepository { get; }
        #endregion

        #region Master Data

        IMdRepository<ApplicationRole> RoleRepository { get; }
        IMdRepository<Enumeration> EnumerationRepository { get; }
        IMdRepository<EnumerationItem> EnumerationItemRepository { get; }
        IMdRepository<Country> CountryRepository { get; }
        IMdRepository<RootCause> RootCauseRepository { get; }
        IMdRepository<MDEnterprise> MDEnterpriseRepository { get; }
        IMdRepository<MDMobileVersion> MDMobileVersionRepository { get; }
        IMdRepository<MDEnterpriseUserMapping> MDEnterpriseUserMappingRepository { get; }
        IMdIntegrationRepository<MDLocation> MDLocationRepository { get; }
        IMdRepository<MDAccessRight> MDAccessRightRepository { get; }
        IMdRepository<MDRoleGroupProperty> MDRoleGroupPropertyRepository { get; }
        IMdIntegrationRepository<RoleGroupPropertyUserMapping> RoleGroupPropertyUserMappingRepository { get; }
        IMdRepository<RoleAccessRightMapping> RoleAccessRightMappingRepository { get; }
        IMdIntegrationRepository<MDCheckList> MDCheckListRepository { get; }
        IMdIntegrationRepository<MDActivity> MDActivityRepository { get; }
        IMdIntegrationRepository<Priority> PriorityRepository { get; }
        IMdIntegrationRepository<MDFindingCategory> MDFindingCategoryRepository { get; }
        IMdIntegrationRepository<MDSWACategory> MDSWACategoryRepository { get; }
        IMdIntegrationRepository<MDLocationType> MDLocationTypeRepository { get; }
        IMdIntegrationRepository<MDCheckListEnterpriseMapping> MDCheckListEnterpriseMapping { get; }
        IMdRepository<MDEmailSetting> MdEmailSettingRepository { get; }
        IMdIntegrationRepository<MDOrganization> MDOrganizationRepository { get; }
        IRepository<AnalyticTooltip> AnalyticTooltipRepository { get; }
        IRepository<UAUCAnalyticROC> UAUCAnalyticROCRepository { get; }
        IRepository<PotentialSubCategory> PotentialSubCategoryRepository { get; }
        IRepository<MDLocationMarsMapping> MDLocationMarsMappingRepository { get; }
        IRepository<UserSetting> UserSettingRepository { get; }
        IMdRepository<MDCompulsorySetting> MDCompulsorySettingRepository { get; }
        IMdRepository<MDKeyword> MDKeywordRepository { get; }
        IMdRepository<MDKeywordMapping> MDKeywordMappingRepository { get; }
        IMdRepository<MDTypeOfEmergencyResponse> MDTypeOfEmergencyResponseRepository { get; }
        IRepository<LogRequest> LogRequestRepository { get; }
        IMdRepository<MDFiveStarRating> MDFiveStarRatingRepository { get; }
        IMdRepository<MDFiveStarTenant> MDFiveStarTenantRepository { get; }

        IRepository<MDQrCode> QrCodeRepository { get; }
        IRepository<UserDepartmentMapping> UserDepartmentMappingRepository { get; }

        #endregion

        #region Oracle
        IOrgaRepository<OracleCompany> OracleCompanyRepository { get; }
        IOrgaRepository<OracleOrganizationUnit> OracleOrganizationUnitRepository { get; }
        IOrgaRepository<OracleEmployeeBasic> OracleEmployeeBasicRepository { get; }
        #endregion

        void SetDetachChanges(bool value);
        int SaveChanges();
        Task<int> SaveChangesAsync();

        int SaveChangesWithoutDetail();

        IRepository<T> Repository<T>() where T : EntityBase, IEntityBase;
        //List<TA> SqlQuery<TA>(string command) where TA : class;
        List<TA> SqlQuery<TA>(string command, params object[] parameters) where TA : class;
        Task<int> ExecuteSqlCommandAsync(string command);
        void EnableFilter();
    }
}
