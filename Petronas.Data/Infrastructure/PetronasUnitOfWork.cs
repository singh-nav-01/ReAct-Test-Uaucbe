using Autofac;
using EntityFramework.DynamicFilters;
using Petronas.Core.Common;
using Petronas.Core.Exception;
using Petronas.Data.Common;
using Petronas.Model;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using Petronas.Model.Entities.MasterData;
using Petronas.Model.Entities.UAUC;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public class PetronasUnitOfWork : IPetronasUnitOfWork, IPetronasHistoryTrackingUnitOfWork
    {
        private readonly PetronasDbContext _dbContext;
        private readonly IUserIdentity _currentUser;

        public PetronasDbContext DataContext
        {
            get { return _dbContext; }
        }

        public PetronasUnitOfWork(IComponentContext container, PetronasDbContext dbContext, IUserIdentity currentUser)
        {
            _dbContext = dbContext;
            _dbContext.Container = container;
            _currentUser = currentUser;
        }

        private IMdRepository<RoleAccessRightMapping> _roleAccessRightMappingRepository;

        private IMdRepository<MDAccessRight> _mdAccessRightRepository;

        private IRepository<EmailQueue> _emailQueueRepository;

        public IRepository<EmailQueue> EmailQueueRepository
        {
            get { return _emailQueueRepository ?? (_emailQueueRepository = Repository<EmailQueue>()); }
        }

        private IRepository<EmailSent> _emailSentRepository;

        public IRepository<EmailSent> EmailSentRepository
        {
            get { return _emailSentRepository ?? (_emailSentRepository = Repository<EmailSent>()); }
        }

        private IMdRepository<ApplicationRole> _roleRepository;

        public IMdRepository<ApplicationRole> RoleRepository
        {
            get
            {
                return _roleRepository ??
                       (_roleRepository = new MdRepository<ApplicationRole>(_dbContext, _currentUser));
            }
        }

        private IRepository<EmailTemplate> _emailTemplateRepository;

        public IRepository<EmailTemplate> EmailTemplateRepository
        {
            get { return _emailTemplateRepository ?? (_emailTemplateRepository = Repository<EmailTemplate>()); }
        }

        private Repository<CredentialSource> _credentialSourceRepository;

        public IRepository<CredentialSource> CredentialSourceRepository
        {
            get
            {
                return _credentialSourceRepository ?? (_credentialSourceRepository =
                           new Repository<CredentialSource>(_dbContext, _currentUser));
            }
        }

        private IRepository<Schedule> _scheduleRepository;

        public IRepository<Schedule> ScheduleRepository
        {
            get
            {
                return _scheduleRepository ??
                       (_scheduleRepository = new Repository<Schedule>(_dbContext, _currentUser));
            }
        }

        private IUserRepository _userRepository;

        public IUserRepository UserRepository
        {
            get { return _userRepository ?? (_userRepository = new UserRepository(_dbContext, _currentUser)); }
        }

        private IMdRepository<AuditClient> _auditClientRepository;

        public IMdRepository<AuditClient> AuditClientRepository
        {
            get
            {
                return _auditClientRepository ??
                       (_auditClientRepository = new MdRepository<AuditClient>(_dbContext, _currentUser));
            }
        }

        private IRepository<RefreshToken> _refreshTokenRepository;

        public IRepository<RefreshToken> RefreshTokenRepository
        {
            get
            {
                return _refreshTokenRepository ??
                       (_refreshTokenRepository = new Repository<RefreshToken>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowHistory> _workflowHistoryRepository;

        public IRepository<WorkflowHistory> WorkflowHistoryRepository
        {
            get
            {
                return _workflowHistoryRepository ?? (_workflowHistoryRepository =
                           new Repository<WorkflowHistory>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowControl> _workflowControlRepository;

        public IRepository<WorkflowControl> WorkflowControlRepository
        {
            get
            {
                return _workflowControlRepository ?? (_workflowControlRepository =
                           new Repository<WorkflowControl>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateControl> _workflowStateControlRepository;

        public IRepository<WorkflowStateControl> WorkflowStateControlRepository
        {
            get
            {
                return _workflowStateControlRepository ?? (_workflowStateControlRepository =
                           new Repository<WorkflowStateControl>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateTask> _workflowStateTaskRepository;

        public IRepository<WorkflowStateTask> WorkflowStateTaskRepository
        {
            get
            {
                return _workflowStateTaskRepository ?? (_workflowStateTaskRepository =
                           new Repository<WorkflowStateTask>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateEmail> _workflowStateEmailRepository;

        public IRepository<WorkflowStateEmail> WorkflowStateEmailRepository
        {
            get
            {
                return _workflowStateEmailRepository ?? (_workflowStateEmailRepository =
                           new Repository<WorkflowStateEmail>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateControlAuthorize> _workflowStateControlAuthorizeRepository;

        public IRepository<WorkflowStateControlAuthorize> WorkflowStateControlAuthorizeRepository
        {
            get
            {
                return _workflowStateControlAuthorizeRepository ?? (_workflowStateControlAuthorizeRepository =
                           new Repository<WorkflowStateControlAuthorize>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateEmailAuthorize> _workflowStateEmailAuthorizeRepository;

        public IRepository<WorkflowStateEmailAuthorize> WorkflowStateEmailAuthorizeRepository
        {
            get
            {
                return _workflowStateEmailAuthorizeRepository ?? (_workflowStateEmailAuthorizeRepository =
                           new Repository<WorkflowStateEmailAuthorize>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateTaskAuthorize> _workflowStateTaskAuthorizeRepository;

        public IRepository<WorkflowStateTaskAuthorize> WorkflowStateTaskAuthorizeRepository
        {
            get
            {
                return _workflowStateTaskAuthorizeRepository ?? (_workflowStateTaskAuthorizeRepository =
                           new Repository<WorkflowStateTaskAuthorize>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateCommandAuthorize> _workflowStateCommandAuthorizeRepository;

        public IRepository<WorkflowStateCommandAuthorize> WorkflowStateCommandAuthorizeRepository
        {
            get
            {
                return _workflowStateCommandAuthorizeRepository ?? (_workflowStateCommandAuthorizeRepository =
                           new Repository<WorkflowStateCommandAuthorize>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowConfiguration> _workflowConfigurationRepository;

        public IRepository<WorkflowConfiguration> WorkflowConfigurationRepository
        {
            get
            {
                return _workflowConfigurationRepository ?? (_workflowConfigurationRepository =
                           new Repository<WorkflowConfiguration>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowState> _workflowStateRepository;

        public IRepository<WorkflowState> WorkflowStateRepository
        {
            get
            {
                return _workflowStateRepository ??
                       (_workflowStateRepository = new Repository<WorkflowState>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowStateCommand> _workflowStateCommandRepository;

        public IRepository<WorkflowStateCommand> WorkflowStateCommandRepository
        {
            get
            {
                return _workflowStateCommandRepository ?? (_workflowStateCommandRepository =
                           new Repository<WorkflowStateCommand>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowActor> _workflowActorRepository;

        public IRepository<WorkflowActor> WorkflowActorRepository
        {
            get
            {
                return _workflowActorRepository ??
                       (_workflowActorRepository = new Repository<WorkflowActor>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowParameter> _workflowParameterRepository;

        public IRepository<WorkflowParameter> WorkflowParameterRepository
        {
            get
            {
                return _workflowParameterRepository ?? (_workflowParameterRepository =
                           new Repository<WorkflowParameter>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowTaskView> _workflowTaskViewRepository;

        public IRepository<WorkflowTaskView> WorkflowTaskViewRepository
        {
            get
            {
                return _workflowTaskViewRepository ?? (_workflowTaskViewRepository =
                           new Repository<WorkflowTaskView>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowTaskViewAuthorize> _workflowTaskViewAuthorizeRepository;

        public IRepository<WorkflowTaskViewAuthorize> WorkflowTaskViewAuthorizeRepository
        {
            get
            {
                return _workflowTaskViewAuthorizeRepository ?? (_workflowTaskViewAuthorizeRepository =
                           new Repository<WorkflowTaskViewAuthorize>(_dbContext, _currentUser));
            }
        }

        private IRepository<WorkflowInstance> _workflowInstanceRepository;

        public IRepository<WorkflowInstance> WorkflowInstanceRepository
        {
            get
            {
                return _workflowInstanceRepository ?? (_workflowInstanceRepository =
                           new Repository<WorkflowInstance>(_dbContext, _currentUser));
            }
        }

        private EventGridLogRepository _eventGridLogRepository;

        public EventGridLogRepository EventGridLogRepository
        {
            get
            {
                return _eventGridLogRepository ??
                       (_eventGridLogRepository = new EventGridLogRepository(_dbContext, _currentUser));
            }
        }

        private Repository<HistoryTracking> _historyTrackingRepository;

        public IRepository<HistoryTracking> HistoryTrackingRepository
        {
            get
            {
                return _historyTrackingRepository ?? (_historyTrackingRepository =
                           new Repository<HistoryTracking>(_dbContext, _currentUser));
            }
        }

        private Repository<HistoryTrackingValue> _historyTrackingValueRepository;

        public IRepository<HistoryTrackingValue> HistoryTrackingValueRepository
        {
            get
            {
                return _historyTrackingValueRepository ?? (_historyTrackingValueRepository =
                           new Repository<HistoryTrackingValue>(_dbContext, _currentUser));
            }
        }

        private Repository<SchedulerJob> _schedulerJobRepository;

        public IRepository<SchedulerJob> SchedulerJobRepository
        {
            get
            {
                return _schedulerJobRepository ??
                       (_schedulerJobRepository = new Repository<SchedulerJob>(_dbContext, _currentUser));
            }
        }

        private IRepository<UserTemplateUploadHistory> _userTemplateUploadHistoryRepository;

        public IRepository<UserTemplateUploadHistory> UserTemplateUploadHistoryRepository =>
            _userTemplateUploadHistoryRepository ?? (_userTemplateUploadHistoryRepository =
                new Repository<UserTemplateUploadHistory>(_dbContext, _currentUser));

        private IRepository<ImportTemplateUploadHistory> _importTemplateUploadHistoriesRepository;

        public IRepository<ImportTemplateUploadHistory> ImportTemplateUploadHistoriesRepository =>
            _importTemplateUploadHistoriesRepository ?? (_importTemplateUploadHistoriesRepository =
                new Repository<ImportTemplateUploadHistory>(_dbContext, _currentUser));
        private IRepository<Feedback> _feedbackRepository;
        public IRepository<Feedback> FeedbackRepository =>
            _feedbackRepository ?? (_feedbackRepository =
                new Repository<Feedback>(_dbContext, _currentUser));

        private IRepository<FiveStarRatingSubmission> _fiveStarRatingSubmissionRepository;
        public IRepository<FiveStarRatingSubmission> FiveStarRatingSubmissionRepository =>
            _fiveStarRatingSubmissionRepository ?? (_fiveStarRatingSubmissionRepository =
                new Repository<FiveStarRatingSubmission>(_dbContext, _currentUser));

        private IRepository<Captcha> _captchaRepository;
        public IRepository<Captcha> CaptchaRepository
        {
            get { return _captchaRepository ?? (_captchaRepository = Repository<Captcha>()); }
        }

        #region UAUC

        private IntegrationRepository<UAUCReport> _uAucReportRepository;

        public IIntegrationRepository<UAUCReport> UAUCReportRepository
        {
            get
            {
                return _uAucReportRepository ?? (_uAucReportRepository =
                           new IntegrationRepository<UAUCReport>(_dbContext, _currentUser));
            }
        }

        private IntegrationRepository<UAUCRunningNumber> _uAucRunningNumberRepository;

        public IIntegrationRepository<UAUCRunningNumber> UAUCRunningNumberRepository
        {
            get
            {
                return _uAucRunningNumberRepository ?? (_uAucRunningNumberRepository =
                           new IntegrationRepository<UAUCRunningNumber>(_dbContext, _currentUser));
            }
        }

        private IntegrationRepository<Finding> _findingRepository;

        public IIntegrationRepository<Finding> FindingRepository
        {
            get
            {
                return _findingRepository ??
                       (_findingRepository = new IntegrationRepository<Finding>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<RootCause> _rootCauseRepository;

        public IMdRepository<RootCause> RootCauseRepository
        {
            get
            {
                return _rootCauseRepository ??
                       (_rootCauseRepository = new MdRepository<RootCause>(_dbContext, _currentUser));
            }
        }

        private IntegrationRepository<ActionItem> _actionItemRepository;

        public IIntegrationRepository<ActionItem> ActionItemRepository
        {
            get
            {
                return _actionItemRepository ?? (_actionItemRepository =
                           new IntegrationRepository<ActionItem>(_dbContext, _currentUser));
            }
        }

        private IntegrationRepository<ActionItemOtherActionParty> _actionItemOtherActionPartyRepository;

        public IIntegrationRepository<ActionItemOtherActionParty> ActionItemOtherActionPartyRepository
        {
            get
            {
                return _actionItemOtherActionPartyRepository ?? (_actionItemOtherActionPartyRepository =
                           new IntegrationRepository<ActionItemOtherActionParty>(_dbContext, _currentUser));
            }
        }

        private Repository<ActionItemRecommendedLocation> _actionItemRecommendedLocationRepository;

        public IRepository<ActionItemRecommendedLocation> ActionItemRecommendedLocationRepository
        {
            get
            {
                return _actionItemRecommendedLocationRepository ?? (_actionItemRecommendedLocationRepository =
                           new Repository<ActionItemRecommendedLocation>(_dbContext, _currentUser));
            }
        }

        private Repository<NearMissReport> _nearMissReportRepository;

        public IRepository<NearMissReport> NearMissReportRepository
        {
            get
            {
                return _nearMissReportRepository ??
                       (_nearMissReportRepository = new Repository<NearMissReport>(_dbContext, _currentUser));
            }
        }

        private Repository<NearMissRootCauseCategory> _nearMissRootCauseCategoryRepository;

        public IRepository<NearMissRootCauseCategory> NearMissRootCauseCategoryRepository
        {
            get
            {
                return _nearMissRootCauseCategoryRepository ?? (_nearMissRootCauseCategoryRepository =
                           new Repository<NearMissRootCauseCategory>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCReportChecklist> _uaucReportChecklistRepository;

        public IRepository<UAUCReportChecklist> UAUCReportChecklistRepository
        {
            get
            {
                return _uaucReportChecklistRepository ?? (_uaucReportChecklistRepository =
                           new Repository<UAUCReportChecklist>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCReportActivity> _uaucReportActivityRepository;

        public IRepository<UAUCReportActivity> UAUCReportActivityRepository
        {
            get
            {
                return _uaucReportActivityRepository ?? (_uaucReportActivityRepository =
                           new Repository<UAUCReportActivity>(_dbContext, _currentUser));
            }
        }


        private Repository<UAUCReportOtherEndorser> _uaucReportOtherEndorserRepository;

        public IRepository<UAUCReportOtherEndorser> UAUCReportOtherEndorserRepository
        {
            get
            {
                return _uaucReportOtherEndorserRepository ?? (_uaucReportOtherEndorserRepository =
                           new Repository<UAUCReportOtherEndorser>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCReportOtherResumptionAuthority> _uaucReportOtherResumptionAuthorityRepository;

        public IRepository<UAUCReportOtherResumptionAuthority> UAUCReportOtherResumptionAuthorityRepository
        {
            get
            {
                return _uaucReportOtherResumptionAuthorityRepository ?? (_uaucReportOtherResumptionAuthorityRepository =
                           new Repository<UAUCReportOtherResumptionAuthority>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCReportOtherObserver> _uaucReportOtherObserverRepository;

        public IRepository<UAUCReportOtherObserver> UAUCReportOtherObserverRepository
        {
            get
            {
                return _uaucReportOtherObserverRepository ?? (_uaucReportOtherObserverRepository =
                           new Repository<UAUCReportOtherObserver>(_dbContext, _currentUser));
            }
        }

        private IntegrationRepository<ActionVerifier> _actionVerifierRepository;

        public IIntegrationRepository<ActionVerifier> ActionVerifierRepository
        {
            get
            {
                return _actionVerifierRepository ?? (_actionVerifierRepository =
                           new IntegrationRepository<ActionVerifier>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCNearRepeatEmail> _uaucNearRepeatEmail;

        public IRepository<UAUCNearRepeatEmail> UAUCNearRepeatEmailRepository
        {
            get
            {
                return _uaucNearRepeatEmail ?? (_uaucNearRepeatEmail =
                    new Repository<UAUCNearRepeatEmail>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCPotentialZetoEmail> _uaucPotentialZetoEmail;

        public IRepository<UAUCPotentialZetoEmail> UAUCPotentialZetoEmailRepository
        {
            get
            {
                return _uaucPotentialZetoEmail ?? (_uaucPotentialZetoEmail =
                    new Repository<UAUCPotentialZetoEmail>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCInvestigation> _uaucInvestigationRepository;

        public IRepository<UAUCInvestigation> UAUCInvestigationRepository
        {
            get
            {
                return _uaucInvestigationRepository ?? (_uaucInvestigationRepository =
                           new Repository<UAUCInvestigation>(_dbContext, _currentUser));
            }
        }

        private Repository<UAUCRootCauseCategory> _uaucRootCauseCategoryRepository;

        public IRepository<UAUCRootCauseCategory> UAUCRootCauseCategoryRepository
        {
            get
            {
                return _uaucRootCauseCategoryRepository ?? (_uaucRootCauseCategoryRepository =
                           new Repository<UAUCRootCauseCategory>(_dbContext, _currentUser));
            }
        }

        #endregion

        #region UAUC Insight

        private IRepository<UAUCAnalytic> _UAUCAnalyticRepository;

        public IRepository<UAUCAnalytic> UAUCAnalyticRepository
        {
            get
            {
                return _UAUCAnalyticRepository ??
                       (_UAUCAnalyticRepository = new Repository<UAUCAnalytic>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticPreprocessing> _UAUCAnalyticPreprocessingRepository;

        public IRepository<UAUCAnalyticPreprocessing> UAUCAnalyticPreprocessingRepository
        {
            get
            {
                return _UAUCAnalyticPreprocessingRepository ?? (_UAUCAnalyticPreprocessingRepository =
                           new Repository<UAUCAnalyticPreprocessing>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticZeto> _UAUCAnalyticZetoRepository;

        public IRepository<UAUCAnalyticZeto> UAUCAnalyticZetoRepository
        {
            get
            {
                return _UAUCAnalyticZetoRepository ?? (_UAUCAnalyticZetoRepository =
                           new Repository<UAUCAnalyticZeto>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCIncident> _UAUCIncidentRepository;

        public IRepository<UAUCIncident> UAUCIncidentRepository
        {
            get
            {
                return _UAUCIncidentRepository ??
                       (_UAUCIncidentRepository = new Repository<UAUCIncident>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticTS> _UAUCAnalyticTSRepository;
        public IRepository<UAUCAnalyticTS> UAUCAnalyticTSRepository
        {
            get
            {
                return _UAUCAnalyticTSRepository ?? (_UAUCAnalyticTSRepository = new Repository<UAUCAnalyticTS>(_dbContext, _currentUser));
            }
        }

        private IRepository<QualityCheckingCriteria> _qualityCheckingCriteriaRepository;
        public IRepository<QualityCheckingCriteria> QualityCheckingCriteriaRepository
        {
            get
            {
                return _qualityCheckingCriteriaRepository ?? (_qualityCheckingCriteriaRepository = new Repository<QualityCheckingCriteria>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticSafe> _UAUCAnalyticSafeRepository;
        public IRepository<UAUCAnalyticSafe> UAUCAnalyticSafeRepository
        {
            get
            {
                return _UAUCAnalyticSafeRepository ?? (_UAUCAnalyticSafeRepository = new Repository<UAUCAnalyticSafe>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticManhour> _UAUCAnalyticManhourRepository;
        public IRepository<UAUCAnalyticManhour> UAUCAnalyticManhourRepository
        {
            get
            {
                return _UAUCAnalyticManhourRepository ?? (_UAUCAnalyticManhourRepository = new Repository<UAUCAnalyticManhour>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCManhour> _UAUCManhourRepository;
        public IRepository<UAUCManhour> UAUCManhourRepository
        {
            get
            {
                return _UAUCManhourRepository ?? (_UAUCManhourRepository = new Repository<UAUCManhour>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticROC> _UAUCAnalyticROCRepository;
        public IRepository<UAUCAnalyticROC> UAUCAnalyticROCRepository
        {
            get
            {
                return _UAUCAnalyticROCRepository ?? (_UAUCAnalyticROCRepository = new Repository<UAUCAnalyticROC>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticRisk> _UAUCAnalyticRiskRepository;
        public IRepository<UAUCAnalyticRisk> UAUCAnalyticRiskRepository
        {
            get
            {
                return _UAUCAnalyticRiskRepository ?? (_UAUCAnalyticRiskRepository = new Repository<UAUCAnalyticRisk>(_dbContext, _currentUser));
            }
        }

        private IRepository<UAUCAnalyticSubcategory> _UAUCAnalyticSubcategoryRepository;
        public IRepository<UAUCAnalyticSubcategory> UAUCAnalyticSubcategoryRepository
        {
            get
            {
                return _UAUCAnalyticSubcategoryRepository ?? (_UAUCAnalyticSubcategoryRepository = new Repository<UAUCAnalyticSubcategory>(_dbContext, _currentUser));
            }
        }

        private ICoreRepository<SummaryHazard> _SummaryHazardRepository;
        public ICoreRepository<SummaryHazard> SummaryHazardRepository
        {
            get
            {
                return _SummaryHazardRepository ?? (_SummaryHazardRepository = new CoreRepository<SummaryHazard, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryHazardPotentialIncident> _SummaryHazardPotentialRepository;
        public ICoreRepository<SummaryHazardPotentialIncident> SummaryHazardPotentialRepository
        {
            get
            {
                return _SummaryHazardPotentialRepository ?? (_SummaryHazardPotentialRepository = new CoreRepository<SummaryHazardPotentialIncident, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryZeto> _SummaryZetoRepository;
        public ICoreRepository<SummaryZeto> SummaryZetoRepository
        {
            get
            {
                return _SummaryZetoRepository ?? (_SummaryZetoRepository = new CoreRepository<SummaryZeto, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryZetoPotentialIncident> _SummaryZetoPotentialIncidentRepository;
        public ICoreRepository<SummaryZetoPotentialIncident> SummaryZetoPotentialIncidentRepository
        {
            get
            {
                return _SummaryZetoPotentialIncidentRepository ?? (_SummaryZetoPotentialIncidentRepository = new CoreRepository<SummaryZetoPotentialIncident, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryNearRepeat> _SummaryNearRepeatRepository;
        public ICoreRepository<SummaryNearRepeat> SummaryNearRepeatRepository
        {
            get
            {
                return _SummaryNearRepeatRepository ?? (_SummaryNearRepeatRepository = new CoreRepository<SummaryNearRepeat, PetronasDbContext>(_dbContext));
            }
        }


        private IRepository<PotentialSubCategory> _PotentialSubCategoryRepository;
        public IRepository<PotentialSubCategory> PotentialSubCategoryRepository
        {
            get
            {
                return _PotentialSubCategoryRepository ?? (_PotentialSubCategoryRepository = new Repository<PotentialSubCategory>(_dbContext, _currentUser));
            }
        }

        //private ICoreRepository<SummaryNearRepeatPotentialIncident> _SummaryNearRepeatPotentialIncidentRepository;
        //public ICoreRepository<SummaryNearRepeatPotentialIncident> SummaryNearRepeatPotentialIncidentRepository
        //{
        //    get
        //    {
        //        return _SummaryNearRepeatPotentialIncidentRepository ?? (_SummaryNearRepeatPotentialIncidentRepository = new CoreRepository<SummaryNearRepeatPotentialIncident, PetronasDbContext>(_dbContext));
        //    }
        //}

        //private ICoreRepository<SummaryNearRepeatParentChecklist> _SummaryNearRepeatParentChecklistRepository;
        //public ICoreRepository<SummaryNearRepeatParentChecklist> SummaryNearRepeatParentChecklistRepository
        //{
        //    get
        //    {
        //        return _SummaryNearRepeatParentChecklistRepository ?? (_SummaryNearRepeatParentChecklistRepository = new CoreRepository<SummaryNearRepeatParentChecklist, PetronasDbContext>(_dbContext));
        //    }
        //}

        //private ICoreRepository<SummaryNearRepeatObservation> _SummaryNearRepeatObservationRepository;
        //public ICoreRepository<SummaryNearRepeatObservation> SummaryNearRepeatObservationRepository
        //{
        //    get
        //    {
        //        return _SummaryNearRepeatObservationRepository ?? (_SummaryNearRepeatObservationRepository = new CoreRepository<SummaryNearRepeatObservation, PetronasDbContext>(_dbContext));
        //    }
        //}

        private ICoreRepository<SummaryNearRepeatDetails> _SummaryNearRepeatDetailsRepository;
        public ICoreRepository<SummaryNearRepeatDetails> SummaryNearRepeatDetailsRepository
        {
            get
            {
                return _SummaryNearRepeatDetailsRepository ?? (_SummaryNearRepeatDetailsRepository = new CoreRepository<SummaryNearRepeatDetails, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryNearRepeatParentChecklistDetails> _SummaryNearRepeatParentChecklistDetailsRepository;
        public ICoreRepository<SummaryNearRepeatParentChecklistDetails> SummaryNearRepeatParentChecklistDetailsRepository
        {
            get
            {
                return _SummaryNearRepeatParentChecklistDetailsRepository ?? (_SummaryNearRepeatParentChecklistDetailsRepository = new CoreRepository<SummaryNearRepeatParentChecklistDetails, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryPotentialIncidentCategory> _SummaryPotentialIncidentCategoriesRepository;
        public ICoreRepository<SummaryPotentialIncidentCategory> SummaryPotentialIncidentCategoriesRepository
        {
            get
            {
                return _SummaryPotentialIncidentCategoriesRepository ?? (_SummaryPotentialIncidentCategoriesRepository = new CoreRepository<SummaryPotentialIncidentCategory, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryHazardCategory> _SummaryHazardCategoriesRepository;
        public ICoreRepository<SummaryHazardCategory> SummaryHazardCategoriesRepository
        {
            get
            {
                return _SummaryHazardCategoriesRepository ?? (_SummaryHazardCategoriesRepository = new CoreRepository<SummaryHazardCategory, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryZetoCategory> _SummaryZetoCategoriesRepository;
        public ICoreRepository<SummaryZetoCategory> SummaryZetoCategoriesRepository
        {
            get
            {
                return _SummaryZetoCategoriesRepository ?? (_SummaryZetoCategoriesRepository = new CoreRepository<SummaryZetoCategory, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryManhour> _SummaryManhourRepository;
        public ICoreRepository<SummaryManhour> SummaryManhourRepository
        {
            get
            {
                return _SummaryManhourRepository ?? (_SummaryManhourRepository = new CoreRepository<SummaryManhour, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryHazardPotentialIncidentSubcategory> _SummaryHazardPotentialIncidentSubcategoryRepository;
        public ICoreRepository<SummaryHazardPotentialIncidentSubcategory> SummaryHazardPotentialIncidentSubcategoryRepository
        {
            get
            {
                return _SummaryHazardPotentialIncidentSubcategoryRepository ?? (_SummaryHazardPotentialIncidentSubcategoryRepository = new CoreRepository<SummaryHazardPotentialIncidentSubcategory, PetronasDbContext>(_dbContext));
            }
        }

        private IRepository<Favorite> _FavoriteRepository;
        public IRepository<Favorite> FavoriteRepository
        {
            get
            {
                return _FavoriteRepository ?? (_FavoriteRepository = new Repository<Favorite>(_dbContext, _currentUser));
            }
        }

        private ICoreRepository<SummaryHazardExtension> _SummaryHazardExtensionRepository;
        public ICoreRepository<SummaryHazardExtension> SummaryHazardExtensionRepository
        {
            get
            {
                return _SummaryHazardExtensionRepository ?? (_SummaryHazardExtensionRepository = new CoreRepository<SummaryHazardExtension, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryHazardCategoryExtension> _SummaryHazardCategoryExtensionRepository;
        public ICoreRepository<SummaryHazardCategoryExtension> SummaryHazardCategoryExtensionRepository
        {
            get
            {
                return _SummaryHazardCategoryExtensionRepository ?? (_SummaryHazardCategoryExtensionRepository = new CoreRepository<SummaryHazardCategoryExtension, PetronasDbContext>(_dbContext));
            }
        }

        private ICoreRepository<SummaryHazardPotentialIncidentExtension> _SummaryHazardPotentialIncidentExtensionRepository;
        public ICoreRepository<SummaryHazardPotentialIncidentExtension> SummaryHazardPotentialIncidentExtensionRepository
        {
            get
            {
                return _SummaryHazardPotentialIncidentExtensionRepository ?? (_SummaryHazardPotentialIncidentExtensionRepository = new CoreRepository<SummaryHazardPotentialIncidentExtension, PetronasDbContext>(_dbContext));
            }
        }

        private IRepository<UAUCAnalyticPotentialIncident> _uaucAnalyticPotentialIncidentRepository;

        public IRepository<UAUCAnalyticPotentialIncident> UAUCAnalyticPotentialIncidentRepository
        {
            get
            {
                return _uaucAnalyticPotentialIncidentRepository ??
                       (_uaucAnalyticPotentialIncidentRepository = new Repository<UAUCAnalyticPotentialIncident>(_dbContext, _currentUser));
            }
        }


        #endregion

        #region Master Data

        private IMdRepository<Enumeration> _enumerationRepository;

        public IMdRepository<Enumeration> EnumerationRepository
        {
            get
            {
                return _enumerationRepository ??
                       (_enumerationRepository = new MdRepository<Enumeration>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<EnumerationItem> _enumerationItemRepository;

        public IMdRepository<EnumerationItem> EnumerationItemRepository
        {
            get
            {
                return _enumerationItemRepository ?? (_enumerationItemRepository =
                           new MdRepository<EnumerationItem>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<Country> _countryRepository;

        public IMdRepository<Country> CountryRepository
        {
            get
            {
                return _countryRepository ?? (_countryRepository =
                           new MdRepository<Country>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDEnterprise> _mdEnterpriseRepository;

        public IMdRepository<MDEnterprise> MDEnterpriseRepository
        {
            get
            {
                return _mdEnterpriseRepository ??
                       (_mdEnterpriseRepository = new MdRepository<MDEnterprise>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDEnterpriseUserMapping> _mdEnterpriseUserMappingRepository;

        public IMdRepository<MDEnterpriseUserMapping> MDEnterpriseUserMappingRepository
        {
            get
            {
                return _mdEnterpriseUserMappingRepository ?? (_mdEnterpriseUserMappingRepository =
                           new MdRepository<MDEnterpriseUserMapping>(_dbContext, _currentUser));
            }
        }

        private IMdIntegrationRepository<MDLocation> _mdLocationRepository;

        public IMdIntegrationRepository<MDLocation> MDLocationRepository
        {
            get
            {
                return _mdLocationRepository ?? (_mdLocationRepository =
                           new MdIntegrationRepository<MDLocation>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDRoleGroupProperty> _mdRoleGroupPropertyRepository;

        public IMdRepository<MDRoleGroupProperty> MDRoleGroupPropertyRepository
        {
            get
            {
                return _mdRoleGroupPropertyRepository ?? (_mdRoleGroupPropertyRepository =
                           new MdRepository<MDRoleGroupProperty>(_dbContext, _currentUser));
            }
        }

        private IMdIntegrationRepository<RoleGroupPropertyUserMapping> _roleGroupPropertyUserMappingRepository;

        public IMdIntegrationRepository<RoleGroupPropertyUserMapping> RoleGroupPropertyUserMappingRepository
        {
            get
            {
                return _roleGroupPropertyUserMappingRepository ?? (_roleGroupPropertyUserMappingRepository =
                           new MdIntegrationRepository<RoleGroupPropertyUserMapping>
                               (_dbContext, _currentUser));
            }
        }



        private IMdIntegrationRepository<Priority> _priorityRepository;

        public IMdIntegrationRepository<Priority> PriorityRepository
        {
            get
            {
                return _priorityRepository ??
                       (_priorityRepository = new MdIntegrationRepository<Priority>(_dbContext, _currentUser));
            }
        }

        private IMdIntegrationRepository<MDFindingCategory> _findingCategoryRepository;

        public IMdIntegrationRepository<MDFindingCategory> MDFindingCategoryRepository =>
            _findingCategoryRepository ?? (_findingCategoryRepository =
                new MdIntegrationRepository<MDFindingCategory>(_dbContext, _currentUser));

        private IMdIntegrationRepository<MDSWACategory> _swaCategoryRepository;

        public IMdIntegrationRepository<MDSWACategory> MDSWACategoryRepository =>
            _swaCategoryRepository ?? (_swaCategoryRepository =
                new MdIntegrationRepository<MDSWACategory>(_dbContext, _currentUser));

        private IMdIntegrationRepository<MDCheckList> _mdCheckListRepository;

        public IMdIntegrationRepository<MDCheckList> MDCheckListRepository
        {
            get
            {
                return _mdCheckListRepository ?? (_mdCheckListRepository =
                           new MdIntegrationRepository<MDCheckList>(_dbContext, _currentUser));
            }
        }


        private IMdIntegrationRepository<MDActivity> _mdActivityRepository;

        public IMdIntegrationRepository<MDActivity> MDActivityRepository
        {
            get
            {
                return _mdActivityRepository ?? (_mdActivityRepository =
                           new MdIntegrationRepository<MDActivity>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDMobileVersion> _mdMobileVersionRepository;


        public IMdRepository<MDMobileVersion> MDMobileVersionRepository
        {
            get
            {
                return _mdMobileVersionRepository ??
                    (_mdMobileVersionRepository = new MdRepository<MDMobileVersion>(_dbContext, _currentUser));
            }
        }

        private IMdIntegrationRepository<MDCheckListEnterpriseMapping> _mdCheckListEnterpriseMappingRepository;
        public IMdIntegrationRepository<MDCheckListEnterpriseMapping> MDCheckListEnterpriseMapping
        {
            get
            {
                return _mdCheckListEnterpriseMappingRepository ?? (_mdCheckListEnterpriseMappingRepository = new MdIntegrationRepository<MDCheckListEnterpriseMapping>(_dbContext, _currentUser));
            }
        }


        private IMdIntegrationRepository<MDLocationType> _mdLocationTypeRepository;

        public IMdIntegrationRepository<MDLocationType> MDLocationTypeRepository
        {
            get
            {
                return _mdLocationTypeRepository ?? (_mdLocationTypeRepository =
                           new MdIntegrationRepository<MDLocationType>(_dbContext, _currentUser));
            }
        }

        public IMdRepository<MDAccessRight> MDAccessRightRepository
        {
            get
            {
                return _mdAccessRightRepository ??
                       (_mdAccessRightRepository = new MdRepository<MDAccessRight>(_dbContext, _currentUser));
            }
        }

        public IMdRepository<RoleAccessRightMapping> RoleAccessRightMappingRepository
        {
            get
            {
                return _roleAccessRightMappingRepository ??
                       (_roleAccessRightMappingRepository = new MdRepository<RoleAccessRightMapping>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDEmailSetting> _mdEmailSettingReporitory;

        public IMdRepository<MDEmailSetting> MdEmailSettingRepository
        {
            get
            {
                return _mdEmailSettingReporitory ?? (_mdEmailSettingReporitory =
                           new MdRepository<MDEmailSetting>(_dbContext, _currentUser));
            }
        }

        private IMdIntegrationRepository<MDOrganization> _mdOrganizationRepository;

        public IMdIntegrationRepository<MDOrganization> MDOrganizationRepository
        {
            get
            {
                return _mdOrganizationRepository ?? (_mdOrganizationRepository =
                           new MdIntegrationRepository<MDOrganization>(_dbContext, _currentUser));
            }
        }

        private IRepository<AnalyticTooltip> _analyticTooltipRepository;

        public IRepository<AnalyticTooltip> AnalyticTooltipRepository
        {
            get { return _analyticTooltipRepository ?? (_analyticTooltipRepository = Repository<AnalyticTooltip>()); }
        }

        private IRepository<MDLocationMarsMapping> _mdLocationMarsMappingRepository;

        public IRepository<MDLocationMarsMapping> MDLocationMarsMappingRepository
        {
            get { return _mdLocationMarsMappingRepository ?? (_mdLocationMarsMappingRepository = Repository<MDLocationMarsMapping>()); }
        }

        private IRepository<UserSetting> _userSettingRepository;
        public IRepository<UserSetting> UserSettingRepository =>
            _userSettingRepository ?? (_userSettingRepository =
                new Repository<UserSetting>(_dbContext, _currentUser));

        private IMdRepository<MDCompulsorySetting> _mdCompulsorySettingRepository;

        public IMdRepository<MDCompulsorySetting> MDCompulsorySettingRepository
        {
            get
            {
                return _mdCompulsorySettingRepository ?? (_mdCompulsorySettingRepository =
                           new MdRepository<MDCompulsorySetting>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDKeyword> _mdKeywordRepository;

        public IMdRepository<MDKeyword> MDKeywordRepository
        {
            get
            {
                return _mdKeywordRepository ?? (_mdKeywordRepository =
                           new MdRepository<MDKeyword>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDKeywordMapping> _mdKeywordMappingRepository;

        public IMdRepository<MDKeywordMapping> MDKeywordMappingRepository
        {
            get
            {
                return _mdKeywordMappingRepository ?? (_mdKeywordMappingRepository =
                           new MdRepository<MDKeywordMapping>(_dbContext, _currentUser));
            }
        }

        private IMdRepository<MDTypeOfEmergencyResponse> _mdTypeOfEmergencyResponseRepository;

        public IMdRepository<MDTypeOfEmergencyResponse> MDTypeOfEmergencyResponseRepository
        {
            get
            {
                return _mdTypeOfEmergencyResponseRepository ?? (_mdTypeOfEmergencyResponseRepository =
                           new MdRepository<MDTypeOfEmergencyResponse>(_dbContext, _currentUser));
            }
        }

        private IRepository<LogRequest> _logRequestRepository;

        public IRepository<LogRequest> LogRequestRepository => _logRequestRepository ?? (_logRequestRepository = Repository<LogRequest>());


        private IMdRepository<MDFiveStarRating> _mdFiveStarRatingRepository;

        public IMdRepository<MDFiveStarRating> MDFiveStarRatingRepository
        {
            get
            {
                return _mdFiveStarRatingRepository ?? (_mdFiveStarRatingRepository =
                           new MdRepository<MDFiveStarRating>(_dbContext, _currentUser));
            }
        }


        private IMdRepository<MDFiveStarTenant> _mdFiveStarTenantRepository;

        public IMdRepository<MDFiveStarTenant> MDFiveStarTenantRepository
        {
            get
            {
                return _mdFiveStarTenantRepository ?? (_mdFiveStarTenantRepository =
                           new MdRepository<MDFiveStarTenant>(_dbContext, _currentUser));
            }
        }
        #endregion

        #region Oracle
        private IOrgaRepository<OracleCompany> _oracleCompanyRepository;
        public IOrgaRepository<OracleCompany> OracleCompanyRepository
        {
            get
            {
                return _oracleCompanyRepository ?? (_oracleCompanyRepository = new OrgaRepository<OracleCompany>(_dbContext));
            }
        }

        private IOrgaRepository<OracleOrganizationUnit> _oracleOrganizationUnitRepository;
        public IOrgaRepository<OracleOrganizationUnit> OracleOrganizationUnitRepository
        {
            get
            {
                return _oracleOrganizationUnitRepository ?? (_oracleOrganizationUnitRepository = new OrgaRepository<OracleOrganizationUnit>(_dbContext));
            }
        }

        private IOrgaRepository<OracleEmployeeBasic> _oracleEmployeeBasicRepository;
        public IOrgaRepository<OracleEmployeeBasic> OracleEmployeeBasicRepository
        {
            get
            {
                return _oracleEmployeeBasicRepository ?? (_oracleEmployeeBasicRepository = new OrgaRepository<OracleEmployeeBasic>(_dbContext));
            }
        }

        private IRepository<MDQrCode> _qrCodeRepository;
        public IRepository<MDQrCode> QrCodeRepository
        {
            get { return _qrCodeRepository ?? (_qrCodeRepository = Repository<MDQrCode>()); }
        }

        private IRepository<UserDepartmentMapping> _userDepartmentMappingRepository;
        public IRepository<UserDepartmentMapping> UserDepartmentMappingRepository
        {
            get { return _userDepartmentMappingRepository ?? (_userDepartmentMappingRepository = Repository<UserDepartmentMapping>()); }
        }
        #endregion

        #region Methods
        public int SaveChanges()
        {
            try
            {
                SaveChangesDetail();
                return _dbContext.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                throw new FormattedDbEntityValidationException(e);
            }
        }

        public int SaveChangesWithoutDetail()
        {
            try
            {
                //SaveChangesDetail();
                return _dbContext.SaveChangesWithoutDetail();
            }
            catch (DbEntityValidationException e)
            {
                throw new FormattedDbEntityValidationException(e);
            }
        }

        public Task<int> SaveChangesAsync()
        {
            try
            {
                SaveChangesDetail();
                return _dbContext.SaveChangesAsync();
            }
            catch (DbEntityValidationException e)
            {
                throw new FormattedDbEntityValidationException(e);
            }
        }

        private void SaveChangesDetail()
        {
            var principal = ClaimsPrincipal.Current;
            var claims = principal.Claims;
            Guid userId;

            var userIdString = claims.Where(s => s.Type == ClaimTypes.NameIdentifier).Select(c => c.Value).SingleOrDefault();
            if (!string.IsNullOrEmpty(userIdString))
            {
                Guid.TryParse(userIdString, out userId);
            }
            else
            {
                if (_currentUser != null && _currentUser.UserId != Guid.Empty)
                    userId = _currentUser.UserId;
                else
                    userId = new UserIdentityForBackgroundJob().UserId;
            }


            var entries = _dbContext.ChangeTracker.Entries();
            foreach (var e in entries)
            {
                if (e.Entity is IEntityBase)
                {
                    var entity = (IEntityBase)e.Entity;
                    switch (e.State)
                    {
                        case EntityState.Added:
                            entity.InsertedById = entity.InsertedById != Guid.Empty ? entity.InsertedById : userId;
                            entity.InsertedAt = entity.InsertedAt != DateTime.MinValue ? entity.InsertedAt : DateTime.Now;
                            entity.UpdatedById = entity.UpdatedById != Guid.Empty ? entity.UpdatedById : userId;
                            entity.UpdatedAt = entity.UpdatedAt != DateTime.MinValue ? entity.UpdatedAt : DateTime.Now;
                            break;
                        case EntityState.Modified:
                            entity.UpdatedById = entity.UpdatedById != Guid.Empty ? entity.UpdatedById : userId;
                            entity.UpdatedAt = entity.UpdatedAt != DateTime.MinValue ? entity.UpdatedAt : DateTime.Now;
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Sets the detech changes.
        /// </summary>
        /// <param name="value">if set to <c>true</c> [value].</param>
        public void SetDetachChanges(bool value)
        {
            _dbContext.Configuration.AutoDetectChangesEnabled = value;
        }

        public IRepository<T> Repository<T>() where T : EntityBase, IEntityBase
        {
            return new Repository<T>(_dbContext, _currentUser);
        }

        public void Dispose()
        {
            this._dbContext.Dispose();
        }

        public List<TA> SqlQuery<TA>(string command) where TA : class
        {
            return _dbContext.Database.SqlQuery<TA>(command).ToList();
        }

        public List<TA> SqlQuery<TA>(string command, params object[] parameters) where TA : class
        {
            return _dbContext.Database.SqlQuery<TA>(command, parameters).ToList();
        }

        public async Task<int> ExecuteSqlCommandAsync(string command)
        {
            return await _dbContext.Database.ExecuteSqlCommandAsync(command);
        }

        public void EnableFilter()
        {
            _dbContext.EnableFilter(Constant.EntityFrameworkConfiguration.FilterIsDelete);
        }
        #endregion
    }
}
