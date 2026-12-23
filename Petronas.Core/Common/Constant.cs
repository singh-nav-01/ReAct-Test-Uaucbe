using System;

namespace Petronas.Core.Common
{
    public struct Constant
    {
        public const string StatusActive = "StatusActive"; //For Orga Record Status
        public const string DateTimeFormat = @"dd/MM/yyyy hh:mm:ss tt";
        public const string DateFormat = @"dd/MM/yyyy";
        public const string DateFormatExcel = @"MM/dd/yyyy";
        public const string DateFormatDdMmmYyyy = "dd MMM yyyy";
        public const string DateFormatDdMmmmYyyy = "dd MMMM yyyy";
        public const string DateFormatDdMmYyyy = "dd/MM/yyyy";
        public const string DdMmYyyy = "dd MMM yyyy h:mm tt";
        public const string TimeFormat = @"hh:mm:ss tt";
        public const int NotFound = -1;
        public const string STATUS_ALL = "All";
        public const string STATUS_ACTIVE = "Active";
        public const string STATUS_INACTIVE = "Inactive";
        public const string ErrorFromServer = "ErrorFromServer: ";
        public const string PleaseSelect = "--Please select--";
        public const string DefaultCredentialSource = "SEARAH";
        public const string HashSecret = "__REPLACE_ME__";
        public const string DefaultPassword = "__REPLACE_ME__";
        public const string DefaultPin = "123456";
        public const string ModuleName = "UAUC";
        public const string DefaultColor = "#00A19C";
        public const string DefaultMiscColor = "#0075BE";
        public const string TimeEndDate = "11:59:00 PM";

        public const string PassWordPetronasAD = "__REPLACE_ME__";

        public const string ErrorLogin =
            "You do not have a registered account. Please contact (ict.servicedesk@petronas.com)";

        public const string ErrorLoginMissingRole =
            "Access denied: Your account lacks the necessary role to access this resource. Please contact your administrator to ensure your account has the required permissions.";

        public const string ErrorLoginDeletedUser =
            "Access denied: Your profile has been deleted. Please contact the administrator for assistance.";

        public const string ErrorLoginInactiveUser =
            "Access denied: Your account is inactive. Please contact the administrator for assistance.";

        public const string ErrorLoginInvalid =
            "Invalid username or password";

        public const string UAUCErrorMessage = "System is Unable to retrieve information from UAUC system. \nPlease try again later or contact system support team for assistance";
        public const string UHSEStopMessage = "An error has occured when trying to submit record to server. Please try again later";

        public struct SchedulerConfiguration
        {
            public const string ServiceName = "ServiceName";
            public const string ServiceDisplayName = "ServiceDisplayName";
            public const string ServiceDescription = "ServiceDescription";
            public const string IsWriteLog = "IsWriteLog";
            public const string LogPath = "LogPath";
            public const string EventLog = "EventLog";

            public const string WebApiRootUrl = "WebApiRootUrl";
            public const string MaxThreads = "MaxThreads";
            public const string SchedulerKey = "SchedulerKey";
        }

        public enum EventGridEventType
        {
            WorkflowTaskViewAdd,
            WorkflowTaskViewUpdate,
            WorkflowTaskViewRemove,
            EnterpriseUpdate
        }

        public struct EnumerationName
        {
            public const string EnterpriseType = "Enterprise Type";
            public const string OrganizationTree = "Organization Tree";
        }

        public struct MDEmailSetting
        {
            public const string Hour = "Hour";
            public const string HourPeriod = "HourPeriod";
        }

        public struct Configuration
        {
            // App ID for Authenticate and generate Token
            public const string ClientId = "clientId";
            public const string ApplicationName = "ApplicationName";

            // Common Config
            public const string DisableSwagger = "DisableSwagger";
            public const string DisableHangfire = "DisableHangfire";
            public const string IsTestingEnv = "IsTestingEnv";
            public const string ElmahIsLogBodyRequest = "Elmah.IsLogBodyRequest";
            public const string CorsAllowedOrigins = "cors:AllowedOrigins";
            public const string ApiUrl = "ApiUrl";
            public const string CLIENT_URL = "ClientUrl";
            public const string SearchEnterprisePDT = "SearchEnterprisePDT";
            public const string EventGridAccessKey = "__REPLACE_ME__";
            public const string EnterpriseIntegrationAccessKey = "__REPLACE_ME__";
            public const string MigrateDatabaseToLatestVersion = "MigrateDatabaseToLatestVersion";
            public const string KLCCUHId = "KLCCUHId";

            // SSO Service
            public const string SSOApiBaseUrl = "SSOApiBaseUrl";
            public const string ApplicationId = "ApplicationId";

            public const string MockPassword = "__REPLACE_ME__";
            public const string SSOLogout = "SSOLogout";
            public const string SSOWebAuthLogin = "SSOWebAuthLogin";
            public const string LdapPathPetronas = "LdapPathPetronas";
            public const string LdapPathKLCC = "LdapPathKLCC";
            public const string LdapUsername = "LdapUsername";
            public const string LdapPassword = "__REPLACE_ME__";

            public const string MyHsseURL = "MyHSSEUrl";
            public const string MyHsseRoute = "MyHSSERoute";

            // SMTP
            public const string Domain = "Domain";
            public const string SMTPServer = "SMTPServer";
            public const string SMTPUser = "SMTPUser";
            public const string SMTPPassword = "__REPLACE_ME__";
            public const string SMTPPort = "SMTPPort";
            public const string SMTPEnableSSL = "SMTPEnableSSL";
            public const string EmailFrom = "OR2E@petronas.com.my";
            public const string SkipSendingEmail = "SkipSendingEmail";
            public const string IsSendMail = "IsSendMail";
            public const string IM_URL = "IM_URL";
            public const string DefaultSourceOfUserSearch = "DefaultSourceOfUserSearch";
            public static string SenderEmail = "SenderEmail";
            public static string EmailSenderServiceName = "ServiceName";
            public static string EmailSenderServiceDisplayName = "ServiceDisplayName";
            public static string EmailSenderServiceDescription = "ServiceDescription";

            // Integration
            public const string HseRootUrl = "HseRootUrl";
            public const string IMRootUrl = "IMRootUrl";
            public const string IMRootApiUrl = "IMRootApiUrl";
            public const string MarsRootUrl = "MarsRootUrl";
            public const string EDHRootUrl = "EDHRootUrl";
            public const string EDHSubscriptionKey = "EDHSubscriptionKey";
            public const string ImAccessKey = "__REPLACE_ME__";

            // EDH Autehntication
            public const string EDHTokenUrl = "EDHTokenUrl";
            public const string EDHTenantId = "EDHTenantId";
            public const string EDHClientId = "EDHClientId";
            public const string EDHScope = "EDHScope";
            public const string EDHClientSecret = "__REPLACE_ME__";

            // User import template.
            public const string UserImportTemplatePath = "userImportTemplatePath";
            public const string LocationStructureTemplatePath = "locationStructureImportTemplatePath";
            public const string ChecklistTemplatePath = "checklistTemplatePath";

            public const string ShowHangfire = "ShowHangfire";

            public const string EnterpriseTenantCare = "EnterpriseTenantCare";
            public const string AdminPassword = "__REPLACE_ME__";
            public const string UsersExportFilePath = "usersExportFilePath";
            public const string UAUCReportWithChecklistTemplatePath = "uaucReportWithChecklistTemplatePath";
            public const string NearRepeatsAndDuplicateTemplatePath = "nearRepeatsAndDuplicateTemplatePath";
            public const string PotentialZetoViolationsTemplatePath = "potentialZetoViolationsTemplatePath";
            public const string SapuraEnergyImportPath = "sapuraEnergyImportPath";
            public const string VelestoImportPath = "velestoImportPath";

            //Configuration for ORGA
            public static string ORGACredentialUserName = "ORGACredentialUserName";
            public static string ORGACredentialPassword = "__REPLACE_ME__";
            public static string ORGAUrl = "ORGAUrl";

            public struct EvenGridSetting
            {
                public const string EventGridTopicEndpoint = "EventGridTopicEndpoint";
                public const string EventGridTopicKey = "__REPLACE_ME__";
                public const string EventGridIsIntegrated = "EventGridIsIntegrated";
            }
        }

        public struct EventGridPublishWebJobConstant
        {
            public const string LogPath = "LogPath";
            public const string IsWriteLog = "IsWriteLog";
            public const string NoOfTask = "NoOfTask";
        }

        public struct Global
        {
            public const int DefaultPageSize = 5;
            public const string AttachmentsFolderPath = "Attachments";
            public const string AccessToken = "AccessToken";
            public const string RequestWithSingleParameter = "Request : {0}";
            public const string ResponseWithSingleParameter = "Response : {0}";
            public const string MediaTypeJson = "application/json";
            public const string ImageApiPath = "application/json";
        }

        public struct TaskStatus
        {
            public const string Open = "Open";
            public const string InProgress = "In Progress";
            public const string Completed = "Completed";
        }

        public struct UserClaimType
        {
            public const string UserId = "userId";
            public const string Domain = "domain";
            public const string UserName = "userName";
            public const string FullUserName = "fullUserName";
            public const string Email = "email";
            public const string FirstName = "firstName";
            public const string LastName = "lastName";
            public const string DisplayName = "displayName";
            public const string LastLoginDate = "lastLoginDate";
            public const string UserRoles = "userRoles";
            public const string ListUserRoles = "listUserRoles";
            public const string ListUserRoleIds = "listUserRoleIds";
            public const string Sub = "sub";
            public const string ClientId = "clientId";
            public const string UserInformation = "userInformation";
            public const string CredentialSourceId = "credentialSourceId";
            public const string ThumbnailPhoto = "thumbnailPhoto";
        }

        public struct UAUCSchedulerJobStatus
        {
            public const string Init = "Init";
            public const string InProgress = "InProgress";
            public const string Failed = "Failed";
            public const string Completed = "Completed";
            public const string Error = "Error";
        }

        public enum TaskType
        {
            All,
            Overdue,
            Pending,
        }

        public struct UserId
        {
            public static Guid SystemAdmin = Guid.Empty;
        }

        public struct UserName
        {
            public const string SystemAdmin = "SystemAdmin";
        }

        public struct UserRole
        {
            public const string SystemAdministrator = "SystemAdministrator";
            public const string BUAdministrator = "BU Administrator";
            public const string OPUAdministrator = "OPU Administrator";
            //public const string PMRAdministrator = "PMR Administrator";
            //public const string FacilityFocalPerson = "Facility Focal Person";
            //public const string HSEFacilityFocalPerson = "HSE Facility Focal Person";
            //public const string HSE_RCD_Endorser = "HSE RCD Endorser";
            //public const string PSMFacilityFocalPerson = "PSM Facility Focal Person";
            //public const string PSM_RCD_Endorser = "PSM RCD Endorser";
            //public const string RCDApprover = "RCD Approver";
            //public const string RCDFocalPerson = "RCD Focal Person";
            //public const string UpstreamApprover = "Upstream Approver";
            //public const string UpstreamVerifier = "Upstream Verifier";
            //public const string ReassignmentApprover = "Reassignment Approver";
            //public const string Viewer = "Viewer";

            //public const string Employee = "Employee";
            //public const string ErgonomicsFocalPerson = "Ergonomics Focal Person";
            //public const string SelfAssessmentApprover = "Self Assessment Approver";
            //public const string ActionParty = "Action Party";
            //public const string ActionVerifier = "Action Verifier";
            //public const string DueDateExtensionApprover = "Due Date Extension Approver";
            //public const string IHFocalPerson = "IH Focal Person";
            //public const string AssessmentTeamMember = "Assessment Team Member";
            //public const string OHD = "OHD";
            //public const string IHHead = "IH Head";
            //public const string OHHead = "OH Head";
            //public const string Doctors = "Doctors";
            //public const string UAUCEndorser = "Endorser";
            //public const string UAUCAdministrator = "Administrator";
            //public const string UAUCReporter = "Reporter";
            //public const string UAUCActionParty = "Action Party";
            //public const string UAUCActionVerifier = "Action Verifier";
            //public const string UAUCHSEManager = "HSE Manager";
            //public const string UAUCHSEExecutive = "HSE Executive";
            //public const string UAUCViewer = "Viewer";
            //public const string UAUCOtherActionParty = "Other Action Party";
            //public const string OPUFocalPerson = "OPU Focal Person";

            public const string UAUCActionParty = "UAUC Action Party";
            public const string UAUCActionVerifier = "UAUC Action Verifier";
            public const string UAUCAdministrator = "UAUC Administrator";
            public const string UAUCDueDateExtensionApprover = "UAUC Due Date Extension Approver";
            public const string UAUCMobileAdministrator = "UAUC Mobile Administrator";
            public const string UAUCEndorser = "UAUC Endorser";
            public const string UAUCHSEManager = "UAUC HSE Manager";
            public const string UAUCOtherActionParty = "UAUC Other Action Party";
            public const string UAUCReassignmentApprover = "UAUC Reassignment Approver";
            public const string UAUCReporter = "UAUC Reporter";
            public const string UAUCViewer = "UAUC Viewer";
            public const string TenantAdministrator = "TenantAdministrator";
            public const string UAUCVendor = "UAUC Vendor";

            // UAUC Insight
            public const string PetronasDashboardViewer = "Petronas Dashboard Viewer";
            public const string BusinessUnitDashboardViewer = "Business Unit Dashboad Viewer";
            public const string OPUDashboardViewer = "OPU Dashboard Viewer";

            public const string UAUCResumptionAuthority = "UAUC Resumption Authority";
            public const string GhseFocal = "GHSE Focal";
        }

        public struct EntityFrameworkConfiguration
        {
            public const string FilterIsDelete = "IsDeleted";
        }

        public struct SchedulerStatus
        {
            public const string Init = "Init";
            public const string InProgress = "InProgress";
            public const string Failed = "Failed";
            public const string Completed = "Completed";
            public const string Retry = "Retry";
            public const string Canceled = "Canceled";
        }

        public struct SchedulerType
        {
            public const string OneTime = "OneTime";
            public const string Daily = "Daily";
            public const string Weekly = "Weekly";
            public const string Monthly = "Monthly";
            public const string Hourly = "Hourly";
        }

        public struct SchedulerJobConstants
        {
            public const string SchedulerKey = "SchedulerKey";
            public const string SchedulerUserId = "SchedulerUserId";
            public const string SchedulerUserName = "SchedulerUserName";
            public const string SchedulerTenantName = "SchedulerTenantName";
            public const string SchedulerTenantId = "SchedulerTenantId";
            public const string SchedulerWriteLog = "SchedulerWriteLog";
            public const string SchedulerLogPath = "SchedulerLogPath";
            public const string SchedulerServiceName = "SchedulerServiceName";
            public const string SchedulerDisplayName = "SchedulerDisplayName";
            public const string SchedulerDescription = "SchedulerDescription";
            public const string SchedulerApplicationRoot = "SchedulerApplicationRoot";
            public const string MarsGetUserADFromUAUCUrl = "MarsGetUserADFromUAUCUrl";
        }

        public struct ApiRunningNumberConstants
        {
            public const string UAUCRunningNumber = "GetMaxRunningNumber";
            public const string UAUCRunningNumberRoot = "UAUCRunningNumber";

        }

        public struct TableName
        {
            public const string MDLocation = "Location";
            public const string MDLocationType = "LocationType";
            public const string MDCheckList = "UAUCCheckList";
            public const string MDActivity = "Activity";
            public const string Priority = "Priority";
            public const string MDFindingCategory = "FindingCategory";
            public const string MDSWACategory = "MDSWACategory";
            public const string AspNetUsers = "UserProfile";
            public const string AspNetUserRoles = "UserRoles";
            public const string ActionItem = "ActionItem";
            public const string Finding = "Finding";
            public const string ActionItemOtherActionParty = "ActionItemOtherActionParty";
            public const string EndorserListLocation = "EndorserListLocation";
            public const string UAUCReport = "UAUCReport";
            public const string Attachment = "Attachment";
            public const string RoleGroupPropertyUserMapping = "RoleGroupPropertyUserMapping";
            public const string MDOrganization = "Organization";
        }

        public struct TableNameSchedulerJob
        {
            public const string Location = "Location";
            public const string LocationType = "LocationType";
            public const string UAUCCheckList = "UAUCCheckList";
            public const string FindingCategory = "FingdingCategory";
            public const string Priority = "Priority";
            public const string ActionItem = "ActionItem";
            public const string ActionItemOtherActionParty = "ActionItemOtherActionParty";
            public const string ActionVerifiers = "ActionVerifiers";
            public const string Finding = "Finding";
            public const string EndorserListLocation = "EndorserListLocation";
            public const string OtherEndorserList = "OtherEndorserList";
            public const string UAUCReport = "UAUCReport";
            public const string UserProfile = "UserProfile";
            public const string UserRoles = "UserRoles";
            public const string Attachment = "Attachment";
            public const string SWACategory = "MDSWACategory";
            public const string RoleGroupPropertyUserMapping = "RoleGroupPropertyUserMapping";
            public const string Organization = "Organization";
            public const string Activity = "Activity";
        }

        public struct IntegrationRecordAction
        {
            public const string Create = "Create";
            public const string Update = "Update";
        }

        public struct IntegrationAttachmentReferenceType
        {
            public const string UaucStopWork = "StopWork";
            public const string UaucReport = "iP.Products.Models.UAUC.Entities.UAUCReport";
            public const string UaucActionItem = "iP.Products.Models.UAUC.Entities.ActionItem";
        }

        public struct ApiSyncData
        {
            public const string UserInRoles = "SyncUserInRoles";
            public const string UserProfile = "SyncUserProfileData";
            public const string UaucReport = "SyncUaucReportData";
            public const string UaucReportOtherObserver = "SyncUaucReportOtherObserverData";
            public const string UaucReportOtherEndorser = "SyncUaucReportOtherEndorserData";
            public const string UaucReportOtherResumptionAuthority = "SyncUaucReportOtherResumptionAuthorityData";
            public const string ActionVerifier = "SyncActionVerifierData";
            public const string ActionItemOtherActionParty = "SyncActionItemOtherActionPartyData";
            public const string ActionItem = "SyncActionItemData";
            public const string Finding = "SyncFindingData";
            public const string UaucCCheckList = "SyncUaucCCheckListData";
            public const string SwaCategory = "SyncSwaCategoryData";
            public const string Location = "SyncLocationData";
            public const string EndorserList = "SyncEndorserList";
            public const string UserRole = "SyncUserRoleList";
            public const string Organization = "SyncOrganizationData";
            public const string Activity = "SyncUaucActivityData";

        }

        public struct EmailConfiguration
        {
            public const string ServiceName = "ServiceName";
            public const string ServiceDisplayName = "ServiceDisplayName";
            public const string ServiceDescription = "ServiceDescription";
            public const string IsWriteLog = "IsWriteLog";
            public const string LogPath = "LogPath";
            public const string EventLog = "EventLog";

            public const string ServiceInterval = "ServiceInterval";
            public const string MaxRetryTimes = "MaxRetryTimes";
            public const string RetryDelayTimeInMinute = "RetryDelayTimeInMinute";
            public const string LimitSendOneTime = "LimitSendOneTime";
            public const string StopEmailBatchExceptionMessage = "StopEmailBatchExceptionMessage";

            public const string SmtpServer = "SmtpServer";
            public const string SmtpPort = "SmtpPort";
            public const string SmtpUsername = "SmtpUsername";
            public const string SmtpPassword = "__REPLACE_ME__";
            public const string SmtpEnableSsl = "EnableSsl";
            public const string SmtpEmailSender = "SmtpEmailSender";
        }

        public struct Common
        {
            public const string Yes = "Yes";
            public const string No = "No";
            public const string True = "True";
            public const string Repository = "Repository";
            public const string GetById = "GetById";
            public const string AddNew = "Add New";
            public const string Update = "Update";
            public const string Delete = "Delete";
        }

        public struct Authentication
        {
            public const string ListSelectedOpuIds = "ListSelectedOpuIds";
            public const string SelectedNode = "SelectedNode";
            public const string CurrentLocation = "CurrentLocation";
            public const string IsMisc = "IsMisc";
        }

        public struct EnterpriseType
        {
            public const string GroupUnit = "Group Unit";
            public const string BusinessUnit = "Business Unit";
            public const string SubBusinessUnit = "Sub Business Unit";
            public const string OPU = "OPU";
            public const string Segment = "Segment";
        }

        public struct EnterpriseName
        {
            public const string Upstream = "Upstream";
            public const string Downstream = "DOWNSTREAM";
            public const string Home = "Home";
            public const string Klccuh = "KLCCUH";
            public const string PetronasGroup = "PETRONAS GROUP";
        }

        public struct Enumeration
        {
            public const string ActionType = "Action Type";
            public const string LocationType = "Location Type";
            public const string EnterpriseType = "Enterprise Type";
            public const string Authority = "Authority";
            public const string UAUCActionCompletionStatus = "UAUC_Action Completion Status";
            public const string Level = "Level";

        }
        public struct EnumerationItem
        {
            public const string Open = "Open";
            public const string Completed = "Completed";
            public const string Cancelled = "Cancelled";

        }

        public struct LocationType
        {
            public const string Root = "Root";
            public const string BusinessUnit = "Business Unit";
            public const string Opu = "OPU";
            public const string Department = "Department";
            public const string SubDepartment = "Sub-Department/Section";
        }

        public struct RecordType
        {
            public const string UAUCReport = "Petronas.Model.Entities.UAUCReport";
            public const string Finding = "Petronas.Model.Entities.Finding";
            public const string ActionItem = "Petronas.Model.Entities.ActionItem";
            public const string Investigation = "Petronas.Model.Entities.UAUCInvestigation";
        }

        #region Common Constants

        public struct AttachmentType
        {
            public const string DOCUMENT = "Document";
            public const string LINK = "Link";
        }

        public struct EnumConstants
        {
            public const string WorkflowType = "Petronas.Core.Common.WorkflowType";
            public const string WorkflowControlType = "Petronas.Core.Common.WorkflowControlType";
            public const string WorkflowControlAccessMode = "Petronas.Core.Common.WorkflowControlAccessMode";
            public const string WorkflowTaskAction = "Petronas.Core.Common.WorkflowTaskAction";
            public const string WorkflowEmailAuthorizeType = "Petronas.Core.Common.WorkflowEmailAuthorizeType";
        }

        public struct EntityField
        {
            public const string IsDeleted = "IsDeleted";
            public const string Name = "Name";
        }

        #endregion

        public class Performance
        {
            public const string FacilityReportTimeOut = "Facility Report Editing TimeOut";

            public struct TooltipStatus
            {
                public const string NoToolTip = "No tool tips";
            }

            public struct ModuleSetting
            {
                public const string AutoSubmitDailyReportAt = "Auto Submit Daily Report Runtime";
                public const string HSEPerformance_IntDailyPerf = "HSEPerformance_IntDailyPerf";
            }

            public struct TenantSetting
            {
                public const string HSEPerformance_TenantName = "HSEPerformance_TenantName";
            }

            #region Migration

            /* Those structs are very important. Please do not modify w/o confirmation or delete as well */

            #region SeedData
            public struct Migration_SeedData
            {
                public const string NotAvailableTooltip = "There is no tooltip available.";
                public const string International = "international";

                // Daily Report
                public class DailyReport
                {
                    public struct DailyReportSectionTemplate
                    {
                        public struct DailyHighlight
                        {
                            public const string Name = "Daily HSE Highlight";
                            public const string Description = "Daily HSE Highlight";
                        }

                        public struct ProductionData
                        {
                            public const string Name = "Production Data";
                            public const string Description = "Production Data";
                        }
                    }

                    public struct DailyReportSubSectionTemplate
                    {
                        public struct DailyHighlight
                        {
                            public const string Name = "Daily HSE Highlight";
                            public const string Description = "Daily HSE Highlight";
                        }

                        public struct ProductionData
                        {
                            public const string Name = "Production Data";
                            public const string Description = "Production Data";
                        }
                    }

                    public struct DailyReportDataTemplate
                    {
                        public struct FirstIncidentRating
                        {
                            public const string InternalName = "FirstIncidentRating";
                            public const string DisplayName = "Incident Rating 1";
                            public const string Tooltip = "";
                        }

                        public struct SecondIncidentRating
                        {
                            public const string InternalName = "SecondIncidentRating";
                            public const string DisplayName = "Incident Rating 2";
                            public const string Tooltip = "";
                        }

                        public struct ThirdIncidentRating
                        {
                            public const string InternalName = "ThirdIncidentRating";
                            public const string DisplayName = "Incident Rating 3";
                            public const string Tooltip = "";
                        }

                        public struct FourthIncidentRating
                        {
                            public const string InternalName = "FourthIncidentRating";
                            public const string DisplayName = "Incident Rating 4";
                            public const string Tooltip = "";
                        }

                        public struct FifthIncidentRating
                        {
                            public const string InternalName = "FifthIncidentRating";
                            public const string DisplayName = "Incident Rating 5";
                            public const string Tooltip = "";
                        }

                        public struct Fatality
                        {
                            public const string InternalName = "Fatality";
                            public const string DisplayName = "Fatality";
                            public const string Tooltip = "";
                        }

                        public struct LTI
                        {
                            public const string InternalName = "LTI";
                            public const string DisplayName = "LTI";
                            public const string Tooltip = "";
                        }

                        public struct MajorFire
                        {
                            public const string InternalName = "MajorFire";
                            public const string DisplayName = "Major Fire";
                            public const string Tooltip = "";
                        }

                        public struct MajorLOPC
                        {
                            public const string InternalName = "MajorLOPC";
                            public const string DisplayName = "Major LOPC";
                            public const string Tooltip = "";
                        }
                    }
                }

                public struct TenantInformation
                {
                    public const string DefaultMasterTenantId = "3a4b7b52-1e55-4252-b251-870f202c8ad0";
                    public const string UserAction = "04a76d7b-8c70-4622-80c8-9d9e92bd8f7f";
                }

                public struct CentralMember
                {
                    public const string Name = "Central Report Member 1";
                }

                public struct FacilityMonthlyReportTemplate
                {
                    public const string GuidInitTemplate = "15993a26-14cd-45d3-82d7-712771c20b02";
                    public const string Name = "Initial Template";
                    public const string Description = "Initial Template";
                    public const string Status = "Active";
                }

                public class FacilityMonthlyReportSectionTemplate
                {
                    public struct Manhours
                    {
                        public const string Name = "Man-Hours";
                        public const string Description = "Man-Hours Section";
                    }

                    public struct General
                    {
                        public const string Name = "General HSE";
                        public const string Description = "General HSE";
                    }

                    public struct OccupationSafety
                    {
                        public const string Name = "Occupational Safety";
                        public const string Description = "Occupational Safety";
                    }

                    public struct ProcessSafety
                    {
                        public const string Name = "Process Safety";
                        public const string Description = "Process Safety";
                    }

                    public struct PSMOther
                    {
                        public const string Name = "PSM Other";
                        public const string Description = "PSM Other";
                    }

                    public struct LandTransportSafety
                    {
                        public const string Name = "Land Transport Safety";
                        public const string Description = "Land Transport Safety";
                    }

                    public struct BehaviouralSafety
                    {
                        public const string Name = "Behavioural Safety";
                        public const string Description = "Behavioural Safety";
                    }

                    public struct IHOH
                    {
                        public const string Name = "Industrial Hygiene & Occupational Health";
                        public const string Description = "Industrial Hygiene & Occupational Health";
                    }

                    public struct Environment
                    {
                        public const string Name = "Environment";
                        public const string Description = "Environment";
                    }
                    public struct Others
                    {
                        public const string Name = "Remarks";
                        public const string Description = "Remarks";
                    }
                }

                public class FacilityMonthlySubSectionTemplate
                {
                    public struct ManHours
                    {
                        public const string Name = "Man-Hours";
                        public const string Description = "Man-Hours Section";
                    }

                    public struct RegulatoryNonCompliance
                    {
                        public const string Name = "Regulatory Non Compliance";
                        public const string Description = "Regulatory Non Compliance";
                    }

                    public struct GeneralInformation
                    {
                        public const string Name = "General Information";
                        public const string Description = "General Information";
                    }

                    public struct FireIncident
                    {
                        public const string Name = "Fire Incident";
                        public const string Description = "Fire Incident";
                    }

                    public struct OccupationalSafety
                    {
                        public const string Name = "Occupational Safety";
                        public const string Description = "Occupational Safety";
                    }

                    public struct ProcessSafety
                    {
                        public const string Name = "Process Safety";
                        public const string Description = "Process Safety";
                    }

                    public struct General
                    {
                        public const string Name = "General";
                        public const string Description = "General";
                    }

                    public struct DesignIntegrity
                    {
                        public const string Name = "Design Integrity";
                        public const string Description = "Design Integrity";
                    }

                    public struct OperationalIntegrity
                    {
                        public const string Name = "Operational Integrity";
                        public const string Description = "Operational Integrity";
                    }

                    public struct TechnicalIntegrity
                    {
                        public const string Name = "Technical Integrity";
                        public const string Description = "Technical Integrity";
                    }

                    public struct WellsIntegrity
                    {
                        public const string Name = "Wells Integrity (Applicable to Upstream Wells Only)";
                        public const string Description = "Wells Integrity (Applicable to Upstream Wells Only)";
                    }

                    public struct KnowledgeCompetency
                    {
                        public const string Name = "Knowledge & Competency";
                        public const string Description = "Knowledge & Competency";
                    }

                    public struct LandTransportSafety
                    {
                        public const string Name = "Land Transport Safety";
                        public const string Description = "Land Transport Safety";
                    }

                    public struct BehaviouralSafety
                    {
                        public const string Name = "Behavioural Safety";
                        public const string Description = "Behavioural Safety";
                    }

                    public struct IHOH
                    {
                        public const string Name = "Industrial Hygiene & Occupational Health";
                        public const string Description = "Industrial Hygiene & Occupational Health";
                    }

                    public struct Environment
                    {
                        public const string Name = "Environment";
                        public const string Description = "Environment";
                    }

                    public struct GHGEmission
                    {
                        public const string Name = "GHG Emission";
                        public const string Description = "GHG Emission";
                    }

                    public struct Others
                    {
                        public const string Name = "Others";
                        public const string Description = "Others";
                    }

                    public struct PSMOthers
                    {
                        public const string Name = "PSM Other";
                        public const string Description = "PSM Other";
                    }
                }

                public class PerformanceIndicators
                {
                    public const string PerformanceIndicator = "Performance Indicators";
                    public const string TotalNumberofRecordableFatalCases = "TotalNumberofRecordableFatalCases";

                    public struct TotalManhoursForCompany
                    {
                        public const string InternalName = "TotalManhoursFor";
                        public const string DisplayName = "Total Man-Hours";
                        public const string InternalNameCompany = "TotalManhoursForCompany";
                        public const string DisplayNameCompany = "Total Man-Hours Company";
                    }

                    public struct PercentageOfWaterDemand
                    {
                        public const string InternalName = "PercentageAndTotalVolume";
                        public const string DisplayName = "Percentage Of Water Demand";
                        public const string InternalNameCompany = "PercentageOfWaterDemand";
                        public const string DisplayNameCompany = "Percentage Of Water Demand Company";
                    }

                    public struct OthersNew
                    {
                        public const string InternalName = "Remarks";
                        public const string DisplayName = "Remarks";
                    }

                    public struct TotalManhoursForContractor
                    {
                        public const string InternalName = "TotalManhoursForContractor";
                        public const string DisplayName = "Total Man-Hours for Contractor";
                    }

                    public struct TotalManhoursFor
                    {
                        public const string InternalName = "TotalManhoursFor";
                        public const string DisplayName = "Total Man-Hours Worked";
                        // Specified
                        public const string TotalManhoursForTotal = "TotalManhoursForTotal";
                    }

                    // General HSE
                    /* General Information*/
                    public struct NoofstaffcompletedHSEMandatoryTraining
                    {
                        public const string InternalName = "NoofstaffcompletedHSEMandatoryTraining";
                        public const string DisplayName = "No of staff completed HSE Mandatory Training";
                    }

                    public struct NoofstaffidentifiedtoattendplannedHSEMandatoryTraining
                    {
                        public const string InternalName = "NoofstaffidentifiedtoattendplannedHSEMandatoryTraining";
                        public const string DisplayName = "No of staff identified to attend planned HSE Mandatory Training";
                    }

                    public struct Noofactualemergengydrillsexerciseconducted
                    {
                        public const string InternalName = "Noofactualemergengydrillsexerciseconducted";
                        public const string DisplayName = "No of actual emergengy drills & exercise conducted";
                    }

                    public struct Noofemergencydrillsexerciseplanned
                    {
                        public const string InternalName = "Noofemergencydrillsexerciseplanned";
                        public const string DisplayName = "No of emergency drills & exercise planned ";
                    }

                    public struct Noofgrievancecaseclosed
                    {
                        public const string InternalName = "Noofgrievancecaseclosed";
                        public const string DisplayName = "No of grievance case closed";
                    }

                    public struct Noofgrievancecasereceived
                    {
                        public const string InternalName = "Noofgrievancecasereceived";
                        public const string DisplayName = "No of grievance case received";
                    }

                    public struct HSERegulatoryNonCompliance
                    {
                        public const string InternalName = "HSERegulatoryNonCompliance";
                        public const string DisplayName = "HSE Regulatory Non-Compliance (#)";
                    }

                    public struct NoofactualOPreviewedrevisedcummulatedfortheyear
                    {
                        public const string InternalName = "NoofactualOPreviewedrevisedcummulatedfortheyear";
                        public const string DisplayName = "No of actual OP reviewed/revised cummulated for the year";
                    }

                    public struct NoofplannedOPreviewedrevisedcummulatedfortheyear
                    {
                        public const string InternalName = "NoofplannedOPreviewedrevisedcummulatedfortheyear";
                        public const string DisplayName = "No of planned OP reviewed/revised cummulated for the year";
                    }

                    public struct NoofPSIdocumentoverviewforreview
                    {
                        public const string InternalName = "NoofPSIdocumentoverviewforreview";
                        public const string DisplayName = "No of PSI document overview for review";
                    }

                    public struct NoofSCEinspectioncompleted
                    {
                        public const string InternalName = "NoofSCEinspectioncompleted";
                        public const string DisplayName = "No of SCE inspection completed (#)";
                    }

                    public struct NoofSCEinspectionplanned
                    {
                        public const string InternalName = "NoofSCEinspectionplanned";
                        public const string DisplayName = "No. of SCE inspection planned (#)";
                    }

                    public struct NoofplannedPSIdocumentfortheyear
                    {
                        public const string InternalName = "NoofplannedPSIdocumentfortheyear";
                        public const string DisplayName = "No of planned PSI document for the year";
                    }
                    public struct NoofoverduetrainingforpersonnelinHSECriticalPosition
                    {
                        public const string InternalName = "NoofoverduetrainingforpersonnelinHSECriticalPosition";
                        public const string DisplayName = "No. of overdue training for personnel in HSE Critical Position (#)";
                    }

                    public struct TotalnooftrainingforpersonnelinHSECriticalPosition
                    {
                        public const string InternalName = "TotalnooftrainingforpersonnelinHSECriticalPosition";
                        public const string DisplayName = "Total no. of training for personnel in HSE Critical Position (#)";
                    }

                    public struct NoofemergencydrillsExerciseconductedinthequarterfromdrilllogrecordbasedonMAH
                    {
                        public const string InternalName = "NoofemergencydrillsExerciseconductedinthequarterfromdrilllogrecordbasedonMAH";
                        public const string DisplayName = "No of emergency drills & Exercise conducted in the quarter (from drill log/record) based on MAH (#)";
                    }

                    public struct NoofemergencydrillsexerciseplannedinthequarterbasedonMAH
                    {
                        public const string InternalName = "NoofemergencydrillsexerciseplannedinthequarterbasedonMAH";
                        public const string DisplayName = "No of emergency drills & exercise planned in the quarter based on MAH (#)";
                    }

                    public struct NoofunstaffedHSECriticalPositions
                    {
                        public const string InternalName = "NoofunstaffedHSECriticalPositions";
                        public const string DisplayName = "No. of unstaffed HSE Critical Positions (#)";
                    }

                    public struct TotalnoHSECriticalPositionsasdefinedintheHSECriticalPositionsGuideline
                    {
                        public const string InternalName = "TotalnoHSECriticalPositionsasdefinedintheHSECriticalPositionsGuideline";
                        public const string DisplayName = "Total no. HSE Critical Positions as defined in the HSE Critical Positions Guideline (#)";
                    }

                    public struct PrimaryWellBarrierFailureNoofcummulatedfailure
                    {
                        public const string InternalName = "PrimaryWellBarrierFailureNoofcummulatedfailure";
                        public const string DisplayName = "Primary Well Barrier Failure - No of cummulated failure (#)";
                    }

                    public struct PrimaryWellBarrierFailureNoofcummulatedwellsdrilledandworkover
                    {
                        public const string InternalName = "PrimaryWellBarrierFailureNoofcummulatedwellsdrilledandworkover";
                        public const string DisplayName = "Primary Well Barrier Failure - No of cummulated wells drilled and workover (#)";
                    }

                    public struct FailureofaSecondaryWellBarrierElementduringInitialVerificationorOngoingMonitoringNoofcummulatedinitialverificationfailure
                    {
                        public const string InternalName = "FailureofaSecondaryWellBarrierElementduringInitialVerificationorOngoingMonitoringNoofcummulatedinitialverificationfailure";
                        public const string DisplayName = "Failure of a Secondary Well Barrier Element during Initial Verification or Ongoing Monitoring - No of cummulated initial verification failure (#)";
                    }

                    public struct FailureofaSecondaryWellBarrierElementduringInitialVerificationorOngoingMonitoringNoofcummulatedwellsdrilledandworkover
                    {
                        public const string InternalName = "FailureofaSecondaryWellBarrierElementduringInitialVerificationorOngoingMonitoringNoofcummulatedwellsdrilledandworkover";
                        public const string DisplayName = "Failure of a Secondary Well Barrier Element during Initial Verification or Ongoing Monitoring - No of cummulated wells drilled and workover (#)";
                    }

                    public struct Noofstaffwithoutrequiredwellcontrolcertification
                    {
                        public const string InternalName = "Noofstaffwithoutrequiredwellcontrolcertification";
                        public const string DisplayName = "No of staff without required well control certification (#)";
                    }

                    public struct Totalkeypersonnel
                    {
                        public const string InternalName = "Totalkeypersonnel";
                        public const string DisplayName = "Total key personnel (#)";
                    }

                    public struct Noofcummulatedbarrierverificationreport
                    {
                        public const string InternalName = "Noofcummulatedbarrierverificationreport";
                        public const string DisplayName = "No of cummulated barrier verification report (#)";
                    }

                    public struct Noofcummulatedwellsdrilledandworkover
                    {
                        public const string InternalName = "Noofcummulatedwellsdrilledandworkover";
                        public const string DisplayName = "No of cummulated wells drilled and workover (#)";
                    }

                    public struct Noofhealtystring
                    {
                        public const string InternalName = "Noofhealtystring";
                        public const string DisplayName = "HSE Regulatory Non-Compliance (#)";
                    }

                    public struct Totalstring
                    {
                        public const string InternalName = "Totalstring";
                        public const string DisplayName = "Total string (#)";
                    }

                    public struct WellsPreventiveMaintenancePMNoofstrategyexecuted
                    {
                        public const string InternalName = "WellsPreventiveMaintenancePMNoofstrategyexecuted";
                        public const string DisplayName = "Wells Preventive Maintenance (PM) - No of strategy executed (#)";
                    }

                    public struct WellsPreventiveMaintenancePMNoinitiativesdeveloped
                    {
                        public const string InternalName = "WellsPreventiveMaintenancePMNoinitiativesdeveloped";
                        public const string DisplayName = "Wells Preventive Maintenance (PM) - No initiatives developed (#)";
                    }

                    public struct WellsCorrectiveMaintenanceCMNoofstrategyexecuted
                    {
                        public const string InternalName = "WellsCorrectiveMaintenanceCMNoofstrategyexecuted";
                        public const string DisplayName = "Wells Corrective Maintenance (CM) - No of strategy executed (#)";
                    }

                    public struct WellsCorrectiveMaintenanceCMNoinitiativesdeveloped
                    {
                        public const string InternalName = "WellsCorrectiveMaintenanceCMNoinitiativesdeveloped";
                        public const string DisplayName = "Wells Corrective Maintenance (CM) - No initiatives developed (#)";
                    }

                    public struct QuantityofhazardouswastereuserecycleMT
                    {
                        public const string InternalName = "QuantityofhazardouswastereuserecycleMT";
                        public const string DisplayName = "Quantity of hazardous waste reuse/recycle (MT)";
                    }

                    public struct TotalHazardousWasteMT
                    {
                        public const string InternalName = "TotalHazardousWasteMT";
                        public const string DisplayName = "Total Hazardous Waste   (MT)";
                    }

                    public struct TotalNumberRegulatoryNonCompliance
                    {
                        public const string InternalName = "TotalNumberRegulatoryNonCompliance";
                        public const string DisplayName = "Total Number Regulatory Non Compliance";
                    }

                    public struct MajorOverdueActionItems
                    {
                        public const string InternalName = "MajorOverdueActionItems";
                        public const string DisplayName = "Major Overdue Action Items";
                        public const string Tooltip =
                            "The total number of overdue action items categorized as 'Serious' or 'High' arising in each quarter from:<ul style='list-style-type: disc;'><li>Independent HSE audit/ assessment, including Tier-3 Assurance, Shareholders Audit, Underwriters Audit, Regulatory Audits – Plan, unplanned & in writing</li><li>Major incident investigations for incidents rating 3, 4 & 5 as specified in PTS 60.0501 Incident Classification, Investigation & Reporting</li></ul>";
                    }

                    public struct MinorOverdueActionItems
                    {
                        public const string InternalName = "MinorOverdueActionItems";
                        public const string DisplayName = "Minor Overdue Action Items";
                        public const string Tooltip =
                            "The total number of overdue action items categorized as 'Serious' or 'High' arising in each quarter from:<ul style='list-style-type: disc;'><li>Tier-2 Assurance, Shareholders Audit,</li><li>Health Risk Assessment (HRA) for first and second priority action item</li><li>Scheduled Process Hazard Analysis (PHA) studies (i.e. 5-yearly PHA as specified in PTS 60.2204 Process Hazard Analysis)</li></ul>";
                    }

                    public struct CountofmajorHSEComplaints
                    {
                        public const string InternalName = "CountofmajorHSEComplaints";
                        public const string DisplayName = "Count of major HSE Complaints";
                        public const string Tooltip =
                            "Complaints highlighted in the public (i.e. regulatory authorities, newspaper, internet, online news portal, etc.) are categorized as Major HSE complaints.<br/>Total number of validated Major HSE complaints cases and number of validated Major HSE complaints. Refer to <u>PTS 60.0306 Management of HSE Complaint</u> received from public (e.g. odor, noise/ vibrations, smoke, outfall discharges; fish kills; etc.)";
                    }

                    public struct CountofminorHSEComplaints
                    {
                        public const string InternalName = "CountofminorHSEComplaints";
                        public const string DisplayName = "Count of minor HSE Complaints";
                        public const string Tooltip =
                            "Other HSE complaints that are not classified as Major HSE complaints are categorized as Minor HSE complaint.<br/>Total number of validated Minor HSE complaints cases and number of validated Minor HSE complaints. Refer to <u>PTS 60.0306 Management of HSE Complaint</u> received from public (e.g. odor, noise/ vibrations, smoke, outfall discharges, fish kills, vehicle speeding; road incident, fire & explosion, sickness etc.)";
                    }

                    public struct MajorLossofPrimaryContainmentLOPC
                    {
                        public const string InternalName = "MajorLossofPrimaryContainmentLOPC";
                        public const string DisplayName = "Major Loss of Primary Containment (LOPC)";
                        public const string Tooltip =
                            "Total Number of loss of primary containment (LOPC) related to process safety incidents, LOPC from road tanker and LOPC from other sources.Other sources include project site, warehouse, packed products, workshops, laboratory, office building.<br/><br/>Major LOPC: LOPC quantity is greater than or equal to Tier 1 threshold (as per Table 1: Tier 1 LOPC Material Release Threshold Quantity as per Process Safety Performance Indicators for the Refining and Petrochemical Industries, ANSI/ API Recommended Practice 754, First Edition, April 2010).";
                    }

                    public struct MinorLostofPrimaryContainmentLOPC
                    {
                        public const string InternalName = "MinorLostofPrimaryContainmentLOPC";
                        public const string DisplayName = "Minor Lost of Primary Containment (LOPC)";
                        public const string Tooltip =
                            "Total Number of loss of primary containment (LOPC) related to process safety incidents, LOPC from road tanker and LOPC from other sources.Other sources include project site, warehouse, packed products, workshops, laboratory, office building.<br/><br/>Minor LOPC: LOPC quantity is less than Tier 1 threshold (as per Table 1: Tier 1 LOPC Material Release Threshold Quantity as per Process Safety Performance Indicators for the Refining and Petrochemical Industries, ANSI/ API Recommended Practice 754, First Edition, April 2010).";
                    }

                    public struct NumberofCriticalBehaviour
                    {
                        public const string InternalName = "NumberofCriticalBehaviour";
                        public const string DisplayName = "Number of Critical Behaviour";
                        public const string Tooltip = "";
                    }

                    public struct CriticalBehaviourCompliance
                    {
                        public const string InternalName = "CriticalBehaviourCompliance";
                        public const string DisplayName = "Critical Behaviour Compliance";
                        public const string Tooltip =
                            "It is calculated number based on total number of observations* conducted by staff per quarter.<br/>*Observations using:<ul style='list-style-type: disc;'><li>Observation Cards, Forms or Checklists established under BS program</li><li>Group HSE Tier-1 Audit Checklists</li><li>Other OPU's in-house HSE inspection checklist</li></ul>";
                    }

                    public struct TotalNumberofObservation
                    {
                        public const string InternalName = "TotalNumberofObservation";
                        public const string DisplayName = "Total Number of Observation";
                        public const string Tooltip = "";
                    }

                    public struct HSEMandatoryTraining
                    {
                        public const string InternalName = "HSEMandatoryTraining";
                        public const string DisplayName = "HSE Mandatory Training";
                        public const string Tooltip = "Training to be attended prior to execution of work.";
                    }

                    public struct EmergencyDrillsExercises
                    {
                        public const string InternalName = "EmergencyDrillsExercises";
                        public const string DisplayName = "Emergency Drills & Exercises";
                        public const string Tooltip =
                            "Emergency Drill and Exercise refer to enactment, under the assumption of a mock scenario, of the implementation of the response actions to be taken during an emergency. They constitute one of the basic components of emergency preparedness.";
                    }

                    public struct HighPotentialNearMiss
                    {
                        public const string InternalName = "HighPotentialNearMiss";
                        public const string DisplayName = "High Potential Near Miss";
                        public const string Tooltip =
                            "High Potential Near Miss is an incident that has high potential to become major incidents. The potential consequence is assessed to be moderate, major or catastrophic (i.e. Impact rating 3-5) for People, Environment, Asset and/ or Reputation.";
                    }

                    public struct NearMissesCases
                    {
                        public const string InternalName = "NearMissesCases";
                        public const string DisplayName = "Total Near Miss Cases";
                        public const string Tooltip = "";
                    }

                    public struct MajorPropertyDamageNoofIncident
                    {
                        public const string InternalName = "MajorPropertyDamageNoofIncident";
                        public const string DisplayName = "Major Property Damage (No. of Incident)";
                        public const string Tooltip = "";
                    }

                    public struct MinorPropertyDamageNoofIncident
                    {
                        public const string InternalName = "MinorPropertyDamageNoofIncident";
                        public const string DisplayName = "Minor Property Damage (No .of Incident)";
                        public const string Tooltip = "";
                    }

                    public struct NoofVesselEncroachmentIncident
                    {
                        public const string InternalName = "NoofVesselEncroachmentIncident";
                        public const string DisplayName = "No. of Vessel Encroachment Incident";
                        public const string Tooltip = "";
                    }

                    public struct UnsafeActUnsafeCondition
                    {
                        public const string InternalName = "TotalUnsafe";
                        public const string DisplayName = "Unsafe Act Unsafe Condition";
                        public const string Tooltip = "";
                    }

                    public struct PercentageofGrievanceCasesClosed
                    {
                        public const string InternalName = "PercentageofGrievanceCasesClosed";
                        public const string DisplayName = "Percentage of Grievance Cases Closed";
                        public const string Tooltip = "";
                    }

                    public struct MajorNonProcessFireExplosion
                    {
                        /* Fire Incident */
                        public const string InternalName = "MajorNonProcessFireExplosion";
                        public const string DisplayName = "Major Non-Process Fire/Explosion";
                        public const string Tooltip =
                            "Number of fires or explosions resulting in greater than or equal to USD 25,000 or direct cost to the company of PETRONAS that happened at Non-Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion";
                        public const string OtherTooltip =
                            "Number of fires or explosions resulting in greater than or equal to USD 25,000 or direct cost to the contractor or 3<sup>rd</sup> Party (other than PETRONAS) that happened at Non-Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion";

                        /* Specified */
                        public const string MajorNonProcessFireExplosionContractor =
                            "MajorNonProcessFireExplosionContractor";
                        public const string MajorNonProcessFireExplosionCompany = "MajorNonProcessFireExplosionCompany";
                    }

                    public struct MinorNonProcessFireExplosion
                    {
                        public const string InternalName = "MinorNonProcessFireExplosion";
                        public const string DisplayName = "Minor Non-Process Fire/Explosion";
                        public const string Tooltip =
                            "Number of fires or explosions resulting in less than USD 25,000 of direct cost to the company of PETRONAS that happened at Non-Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion.";
                        public const string OtherTooltip =
                            "Number of fires or explosions resulting in less than USD 25,000 of direct cost to the Contractor or 3<sup>rd</sup> Party (other than PETRONAS) that happened at Non-Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion.";

                        /* Specified */
                        public const string MinorNonProcessFireExplosionCompany = "MinorNonProcessFireExplosionCompany";
                        public const string MinorNonProcessFireExplosionContractor =
                            "MinorNonProcessFireExplosionContractor";
                    }

                    public struct MajorFireExplosion
                    {
                        public const string InternalName = "MajorFireExplosion";
                        public const string DisplayName = "Major Fire/Explosion";
                        public const string Tooltip = "";

                        /* Specified */
                        public const string MajorFireExplosionContractor = "MajorFireExplosionContractor";
                        public const string MajorFireExplosionCompany = "MajorFireExplosionCompany";
                    }

                    public struct MinorFireExplosion
                    {
                        public const string InternalName = "MinorFireExplosion";
                        public const string DisplayName = "Minor Fire/Explosion";
                        public const string Tooltip = "";

                        /* Specified */
                        public const string MinorFireExplosionCompany = "MinorFireExplosionCompany";
                        public const string MinorFireExplosionContractor = "MinorFireExplosionContractor";
                    }

                    public struct Fatality
                    {
                        /* Occupational Safety */
                        public const string InternalName = "Fatality";
                        public const string DisplayName = "Fatality";
                        public const string Tooltip =
                            "Death of PETRONAS Staff resulting from either a work related injury regardless of the time intervening between the injury and death at Onshore location";
                        public const string OtherTooltip =
                            "Death of the contractor or 3<sup>rd</sup> Party (other than PETRONAS Staff) resulting from either a work related injury regardless of the time intervening between the injury and death at Onshore location";

                        /* Specified */
                        public const string FatalityCompany = "FatalityCompany";
                        public const string FatalityContractor = "FatalityContractor";
                    }

                    public struct FatalAccidentRate
                    {
                        public const string InternalName = "FatalAccidentRate";
                        public const string DisplayName = "Fatal Accident Rate (FAR)";
                        public const string Tooltip =
                            "It is a calculated number based on total number of reportable fatalities (staff, contractor and third party) from all the accidents per one hundred million man hours.";
                        public const string OtherTooltip = "";
                    }

                    public struct TotalRecordableCaseTRC
                    {
                        public const string InternalName = "TotalRecordableCaseTRC";
                        public const string DisplayName = "Total Recordable Case (TRC)";
                        public const string Tooltip =
                            "It is calculated as: <br/>TRCs = Fatalities + permanent total disabilities + permanent partial disabilities + lost workday cases + restricted work cases + medical treatment cases";
                    }

                    public struct TotalRecordableCaseFrequencyTRCF
                    {
                        public const string InternalName = "TotalRecordableCaseFrequencyTRCF";
                        public const string DisplayName = "Total Recordable Case Frequency (TRCF)";
                        public const string Tooltip =
                            "Rate of total number of recordable cases per one million man-hours. Total Recordable Cases (TRCs) are the sum of fatalities and total injuries resulting in Permanent Total Disabilities (PTD), Permanent Partial Disabilities (PPD), Lost Workday Cases (LWC), Restricted Work Cases (RWC), and Medical Treatment Cases (MTC). TRCs=Fatalities+PTD+PPD+LWC+RWC+MTC   Note:   <ul>  <li>Total man-hours: Number of hours worked by all staffs and contractors.</li>   <li>For project, man-hours calculation is based on project duration. </li>  </ul>";
                    }


                    public struct PermanentTotalDisabilityPTD
                    {
                        public const string InternalName = "PermanentTotalDisabilityPTD";
                        public const string DisplayName = "Permanent Total Disability (PTD)";
                        public const string Tooltip = "";

                        /* Specified */
                        public const string PermanentTotalDisabilityPTDCompany = "PermanentTotalDisabilityPTDCompany";
                        public const string PermanentTotalDisabilityPTDContractor =
                            "PermanentTotalDisabilityPTDContractor";
                    }

                    public struct PermanentPartialDisabilityPPD
                    {
                        public const string InternalName = "PermanentPartialDisabilityPPD";
                        public const string DisplayName = "Permanent Partial Disability (PPD)";
                        public const string Tooltip = "";

                        /* Specified */
                        public const string PermanentPartialDisabilityPPDCompany = "PermanentPartialDisabilityPPDCompany";
                        public const string PermanentPartialDisabilityPPDContractor = "PermanentPartialDisabilityPPDContractor";
                    }

                    public struct LostWorkDayCaseLWC
                    {
                        public const string InternalName = "LostWorkDayCaseLWC";
                        public const string DisplayName = "Lost Work Day Case (LWC)";
                        public const string Tooltip =
                            "A Lost Work Day Case is any work-related injury of PETRONAS Staff at Onshore location, which renders the injured person temporarily unable to perform any Regular Job or Restricted Work on any day after the day on which the injury was received i.e. within 24 hours. In this case &quot;any day&quot; includes rest day, weekend day, scheduled holiday, public holiday or subsequent day after ceasing employment.";
                        public const string OtherTooltip =
                            "A Lost Work Day Case is any work-related injury of the contractor or 3<sup>rd</sup> Party (other than PETRONAS Staff) at Onshore location, which renders the injured person temporarily unable to perform any Regular Job or Restricted Work on any day after the day on which the injury was received i.e. within 24 hours. In this case &quot;any day&quot; includes rest day, weekend day, scheduled holiday, public holiday or subsequent day after ceasing employment.";

                        /* Specified */
                        public const string LostWorkDayCaseLWCCompany = "LostWorkDayCaseLWCCompany";
                        public const string LostWorkDayCaseLWCContractor = "LostWorkDayCaseLWCContractor";

                    }

                    public struct RestrictedWorkDayCaseRWC
                    {
                        public const string InternalName = "RestrictedWorkDayCaseRWC";
                        public const string DisplayName = "Restricted Work Day Case (RWC)";
                        public const string Tooltip =
                            "A Restricted Work Day Case is any work-related injury of PETRONAS Staff which results in a work assignment after the day the incident occurred at Onshore location that does not include all the normal duties of the person's Regular Job.";
                        public const string OtherTooltip =
                            "A Restricted Work Day Case is any work-related injury of the contractor or 3<sup>rd</sup> Party (other than PETRONAS Staff), which results in a work assignment after the day the incident occurred at Onshore location that does not include all the normal duties of the person's Regular Job.";

                        /* Specified */
                        public const string RestrictedWorkDayCaseRWCCompany = "RestrictedWorkDayCaseRWCCompany";
                        public const string RestrictedWorkDayCaseRWCContractor = "RestrictedWorkDayCaseRWCContractor";
                    }

                    public struct MedicalTreatmentCaseMTC
                    {
                        public const string InternalName = "MedicalTreatmentCaseMTC";
                        public const string DisplayName = "Medical Treatment Case (MTC)";
                        public const string Tooltip =
                            "A Medical Treatment Case is any work-related injury of PETRONAS Staff at Onshore location that involves neither lost workdays nor restricted workdays but which requires treatment by, or under the specific order of, a physician or could be considered as being in the province of a physician.<br/>Medical treatment does not include first aid even if this is provided by a physician or registered professional personnel.";
                        public const string OtherTooltip =
                            "A Medical Treatment Case is any work-related injury of the contractor or 3<sup>rd</sup> Party (other than PETRONAS Staff) at Onshore location that involves neither lost workdays nor restricted workdays but which requires treatment by, or under the specific order of, a physician or could be considered as being in the province of a physician.<br/>Medical treatment does not include first aid even if this is provided by a physician or registered professional personnel.";

                        /* Specified */
                        public const string MedicalTreatmentCaseMTCCompany = "MedicalTreatmentCaseMTCCompany";
                        public const string MedicalTreatmentCaseMTCContractor = "MedicalTreatmentCaseMTCContractor";
                    }

                    public struct LostTimeInjuryLTI
                    {
                        public const string InternalName = "LostTimeInjuryLTI";
                        public const string DisplayName = "Lost Time Injury (LTI)";
                        public const string Tooltip =
                            "An injury is assessed to be a &quot;lost time injury&quot; when he injured cannot return for duty next shift or next day irrespective whether the following is days off, off shift, weekends or public holiday<br/>LTIs = Fatalities + permanent total disabilities + permanent partial disabilities + lost workday cases<br/>Total man hours: Number of hours worked by all staff and contractors.";
                    }

                    public struct LostTimeInjuryFrequencyLTIF
                    {
                        public const string InternalName = "LostTimeInjuryFrequencyLTIF";
                        public const string DisplayName = "Lost Time Injury Frequency (LTIF)";
                        public const string Tooltip =
                            "It is a calculated number based on total number of lost time injuries per one million man hours<br/>Lost time injury: An injury is assessed to be a &quot;lost time injury&quot; when he injured cannot return for duty next shift or next day irrespective whether the following is days off, off shift, weekends or public holiday<br/>LTIs = Fatalities + permanent total disabilities + permanent partial disabilities + lost workday cases<br/>Total man hours: Number of hours worked by all staff and contractors.";
                    }

                    public struct FirstAidCasesFAC
                    {
                        public const string InternalName = "FirstAidCasesFAC";
                        public const string DisplayName = "First Aid Cases (FAC)";
                        public const string Tooltip = "";
                    }

                    public struct NormalMissesCases
                    {
                        public const string InternalName = "NormalMissesCases";
                        public const string DisplayName = "Near Miss";
                        public const string Tooltip =
                            "Near miss is an Incident which potentially could have caused Injury or Occupational illness and/or damage (loss) to people, assets, the environment or reputation, but which did not.";
                    }

                    public struct MajorProcessFireExplosion
                    {
                        /* Process safety */
                        public const string InternalName = "MajorProcessFireExplosion";
                        public const string DisplayName = "Major Process Fire/Explosion";
                        public const string Tooltip =
                            "Number of fires or explosions resulting in greater than or equal to USD 25,000 or direct cost to the PETRONAS Company that happened at Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion";
                        public const string OtherTooltip =
                            "Number of fires or explosions resulting in greater than or equal to USD 25,000 or direct cost to the Contractor or 3<sup>rd</sup> Party (other than PETRONAS) that happened at Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion";

                        /* Specified */
                        public const string MajorProcessFireExplosionCompany = "MajorProcessFireExplosionCompany";
                        public const string MajorProcessFireExplosionContractor = "MajorProcessFireExplosionContractor";
                    }

                    public struct MinorProcessFireExplosion
                    {
                        public const string InternalName = "MinorProcessFireExplosion";
                        public const string DisplayName = "Minor Process Fire/Explosion";
                        public const string Tooltip =
                            "Number of fires or explosions resulting in less than USD 25,000 of direct cost to the company of PETRONAS that happened at Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion.";
                        public const string OtherTooltip =
                            "Number of fires or explosions resulting in less than USD 25,000 of direct cost to the Contractor or 3<sup>rd</sup> Party (other than PETRONAS) that happened at Process Area at Onshore location<br/>Direct Cost: Cost of repairs or replacement, clean up, material disposal, environmental remediation and emergency response.<br/>Direct cost does not include indirect costs, such as business opportunity, business interruption and feedstock/product losses, loss of profits due to equipment outages, costs of obtaining or operating temporary facilities, or costs of obtaining replacement products to meet customer demand.<br/>Direct cost does not include the cost of the failed component leading to LOPC, if the component is not further damaged by the fire or explosion.";

                        /* Specified */
                        public const string MinorProcessFireExplosionCompany = "MinorProcessFireExplosionCompany";
                        public const string MinorProcessFireExplosionContractor = "MinorProcessFireExplosionContractor";
                    }

                    public struct Tier1ProcessSafetyEvent
                    {
                        public const string InternalName = "Tier1ProcessSafetyEvent";
                        public const string DisplayName = "Tier 1 Process Safety Event (T-1 PSE)";
                        public const string Tooltip = "";

                        /* Specified */
                        public const string Tier1ProcessSafetyEventCompany = "Tier1ProcessSafetyEventCompany";
                        public const string Tier1ProcessSafetyEventContractor = "Tier1ProcessSafetyEventContractor";
                    }

                    public struct Tier2ProcessSafetyEvent
                    {
                        public const string InternalName = "Tier2ProcessSafetyEvent";
                        public const string DisplayName = "Tier 2 Process Safety Event (T-2 PSE)";
                        public const string Tooltip = "";
                    }

                    public struct MajorProcessLOPCTier1
                    {
                        public const string InternalName = "MajorProcessLOPCTier1";
                        public const string DisplayName = "Major Process LOPC (Tier 1)";
                        public const string Tooltip = "";
                    }

                    public struct MinorProcessLOPCTier2
                    {
                        public const string InternalName = "MinorProcessLOPCTier2";
                        public const string DisplayName = "Minor Process LOPC (Tier 2)";
                        public const string Tooltip = "";
                    }

                    public struct InstrumentedProtectiveFunctionFailedonDemand
                    {
                        public const string InternalName = "InstrumentedProtectiveFunctionFailedonDemand";
                        public const string DisplayName = "Instrumented Protective Function (IPF) Failed on Demand";
                        public const string Tooltip = "";
                    }

                    public struct PressureRelieveDevicesFailedonDemand
                    {
                        public const string InternalName = "PressureRelieveDevicesFailedonDemand";
                        public const string DisplayName = "Pressure Relieve Devices Failed on Demand";
                        public const string Tooltip = "";
                    }

                    public struct OpenActionItemsfromProcessHazardAnalysis
                    {
                        public const string InternalName = "OpenActionItemsfromProcessHazardAnalysis";
                        public const string DisplayName = "Open Action Items from Process Hazard Analysis (PHA), HAZOP, HEMP (RAP) and IPF Study";
                        public const string Tooltip = "";
                    }

                    public struct GapClosureofMCFElement
                    {
                        public const string InternalName = "GapClosureofMCFElement";
                        public const string DisplayName =
                            "Gap Closure of MCF Element 9.1 Technical Standards and MCF Element 9.2 Process Safety Requisites (PSR)";
                        public const string Tooltip = "";
                    }


                    public struct AlarmperHourperOperator
                    {
                        public const string InternalName = "AlarmperHourperOperator";
                        public const string DisplayName = "Alarm per Hour per Operator";
                        public const string Tooltip = "";
                    }

                    public struct SafetyCriticalProtectiveDeviceBypass
                    {
                        public const string InternalName = "SafetyCriticalProtectiveDeviceBypass";
                        public const string DisplayName = "Safety Critical Protective Device (SCPD) Bypass";
                        public const string Tooltip = "";
                    }

                    public struct CriticalOperatingParametersNeverExceedLimitExcursion
                    {
                        public const string InternalName = "CriticalOperatingParametersNeverExceedLimitExcursion";
                        public const string DisplayName =
                            "Critical Operating Parameters Never Exceed Limit (COPNEL) Excursion";
                        public const string Tooltip = "";
                    }

                    public struct NumberofInstrumentedProtectiveFunctionActivationonDemand
                    {
                        public const string InternalName = "NumberofInstrumentedProtectiveFunctionActivationonDemand";
                        public const string DisplayName =
                            "Number of Instrumented Protective Function (IPF) Activation on Demand";
                        public const string Tooltip = "";
                    }

                    public struct NumberofPressureReliefDeviceActivationNotCountedasTier1orTier2
                    {
                        public const string InternalName = "NumberofPressureReliefDeviceActivationNotCountedasTier1orTier2";
                        public const string DisplayName = "Number of Pressure Relief Device (PRD) Activation Not Counted as Tier 1 or Tier 2";
                        public const string Tooltip = "";
                    }

                    public struct OperatingProcedureReviewedvsScheduled
                    {
                        public const string InternalName = "OperatingProcedureReviewedvsScheduled";
                        public const string DisplayName = "Operating Procedure (OP) Reviewed vs Scheduled";
                        public const string Tooltip = "";
                    }

                    public struct ProcessSafetyInformationOverdueforReview
                    {
                        public const string InternalName = "ProcessSafetyInformationOverdueforReview";
                        public const string DisplayName = "Process Safety Information (PSI) Overdue for Review";
                        public const string Tooltip = "";
                    }

                    public struct NumberofAlarmDay
                    {
                        public const string InternalName = "NumberofAlarmDay";
                        public const string DisplayName = "Number of Alarm/Day (Terminals only)";
                        public const string Tooltip = "";
                    }

                    public struct NumberofCriticalPipingbelowMinimumAllowableThickness
                    {
                        public const string InternalName = "NumberofCriticalPipingbelowMinimumAllowableThickness";
                        public const string DisplayName = "Number of Critical Piping below Minimum Allowable Thickness";
                        public const string Tooltip = "";
                    }

                    public struct NumberofCriticalVesselbelowMinimumAllowableThickness
                    {
                        public const string InternalName = "NumberofCriticalVesselbelowMinimumAllowableThickness";
                        public const string DisplayName = "Number of Critical Vessel below Minimum Allowable Thickness";
                        public const string Tooltip = "";
                    }

                    public struct SCECorrectiveMaintenanceOverdueOverdue
                    {
                        public const string InternalName = "SCECorrectiveMaintenanceOverdueOverdue";
                        public const string DisplayName = "SCE Corrective Maintenance Overdue (SCE CM) Overdue";
                        public const string Tooltip = "";
                    }

                    public struct SCEPreventiveMaintenanceOverdueOverdue
                    {
                        public const string InternalName = "SCEPreventiveMaintenanceOverdueOverdue";
                        public const string DisplayName = "SCE Preventive Maintenance Overdue (SCE PM) Overdue";
                        public const string Tooltip = "";
                    }

                    public struct PercentageofInspectionCompletedPlannedasperPRBI
                    {
                        public const string InternalName = "PercentageofInspectionCompletedPlannedasperPRBI";
                        public const string DisplayName = "Percentage of Inspection Completed vs. Planned as per P-RBI";
                        public const string Tooltip = "";
                    }

                    public struct OverdueiAIRgapclosureaction
                    {
                        public const string InternalName = "OverdueiAIRgapclosureaction";
                        public const string DisplayName = "Overdue i-AIR gap closure action (Applicable to Upstream)";
                        public const string Tooltip = "";
                    }

                    public struct NumberofProcessSafetyObservation
                    {
                        public const string InternalName = "NumberofProcessSafetyObservation";
                        public const string DisplayName = "Number of Process Safety Observation";
                        public const string Tooltip = "";
                    }

                    public struct NumberofTrainingOverdueforHSECriticalPosition
                    {
                        public const string InternalName = "NumberofTrainingOverdueforHSECriticalPosition";
                        public const string DisplayName = "Number of Training Overdue for HSE Critical Position";
                        public const string Tooltip = "";
                    }

                    public struct EmergencyResponseDrillExerciserelatedtoMAH
                    {
                        public const string InternalName = "EmergencyResponseDrillExerciserelatedtoMAH";
                        public const string DisplayName = "Emergency Response Drill/Exercise related to Major Accident Hazard (MAH)";
                        public const string Tooltip = "";
                    }

                    public struct UnstaffedHSECriticalPosition
                    {
                        public const string InternalName = "UnstaffedHSECriticalPosition";
                        public const string DisplayName = "Unstaffed HSE Critical Position";
                        public const string Tooltip = "";
                    }

                    public struct PrimaryWellBarrierFailure
                    {
                        public const string InternalName = "PrimaryWellBarrierFailure";
                        public const string DisplayName = "Primary Well Barrier Failure";
                        public const string Tooltip = "";
                    }

                    public struct LossofPrimaryContainmentWellsonly
                    {
                        public const string InternalName = "LossofPrimaryContainmentWellsonly";
                        public const string DisplayName = "Loss of Primary Containment (Wells only)";
                        public const string Tooltip = "";
                    }

                    public struct FailureofaSecondaryWellBarrierElement
                    {
                        public const string InternalName = "FailureofaSecondaryWellBarrierElement";
                        public const string DisplayName = "Failure of a Secondary Well Barrier Element during Initial Verification or Ongoing Monitoring";
                        public const string Tooltip = "";
                    }

                    public struct WellsControlDrills
                    {
                        public const string InternalName = "WellsControlDrills";
                        public const string DisplayName = "Wells Control Drills";
                        public const string Tooltip = "";
                    }

                    public struct PercentageofWellControlCertificationCompliance
                    {
                        public const string InternalName = "PercentageofWellControlCertificationCompliance";
                        public const string DisplayName = "Percentage of Well Control Certification Compliance";
                        public const string Tooltip = "";
                    }

                    public struct WellBarrierVerification
                    {
                        public const string InternalName = "WellBarrierVerification";
                        public const string DisplayName = "Well Barrier Verification";
                        public const string Tooltip = "";
                    }

                    public struct DeviationstoWellPerformanceStandards
                    {
                        public const string InternalName = "DeviationstoWellPerformanceStandards";
                        public const string DisplayName = "Deviations to Well Performance Standards";
                        public const string Tooltip = "";
                    }

                    public struct PorePressurePrediction
                    {
                        public const string InternalName = "PorePressurePrediction";
                        public const string DisplayName = "Pore Pressure Prediction";
                        public const string Tooltip = "";
                    }

                    public struct WellsHealthiness
                    {
                        public const string InternalName = "WellsHealthiness";
                        public const string DisplayName = "Wells Healthiness";
                        public const string Tooltip = "";
                    }

                    public struct WellsPreventiveMaintenance
                    {
                        public const string InternalName = "WellsPreventiveMaintenance";
                        public const string DisplayName = "Wells Preventive Maintenance (PM)";
                        public const string Tooltip = "";
                    }

                    public struct WellsCorrectiveMaintenance
                    {
                        public const string InternalName = "WellsCorrectiveMaintenance";
                        public const string DisplayName = "Wells Corrective Maintenance (CM)";
                        public const string Tooltip = "";
                    }

                    public struct WellsinOperationunderDeviationofStandard
                    {
                        public const string InternalName = "WellsinOperationunderDeviationofStandard";
                        public const string DisplayName = "Wells in Operation under Deviation of Standard";
                        public const string Tooltip = "";
                    }

                    public struct NumberofNewTechnologyofWellIntegrityBeingApplied
                    {
                        public const string InternalName = "NumberofNewTechnologyofWellIntegrityBeingApplied";

                        public const string DisplayName =
                            "Number of New Technology of Well Integrity Being Applied (Including Data Acquisition)";
                        public const string Tooltip = "";
                    }

                    public struct NumberofSafetyCriticalPreventiveMaintenanceSCPMOverdue
                    {
                        public const string InternalName = "NumberofSafetyCriticalPreventiveMaintenanceSCPMOverdue";
                        public const string DisplayName = "Number of Safety Critical Preventive Maintenance (SCPM) Overdue";
                        public const string Tooltip =
                            "Number overdue:<br/>The total number of Safety Critical Preventive Maintenance (SCPM) work orders outstanding beyond Original Latest Allowed Completion Date (OLACD) during the quarter including all previous quarters.";
                    }

                    public struct TotalSCPMworkorder
                    {
                        public const string InternalName = "TotalSCPMworkorder";
                        public const string DisplayName = "Total SCPM work order";
                        public const string Tooltip = "";
                    }

                    public struct PercentageofSCPM
                    {
                        public const string InternalName = "PercentageofSCPM";
                        public const string DisplayName = "Percentage of SCPM";
                        public const string Tooltip =
                            "Percentage overdue:<br/>The total number of Safety critical Preventive Maintenance (SCPM) work orders outstanding beyond their Original Latest Allowed Completion Date (OLACD) during the quarter including all previous quarters divided by the total number of Safety Critical Preventive Maintenance (SCPM) work orders in that quarter.";
                    }

                    public struct NumberofSafetyCriticalCorrectiveMaintenanceSCCMOverdue
                    {
                        public const string InternalName = "NumberofSafetyCriticalCorrectiveMaintenanceSCCMOverdue";
                        public const string DisplayName = "Number of Safety Critical Corrective Maintenance (SCCM) Overdue";
                        public const string Tooltip =
                            "Number overdue:<br/>The total number of Safety Critical Corrective Maintenance (SCCM) work orders outstanding beyond Original Latest Allowed Completion Date (OLACD) during the quarter including all previous quarters.";
                    }

                    public struct TotalSCCMworkorder
                    {
                        public const string InternalName = "TotalSCCMworkorder";
                        public const string DisplayName = "Total SCCM work order";
                        public const string Tooltip = "";
                    }

                    public struct PercentageofSCCMOverdue
                    {
                        public const string InternalName = "PercentageofSCCMOverdue";
                        public const string DisplayName = "Percentage of SCCM Overdue";
                        public const string Tooltip =
                            "Percentage overdue:<br/>The total number of Safety Critical Corrective Maintenance (SCCM) work orders outstanding beyond their Original Latest Allowed Completion Date (OLACD) during the quarter including all previous quarters divided by the total number of facilities Safety Critical Corrective Maintenance (SCPM) work orders in that quarter.";
                    }

                    public struct AlarmRateperHourperConsole
                    {
                        public const string InternalName = "AlarmRateperHourperConsole";
                        public const string DisplayName = "Alarm Rate per Hour per Console";
                        public const string Tooltip = "The number of alarms per hour per console.";
                    }

                    public struct OverdueTemporaryMOCEngineeringMOConly
                    {
                        public const string InternalName = "OverdueTemporaryMOCEngineeringMOConly";
                        public const string DisplayName = "Overdue Temporary MOC (Engineering MOC only)";
                        public const string Tooltip =
                            "The number of occurrence of temporary management of change (MOC) which had passed the expiry date in that month. A temporary MOC e.g. temporary connections, addition, and deletion, rearrangements of hardware of software in a process facility and non-standard repairs like clamping. Applicable to Engineering MOC (EMOC) only.";
                    }

                    public struct BypassedSafetyCriticalEquipmentSCE
                    {
                        public const string InternalName = "BypassedSafetyCriticalEquipmentSCE";
                        public const string DisplayName = "Bypassed Safety Critical Equipment (SCE)";
                        public const string Tooltip =
                            "The total number of SCE bypassed including deactivated/disarmed /defeated as per PTS 60.2212 Bypassing of Safety Critical Equipment.";
                    }

                    public struct InstrumentedProtectiveFunctionIPFFailedtoDanger
                    {
                        public const string InternalName = "InstrumentedProtectiveFunctionIPFFailedtoDanger";
                        public const string DisplayName = "Instrumented Protective Function(IPF) Failed to Danger";
                        public const string Tooltip =
                            "The number of occurrence when IPF system that is not activated during testing and/or actual demand. <br/><b>Instrumented Protective Function (IPF)</b><br/>A function comprising the Initator function. Logic Solver function and Final Element function for the purpose of preventing or militating Hazardous Situations (Definition from PTS 32.80.10.30 Instrumented protective System). IPF are actions taken by a SIS to bring the process or equipment under control to safe state<br/><b>Safety Instrumented System (SIS)</b><br/>Safety instrumented systems (SIS) consists of the instrumentation or controls that are installed for the purpose of mitigating the hazard or bringing the process to a safe state in the event of a process upset. A SIS is used for any process in which the process hazards analysis (PHA) has determined that the mechanical integrity of the process equipment, the process control, and other protective equipment are insufficient to mitigate the potential hazard (Definition from IEC 61508).";
                    }

                    public struct FixedGasDetectorsFailedtoDanger
                    {
                        public const string InternalName = "FixedGasDetectorsFailedtoDanger";
                        public const string DisplayName = "Fixed Gas Detectors Failed to Danger";
                        public const string Tooltip =
                            "Percentage of fixed gas detectors that is not activated during testing and/or actual demand.";
                    }

                    public struct ReliefValveRVFailedonDemand
                    {
                        public const string InternalName = "ReliefValveRVFailedonDemand";
                        public const string DisplayName = "Relief Valve(RV) Failed on Demand";
                        public const string Tooltip =
                            "The total number of relief valves that are not activated at the set pressure during the normal operation or in case of any emergency/abnormal process conditions.";
                    }

                    public struct SafeOperatingLimitExcursion
                    {
                        public const string InternalName = "SafeOperatingLimitExcursion";
                        public const string DisplayName = "Safe Operating Limit Excursion";
                        public const string Tooltip =
                            "The total number of occurrences when critical operating parameters have crossed the defined safe operating limits at the end of each month.<br/>The excursion covers the defined limits of variables such as the range of allowable volumetric rates, temperatures, pressures, vessel levels, fluid constituent levels, ratios, rotating machinery vibration levels, etc.";
                    }

                    public struct TotalDistanceDrivenkm
                    {
                        /* Land Transport Safety */
                        public const string InternalName = "TotalDistanceDrivenkm";
                        public const string DisplayName = "Total Distance Driven (km)";
                        public const string Tooltip = "";
                    }

                    public struct TotalNumberofFatalVehiclesAccidents
                    {
                        public const string InternalName = "TotalNumberofFatalVehiclesAccidents";
                        public const string DisplayName = "Total Number of Fatal Vehicles Accidents";
                        public const string Tooltip = "";
                    }

                    public struct FatalVehicleAccidentRate
                    {
                        public const string InternalName = "FatalVehicleAccidentRate";
                        public const string DisplayName = "Fatal Vehicle Accident Rate (FVAR)";
                        public const string Tooltip =
                            "It is a calculated number based on total number of reportable fatality due to vehicle accidents per one million kilometers driven distance as defined in PTS 90.2401 Land Transport Safety Guiding Principles, Minimum Standards and Key Performance Indicators, September 2010.<br/>Vehicle: A powered multi-wheeled unit (e.g. light vehicle, car, bus, tractor, heavy goods vehicle, truck mounted crane, road duty forklift truck, motor-cycle, road grader etc.) including any unit under tow (e.g. trailer, caravan, mobile generator.)<br/>Kilometers: All 'Work Related' kilometers traveled on land by a company owned, leased or hired vehicle which is driven by staff or contractor.";
                    }

                    public struct TotalNumberofSeriousVehicleAccidents
                    {
                        public const string InternalName = "TotalNumberofSeriousVehicleAccidents";
                        public const string DisplayName = "Total Number of Serious Vehicle Accidents";
                        public const string Tooltip = "";
                    }

                    public struct SeriousVehicleAccidentRateSVAR
                    {
                        public const string InternalName = "SeriousVehicleAccidentRateSVAR";
                        public const string DisplayName = "Serious Vehicle Accident Rate (SVAR)";
                        public const string Tooltip =
                            "It is a calculated based on number serious* vehicle accidents per one million kilometers driven.<br/>*serious vehicle Incident as defined in PTS 60.2401: Land Transport Safety Guiding Principles, Minimum Standards and Key performance Indicators, September 2010<br/>Vehicle: A powered multi-wheeled unit (e.g. light vehicle, car, bus, tractor, heavy goods vehicle, truck mounted crane, road duty forklift truck, motor-cycle, road grader etc.) including any unit under tow (e.g. trailer, caravan, mobile generator).";
                    }

                    public struct TotalNumberofVehicleAccidents
                    {
                        public const string InternalName = "TotalNumberofVehicleAccidents";
                        public const string DisplayName = "Total Number of Vehicle Accidents";
                        public const string Tooltip =
                            "It is a calculated based on total number vehicle accidents per one million kilometers driven.<br/>Vehicle: A powered multi-wheeled unit (e.g. light vehicle, car, bus, tractor, heavy goods vehicle, truck mounted crane, road duty forklift truck, motor-cycle, road grader etc.) including any unit under tow (e.g. trailer, caravan, mobile generator.)<br/>Kilometers: All 'Work Related' kilometers traveled on land by a company owned, leased or hired vehicle which is driven by staff or contractor.";
                    }

                    public struct TotalVehicleAccidentRate
                    {
                        public const string InternalName = "TotalVehicleAccidentRate";
                        public const string DisplayName = "Total Vehicle Accident Rate (TVAR)";
                        public const string Tooltip =
                            "It is a calculated based on total number vehicle accidents per one million kilometers driven.";
                    }

                    public struct UnsafeAct
                    {
                        public const string InternalName = "UnsafeAct";
                        public const string DisplayName = "Unsafe Act";
                    }

                    public struct UnsafeCondition
                    {
                        public const string InternalName = "UnsafeCondition";
                        public const string DisplayName = "Unsafe Condition";
                    }

                    public struct TotalUnsafe
                    {
                        public const string InternalName = "TotalUnsafe";
                        public const string DisplayName = "Total Unsafe";
                    }

                    public struct NoofZeroToleranceRulesviolationsreported
                    {
                        /* Behavioural Safety */
                        public const string InternalName = "NoofZeroToleranceRulesviolationsreported";
                        public const string DisplayName = "No. of Zero Tolerance Rules violations reported";
                        public const string Tooltip =
                            "ZeTo stands for Zero Tolerance, a principle to ensure all activities are carried out in a safe manner and any non-compliance is not tolerated. It must be complied with at all times by all staff and contractors. Below is the list of ZeTo rules:<p>1. Work with a valid work permit (PTW) required by the job</p><p>2. Verify energy isolation before starting work</p><p>3. Obtain authorization before overriding or disabling or safety critical equipment</p><p>4. Obtain authorization before entering a confined space</p><p>5. Protect yourself against a fall when working at height</p><p>6. Use yourself against a fall when working at height</p><p>7. Use the correct personal protective equipment (PPE) when handling hazardous chemicals</p><p>8. Obtain authorization before excavation or entering a trench</p><p>9. Do not position yourself under a suspended load</p><p>10. Do not smoke outside designated areas or bring potential ignition sources into process areas without authorization</p><p>11. Do not use your mobile phone/ walkie-talkie while driving, follow the speed limit and use your seat belt</p>";

                        /* Specified */
                        public const string NoofZeroToleranceRulesviolationsreportedCompany =
                            "NoofZeroToleranceRulesviolationsreportedCompany";
                        public const string NoofZeroToleranceRulesviolationsreportedContractor =
                            "NoofZeroToleranceRulesviolationsreportedContractor";
                    }

                    public struct Noofviolationsinvestigated
                    {
                        public const string InternalName = "Noofviolationsinvestigated";
                        public const string DisplayName = "No. of violations investigated";
                        public const string Tooltip = "";
                    }

                    public struct Noofconfirmedviolations
                    {
                        public const string InternalName = "Noofconfirmedviolations";
                        public const string DisplayName = "No. of confirmed violations";
                        public const string Tooltip = "";
                    }

                    public struct Noofconsequencemanagementtaken
                    {
                        public const string InternalName = "Noofconsequencemanagementtaken";
                        public const string DisplayName = "No. of consequence management taken";
                        public const string Tooltip = "";
                    }

                    public struct TotalRecordableOccupationalIllnessTROI
                    {
                        /* Industrial Hygiene & Occupational Health */
                        public const string InternalName = "TotalRecordableOccupationalIllnessTROI";
                        public const string DisplayName = "Total Recordable Occupational Illness (TROI)";
                        public const string Tooltip =
                            "An Occupational Illness is any work-related abnormal condition or disorder, other than an Injury, which is mainly caused by exposure to environmental factors associated with the employment.<br/>The Total Recordable Occupational Illness is the number of Occupational Illnesses";
                    }

                    public struct TotalRecordableOccupationalIllnessFrequency
                    {
                        public const string InternalName = "TotalRecordableOccupationalIllnessFrequency";
                        public const string DisplayName = "Total Recordable Occupational Illness Frequency";
                        public const string Tooltip =
                            "The Total Recordable Occupational Illness Frequency (TROIF) is the number of Occupational Illnesses per million man-hours.  Contractor occupational illness cases, when known, are to be separately recorded for internal PETRONAS HSE performance reporting (reporting to OPU, BU and Group HSE). Contractor Occupational Illnesses are to be excluded in the TROIF for external corporate reporting purposes (e.g. Corporate Sustainability Report).  Note: Occupational Illnesses must be investigated and diagnosed by Occupational Health practitioner and verified by respective Company Health Advisor.";
                    }

                    public struct ReportableOccupationalIllnessFrequencyStaff
                    {
                        public const string InternalName = "ReportableOccupationalIllnessFrequencyStaff";
                        public const string DisplayName = "Reportable Occupational Illness Frequency – Staff";
                    }

                    public struct ReportableOccupationalIllnessFrequencyContractor
                    {
                        public const string InternalName = "ReportableOccupationalIllnessFrequencyContractor";
                        public const string DisplayName = "Reportable Occupational Illness Frequency – Contractor";
                    }

                    public struct NoOfTROIStaff
                    {
                        public const string InternalName = "NoOfTROIStaff";
                        public const string DisplayName = "No of TROI Staff";
                    }
                    public struct NoOfTROIContractor
                    {
                        public const string InternalName = "NoOfTROIContractor";
                        public const string DisplayName = "No of TROI Contractor (#)";
                    }

                    public struct Numberofpositivescases
                    {
                        public const string InternalName = "Numberofpositivescases";
                        public const string DisplayName = "Number of positives cases";
                        public const string Tooltip = "";
                    }

                    public struct Totalatriskstaffincludedineachsurveillanceprogram
                    {
                        public const string InternalName = "Totalatriskstaffincludedineachsurveillanceprogram";
                        public const string DisplayName = "Total at risk staff included in each surveillance program";
                        public const string Tooltip =
                            "Number of workers who share a characteristic that causes each member to be susceptible to a particular event/ risk, such as exposure to a particular hazard.";
                    }

                    public struct PositiveMedicalSurveillanceResults
                    {
                        public const string InternalName = "PositiveMedicalSurveillanceResults";
                        public const string DisplayName = "Positive Medical Surveillance Results";
                        public const string Tooltip =
                            "Percentage of new cases with positive biological effect monitoring results per hundred of at-risk staff included in the surveillance program.";
                    }

                    public struct Numberofaccumulativetestingcompleted
                    {
                        public const string InternalName = "Numberofaccumulativetestingcompleted";
                        public const string DisplayName = "Number of accumulative testing completed";
                        public const string Tooltip =
                            "Percentage of new cases with positive biological effect monitoring results per hundred of at-risk staff included in the surveillance program.";
                    }

                    public struct NumberoftestingCompletedeachmonth
                    {
                        public const string InternalName = "NumberoftestingCompletedeachmonth";
                        public const string DisplayName = "Number of testing Completed";
                        public const string Tooltip = "";
                    }

                    public struct Numberoftestingunplannedfrompreviousyear
                    {
                        public const string InternalName = "Numberoftestingunplannedfrompreviousyear";
                        public const string DisplayName = "Number of testing unplanned from previous year";
                        public const string Tooltip = "";
                    }

                    public struct Numberoftestingplannedforayear
                    {
                        public const string InternalName = "Numberoftestingplannedforayear";
                        public const string DisplayName = "Number of testing planned for a year";
                        public const string Tooltip = "";
                    }

                    public struct MedicalSurveillanceplanned
                    {
                        public const string InternalName = "MedicalSurveillanceplanned";
                        public const string DisplayName = "Medical Surveillance (planned)";
                        public const string Tooltip =
                            "The planned periodic screening of a defined population for a specific disease or for biological markers of disease for which the population is, or may be, at risk from their exposure to specific health hazards. For the purpose of the KPI, the screening is limited to biological and biological effects monitoring and periodic medical examination.";
                    }

                    public struct MedicalSurveillance
                    {
                        public const string InternalName = "MedicalSurveillance";
                        public const string DisplayName = "Medical Surveillance";
                        public const string Tooltip = "";
                    }

                    public struct Numberoftestingsunplannedforayear
                    {
                        public const string InternalName = "Numberoftestingsunplannedforayear";
                        public const string DisplayName = "Number of testing unplanned for a year";
                        public const string Tooltip = "";
                    }

                    public struct MedicalSurveillanceunplanned
                    {
                        public const string InternalName = "MedicalSurveillanceunplanned";
                        public const string DisplayName = "Medical Surveillance (unplanned)";
                        public const string Tooltip =
                            "The unplanned periodic screening of a defined population for a specific disease or for biological markers of disease for which the population is, or may be, at risk from their exposure to specific health hazards. For the purpose of the KPI, the screening is limited to biological and biological effects monitoring and periodic medical examination.";
                    }

                    public struct MedicalSurveillanceNoise
                    {
                        public const string InternalName = "MedicalSurveillanceNoise";
                        public const string DisplayName = "Medical Surveillance (Noise) (%)";
                    }

                    public struct MedicalSurveillanceChemical
                    {
                        public const string InternalName = "MedicalSurveillanceChemical";
                        public const string DisplayName = "Medical Surveillance (Chemical) (%)";
                    }

                    public struct Noofriskedstaffundergomedicalsurveillancefornoise
                    {
                        public const string InternalName = "Noofriskedstaffundergomedicalsurveillancefornoise";
                        public const string DisplayName = "No of risked staff undergo medical surveillance for noise (#)";
                    }

                    public struct Noofnoisemedicalsurveillanceplanned
                    {
                        public const string InternalName = "Noofnoisemedicalsurveillanceplanned";
                        public const string DisplayName = "No of noise medical surveillance planned (#)";
                    }

                    public struct Noofriskedstaffundergomedicalsurveillanceforchemical
                    {
                        public const string InternalName = "Noofriskedstaffundergomedicalsurveillanceforchemical";
                        public const string DisplayName = "No of risked staff undergo medical surveillance for chemical (#)";
                    }

                    public struct Noofchemicalmedicalsurveillanceplanned
                    {
                        public const string InternalName = "Noofchemicalmedicalsurveillanceplanned";
                        public const string DisplayName = "No of chemical medical surveillance planned (#)";
                    }

                    public struct PositiveMedicalSurveillanceResultsNoise
                    {
                        public const string InternalName = "PositiveMedicalSurveillanceResultsNoise";
                        public const string DisplayName = "Positive Medical Surveillance Results (Noise) (%)";
                    }

                    public struct Noofstaffpositivemedicalsurveillancefornoise
                    {
                        public const string InternalName = "NoOfStaffPositiveMedicalSurveillanceForNoise";
                        public const string DisplayName = "No of staff positive medical surveillance for noise (#)";
                    }

                    public struct Noofnoisemedicalsurveillancecompleted
                    {
                        public const string InternalName = "NoOfNoiseMedicalSurveillancecompleted";
                        public const string DisplayName = "No of noise medical surveillance completed (#)";
                    }

                    public struct PositiveMedicalSurveillanceResultsChemical
                    {
                        public const string InternalName = "PositiveMedicalSurveillanceResultsChemical";
                        public const string DisplayName = "Positive Medical Surveillance Results (Chemical) (%)";
                    }

                    public struct Noofstaffpositivemedicalsurveillanceforchemical
                    {
                        public const string InternalName = "NoOfStaffPositiveMedicalSurveillanceForChemical";
                        public const string DisplayName = "No of staff positive  medical surveillance for chemical (#)";
                    }

                    public struct Noofchemicalmedicalsurveillanceconducted
                    {
                        public const string InternalName = "NoOfChemicalMedicalSurveillanceConducted";
                        public const string DisplayName = "No of chemical medical surveillance conducted (#)";
                    }

                    public struct NoofactualFTWconducted
                    {
                        public const string InternalName = "NoofactualFTWconducted";
                        public const string DisplayName = "No of actual FTW conducted (#)";
                    }

                    public struct NoofFTWplanned
                    {
                        public const string InternalName = "NoofFTWplanned";
                        public const string DisplayName = "No of FTW planned (#)";
                    }

                    public struct SubstanceMisuseTestingStafftested
                    {
                        public const string InternalName = "SubstanceMisuseTestingStaffTested";
                        public const string DisplayName = "Substance Misuse Testing (Staff) tested (#)";
                    }

                    public struct Nooftestingplanned
                    {
                        public const string InternalName = "NoOfTestingPlanned";
                        public const string DisplayName = "No of testing planned (#)";
                    }

                    public struct NoMROPositiveStaff
                    {
                        public const string InternalName = "NoMROPositiveStaff";
                        public const string DisplayName = "No MRO Positive (Staff)  (#)";
                    }

                    public struct Noofexposuremonitoringconducted
                    {
                        public const string InternalName = "NoOfExposureMonitoringsConducted";
                        public const string DisplayName = "No of  exposure monitoring conducted (#)";
                    }

                    public struct Totalnoofmonitoringplanned
                    {
                        public const string InternalName = "TotalNoOfMonitoringPlanned";
                        public const string DisplayName = "Total no. of monitoring planned (#)";
                    }

                    public struct NoOverExposuretoHealthHazardsFromIHExposureMonitoring
                    {
                        public const string InternalName = "NoOverExposureToHealthHazardsFromIHExposureMonitoring";
                        public const string DisplayName = "No. Over Exposure to Health Hazards From IH Exposure Monitoring ";
                    }

                    public struct NoofPEMsamples
                    {
                        public const string InternalName = "NoOfPEMSamples";
                        public const string DisplayName = "No of PEM samples";
                    }

                    public struct HealthRiskAssessmentConducted
                    {
                        public const string InternalName = "HealthRiskAssessmentConducted";
                        public const string DisplayName = "Health Risk Assessment Conducted (%)";
                    }

                    public struct NoofHRAconducted
                    {
                        public const string InternalName = "NoOfHRAConducted";
                        public const string DisplayName = "No of HRA conducted (#)";
                    }

                    public struct NoofHRAplanned
                    {
                        public const string InternalName = "NoOfHRAPlanned";
                        public const string DisplayName = "No of HRA planned (#)";
                    }

                    public struct Quantityofwaterreusedrecyclem3
                    {
                        public const string InternalName = "Quantityofwaterreusedrecyclem3";
                        public const string DisplayName = "Quantity of water reused/recycle (m3)";
                    }

                    public struct Totalfreshwaterdemandm3
                    {
                        public const string InternalName = "Totalfreshwaterdemandm3";
                        public const string DisplayName = "Total fresh water demand (m3)";
                    }

                    public struct TotalVolumeofWaterRecylced
                    {
                        public const string InternalName = "TotalVolumeofWaterRecylced";
                        public const string DisplayName = "Total Volume of Water Recylced";
                    }

                    public struct ActualNumberofstaffassessed
                    {
                        public const string InternalName = "ActualNumberofstaffassessed";
                        public const string DisplayName = "Actual Number of staff assessed";
                        public const string Tooltip = "";
                    }

                    public struct TotalstaffidentifiedtoundergomandatoryFTW
                    {
                        public const string InternalName = "TotalstaffidentifiedtoundergomandatoryFTW";
                        public const string DisplayName = "Total staff identified to undergo mandatory FTW";
                        public const string Tooltip = "";
                    }

                    public struct FitnesstoWorkAssessment
                    {
                        public const string InternalName = "FitnesstoWorkAssessment";
                        public const string DisplayName = "Fitness to Work (FTW) Assessment";
                        public const string Tooltip = "Percentage of mandatory FTW assessment carried out for at-risk staff versus planned.";
                        public const string OtherTooltip = "";
                    }

                    public struct Numberofpersonneltested
                    {
                        public const string InternalName = "Numberofpersonneltested";
                        public const string DisplayName = "Number of personnel tested";
                        public const string Tooltip = "";
                    }

                    public struct Plannedpopulation
                    {
                        public const string InternalName = "Plannedpopulation";
                        public const string DisplayName = "Planned population";
                        public const string Tooltip = "";
                    }

                    public struct DrugTesting
                    {
                        public const string InternalName = "DrugTesting";
                        public const string DisplayName = "Drug Testing";
                        public const string Tooltip =
                            "Percentage of random drug testing done among staff versus target population.";
                    }

                    public struct IndustrialHygieneExposureMonitoringCompleted
                    {
                        public const string InternalName = "IndustrialHygieneExposureMonitoringCompleted";
                        public const string DisplayName = "Industrial Hygiene Exposure Monitoring Completed";
                        public const string Tooltip = "";
                    }

                    public struct OverExposuretoHealthHazardsfromIndustrialHygieneExposureMonitoring
                    {
                        public const string InternalName =
                            "OverExposuretoHealthHazardsfromIndustrialHygieneExposureMonitoring";
                        public const string DisplayName =
                            "Over Exposure to Health Hazards from Industrial Hygiene Exposure Monitoring";
                        public const string Tooltip = "";
                    }

                    public struct Numberofexposuremonitoringconducted
                    {
                        public const string InternalName = "Numberofexposuremonitoringconducted";
                        public const string DisplayName = "Number of exposure monitoring's conducted";
                        public const string Tooltip = "";
                    }

                    public struct Totalnumberofmonitoringplanned
                    {
                        public const string InternalName = "Totalnumberofmonitoringplanned";
                        public const string DisplayName = "Total number of monitoring's planned";
                        public const string Tooltip = "";
                    }

                    public struct OccupationalHealthExposureMonitoringCompleted
                    {
                        public const string InternalName = "OccupationalHealthExposureMonitoringCompleted";
                        public const string DisplayName = "Occupational Health Exposure Monitoring Completed";
                        public const string Tooltip =
                            "Percentage of personal exposure monitoring conducted over the reporting period.";
                    }

                    public struct CompletionofPlannedHRAVersusActual
                    {
                        public const string InternalName = "CompletionofPlannedHRAVersusActual";
                        public const string DisplayName = "Completion of Planned HRA Versus Actual";
                        public const string Tooltip = "";
                    }

                    public struct CompletionofPlannedActualExposureMonitoring
                    {
                        public const string InternalName = "CompletionofPlannedActualExposureMonitoring";
                        public const string DisplayName =
                            "Completion of Planned Actual Exposure Monitoring (include all health hazard)";
                        public const string Tooltip = "";
                    }

                    public struct CompletionofPlannedHealthSurveillance
                    {
                        public const string InternalName = "CompletionofPlannedHealthSurveillance";
                        public const string DisplayName = "Completion of Planned Health Surveillance";
                        public const string Tooltip = "";
                    }

                    public struct MajorSpill
                    {
                        /* Environment Tab */
                        public const string InternalName = "MajorSpill";
                        public const string DisplayName = "Major Spill (Oil/ Hydrocarbon/ Chemical)";
                        public const string Tooltip =
                            "Total count of major Oil/ Hydrocarbon/ Chemical (excluding gaseous releases) spills to the environment.<br/>Major Oil/ Hydrocarbon/ Chemical spills to the environment: Spills quantity greater or equal to the Tier 1 threshold including road tanker spillage to the environment.<br/>Total quantity of major Oil/ Hydrocarbon/ Chemical spills release to the environment per incident.";
                    }

                    public struct MinorSpill
                    {
                        public const string InternalName = "MinorSpill";
                        public const string DisplayName = "Minor Spill (Oil/ Hydrocarbon/ Chemical)";
                        public const string Tooltip =
                            "Total count of minor Oil/ Hydrocarbon/ Chemical (excluding gaseous releases) spills to the environment.<br/>Minor Oil/ Hydrocarbon/ Chemical spills to the environment: Spills quantity less than the Tier 1 threshold including road tanker spillage to the environment.<br/>Total quantity of minor Oil/ Hydrocarbon/ Chemical spills release to the environment per incident.";
                    }

                    public struct FreshWaterWithdrawn
                    {
                        public const string InternalName = "FreshWaterWithdrawn";
                        public const string DisplayName = "Fresh Water Withdrawn";
                        public const string Tooltip =
                            "The sum of all fresh water drawn into OPU's boundary from the following sources (whichever applicable) for any use:<p>a. Surface water (i.e.: lakes, ponds, rivers and wetlands)</p><p>b. Groundwater</p><p>c. Municipal supply (including potable water purchased from other industries, i.e.: SATU, LAKU)</p><p>d. Rainwater harvesting</p><p>e. Purchased steam</p><p>f. Purchased cooling water</p><p>g. Purchased demin water</p><p>h. Purchased raw water (i.e.: BAKIPC, IUF)</p>";
                    }

                    public struct PercentageAndTotalVolume
                    {
                        public const string InternalName = "PercentageAndTotalVolume";
                        public const string DisplayName = "Percentage and Total Volume of Water Recycled and Reused (%)";
                        public const string Tooltip =
                            "The Total Recycled and Reused water as percentage of Total Freshwater Withdrawn";
                    }

                    public struct EnergyUse
                    {
                        public const string InternalName = "EnergyUse";
                        public const string DisplayName = "Energy Use (GJ)";
                        public const string Tooltip =
                            "<p>1. Direct energy: Amount of primary energy consumed by respective OPUs. Primary source of energy refers to the energy content of the hydrocarbon fuels or other sources used to produce the energy that is ultimately consumed by OPU's.</p><p>2. Indirect energy: Energy that is produced outside &quot;PETRONAS organized boundary&quot; that is purchased and consumed by the OPU (E.g.: Grid electricity, steam, heat or cooling energy from utility company). The primary source of energy could be from fossil fuel or other sources. Energy purchased from PETRONAS operated facilities (e.g. CUF) should not be categorized as &quot;indirect energy&quot;</p><p>3. Exported energy: Energy sold or otherwise exported from PETRONAS OPU to non-PETRONAS operated facilities. This may applicable to energy generating OPU's (e.g. CUF, Power Plants).</p><p>4. Energy old to OPU's operated by PETRONAS should not be categorized as &quot;exported energy&quot;</p><p>5. Total energy consumption by primary source: The summation of direct and indirect energy consumption minus the exported energy.</p><p>6. Total energy consumption by primary source: The summation of direct and indirect energy consumption minus the exported energy.</p><p>7. Fleet fuel consumption: Fuel consumption by fleet vehicles that are operated by the OPU, such as rail cars, tanker trucks, ships, and barges.</p>";
                    }

                    public struct SOxEmissionLoading
                    {
                        public const string InternalName = "SOxEmissionLoading";
                        public const string DisplayName = "SOx Emission Loading (MT)";
                        public const string Tooltip =
                            "Total weight of SO<sub>x</sub> emitted from operating site regardless of quantity as per PTS 60.3309 Air Emission Management Guideline, April 2012.";
                    }

                    public struct NOxEmissionLoading
                    {
                        public const string InternalName = "NOxEmissionLoading";
                        public const string DisplayName = "NOx Emission Loading (MT)";
                        public const string Tooltip =
                            "Total weight of NO<sub>x</sub> emitted from operating site regardless of quantity as per PTS 60.3309 Air Emission Management Guideline, April 2012.";
                    }

                    public struct QuantityOfHazardousWasteDisposed
                    {
                        public const string InternalName = "QuantityOfHazardousWasteDisposed";
                        public const string DisplayName = "Quantity of Hazardous Waste Disposed (MT)";
                        public const string Tooltip =
                            "Total hazardous waste disposed by OPU is the quantity disposed to a final disposal facility only. The quantity reported as &quot;disposed&quot; shall not include:<ul style='list-style-type: disc;'><li>Quantities sent to recycling and recovery facilities.</li><li>Quantities being stored onsite i.e. the quantity yet to be disposed within the reporting period.</li></ul>";
                    }

                    public struct TotalHazardousWaste
                    {
                        public const string InternalName = "TotalHazardousWaste";
                        public const string DisplayName = "Total Hazardous Waste (MT)";
                        public const string Tooltip = "";
                    }

                    public struct RatioOfHazardousWasteDisposed
                    {
                        public const string InternalName = "RatioOfHazardousWasteDisposed";
                        public const string DisplayName = "Ratio of Hazardous Waste (HW) Disposed";
                        public const string Tooltip =
                            "The ratio of the total hazardous waste disposed over the total hazardous waste generated.";
                    }

                    public struct EffluentPollutionLoadingCOD
                    {
                        public const string InternalName = "EffluentPollutionLoadingCOD";
                        public const string DisplayName = "Effluent Pollution Loading-COD (MT)";
                        public const string Tooltip =
                            "Total Chemical Oxygen Demand (COD) loading is the mass of the COD in the effluent being discharged over a fixed period. It should be for the total loading, including off specification periods.";
                    }

                    public struct EffluentPollutionLoadingOilGrease
                    {
                        public const string InternalName = "EffluentPollutionLoadingOilGrease";
                        public const string DisplayName = "Effluent Pollution Loading – Oil & Grease (MT)";
                        public const string Tooltip =
                            "Total oil and grease loading is the mass of the oil and grease in the effluent being discharged over a fixed period. It should be for the total loading, including off specification periods.";
                    }

                    public struct VolatileOrganicCompounds
                    {
                        public const string InternalName = "VolatileOrganicCompounds";
                        public const string DisplayName = "Volatile Organic Compounds (VOCs)";
                        public const string Tooltip = "";
                    }

                    public struct Flaring
                    {
                        public const string InternalName = "Flaring";
                        public const string DisplayName = "Flaring";
                        public const string Tooltip = "";
                    }

                    public struct PercentageWaterDemand
                    {
                        public const string InternalName = "PercentageOfWaterDemand";
                        public const string DisplayName = "Percentage Of WaterDemand";
                        public const string Tooltip = "";
                    }

                    public struct Venting
                    {
                        public const string InternalName = "Venting";
                        public const string DisplayName = "Venting";
                        public const string Tooltip = "";
                    }

                    public struct Combustion
                    {
                        public const string InternalName = "Combustion";
                        public const string DisplayName = "Combustion";
                        public const string Tooltip = "";
                    }

                    public struct AcidGasRemoval
                    {
                        public const string InternalName = "AcidGasRemoval";
                        public const string DisplayName = "Acid Gas Removal";
                        public const string Tooltip = "";
                    }

                    public struct IndirectEmissionsPurchasedEnergy
                    {
                        public const string InternalName = "IndirectEmissionsPurchasedEnergy";
                        public const string DisplayName = "Indirect Emissions-Purchased Energy";
                        public const string Tooltip = "";
                    }

                    public struct Others
                    {
                        public const string InternalName = "Others";
                        public const string DisplayName = "Others";
                        public const string Tooltip = "";
                    }

                    public struct TotalGHGemission
                    {
                        public const string InternalName = "TotalGHGemission";
                        public const string DisplayName = "Total GHG emission";
                        public const string Tooltip = "";
                    }
                }
            }

            #endregion

            #endregion

            #region Integration

            public struct InjuryIllnessType
            {
                public const string Fatality = "Fatality";
                public const string Road = "Road";
                public const string PermanentTotalDisability = "Permanent Total Disability (PTD)";
                public const string PermanentPartialDisability = "Permanent Partial Disability (PPD)";
                public const string LostWorkDayCase = "Lost Workday Case (LWC)";
                public const string RestrictedWorkDayCase = "Restricted Work Case (RWC)";
                public const string MedicalTreatmentCase = "Medical Treatment Case (MTC)";
            }

            #endregion

            #region Common constants of Performance

            public struct UpstreamPerformanceConfiguration
            {
                public const string GenerateDailyPerformanceRunTime = "GenerateDailyPerformanceRunTime";
                public const string GenerateDailyHSEHighlightRunTime = "GenerateDailyHSEHighlightRunTime";
                public const string AutoSubmitDailyReportRunTime = "AutoSubmitDailyReportRunTime";
                public const string GenerateReportSpecificRunTime = "GenerateReportSpecificRunTime";
                public const string UpstreamPerformanceTenant = "UpstreamPerformanceTenant";
                public const string UpstreamPerformanceCentralLocation = "UpstreamPerformanceCentralLocation";
                public const string SystemUser = "SystemUser";
            }

            public struct PerformanceFacilityReport
            {
                public const string PerformanceFacilityReportRevertRunTime = "PerformanceFacilityReportRevertRunTime";
            }

            // Location Type
            public const string Root = "Root";
            public const string FocalPerson = "Focal Person";
            public const string RcdFocalPerson = "RCD Focal Person";
            public const string Approver = "Approver";
            public const string Facility = "Facility";
            public const string Section = "Section";
            public const string NotAvailable = "N/A";

            public const string CentralReportMemberId = "6B002D53-69D8-4A1E-8F71-0103E2131E6B";

            #endregion

            public struct FormMode
            {
                public const string View = "View";
                public const string Create = "Create";
                public const string Edit = "Edit";
                public const string Details = "Details";
            }

            public struct DataFormat
            {
                public const string IntegerFormat = "IntegerFormat";
                public const string DecimalFormat = "DecimalFormat";
                public const string PercentageFormat = "PercentageFormat";
                public const string Decimal3Format = "Decimal3Format";
                public const string Decimal4Format = "Decimal4Format";
            }

            public struct FieldDataType
            {
                public const string Int = "Int";
                public const string Decimal = "Decimal";
                public const string Percentage = "Percentage";
                public const string Decimal3 = "Decimal3";
            }

            public struct LocationType
            {
                public const string OnShore = "Onshore";
                public const string OffShore = "Offshore";
                public const string RCD = "RCD";
                public static readonly string CombineLocationType = string.Format("{0}/{1}", OnShore, OffShore);
                public const string PlaceToRemove = " at Onshore location";
            }

            public struct FieldType
            {
                public const string Contractor = "Contractor";
                public const string Company = "Company";
                public const string PetronasStaff = "PETRONAS Staff";
            }

            public struct TypeOfNonCompliance
            {
                public const string Health = "Health";
                public const string Safety = "Safety";
                public const string Environment = "Environment";
                public const string Other = "Other";
            }

            public struct PerformanceReportStatus
            {
                // Facility Monthly Report
                public const string Na = "N/A";
                public const string Open = "Open";
                public const string Draft = "Draft";
                public const string PendingForReview = "Pending for Review";
                public const string PendingForEndorsement = "Pending For Endorsement";
                public const string PendingForApproval = "Pending For Approval";
                public const string Reverted = "Reverted";
                public const string Submitted = "Submitted";
                public const string Approved = "Approved";
                public const string Reviewed = "Reviewed";
                public const string PendingforVerification = "Pending for Verification";
                public static string PendingForCentralVerification = "Pending for Verification";
                public static string PendingForUpstreamApproval = "Pending for Approval";
            }

            public struct ReportNoFormat
            {
                public const string MonthlyReport = "MTH-{0}-{1}-{2}";
                public const string DailyReport = "DY-{0}-{1}";
            }

            public struct EmailTemplate
            {
                public const string FacilityReportPendingSubmission = "Hse Performance_Facility Report Pending Submission";
                public const string RCDReportReadyForReview = "Hse Performance_RCD Report is ready for review";
                public const string FacilityReportModifiedByAdministrator = "Hse Performance_Facility Report has been modified by administrator";
            }

            public struct FacilityReportTab
            {
                public const string HSE = "HSE";
                public const string PSM = "PSM";
            }
        }

        public struct System
        {
            public const string AutoSetTo = "Auto-set to";
            public const string AutoSet = "Auto-set";
            public const string AutoPopulated = "<Auto-Populated>";
            public const string SystemAutoSetBasedPremiseNameSelected = "(System Auto-set based on Premise Name selected)";
            public const string SystemGenerated = "(System generated)";
            public const string SystemGeneratedOnSave = "(System auto-generated upon save)";
            public const string SystemGeneratedOnCreating = "(System generated on creating)";
            public const string SystemGeneratedOnSubmit = "(System auto-generated upon submit)";
            public const string AutoSetCurrentDate = "Auto-set to current date";
        }

        public class UAUCInsight
        {
            public const string DateTimeFormat = @"d MMM yyyy HH:mm";
            public const string DateFormat = @"d MMM yyyy";
            public const string DateMonthFormat = @"d MMM"; // Line Chart
            public const string MonthFormat = @"MMM"; // Line Month Chart
            public const string YearDateMonthFormat = @"yyyy, d MMM";

            public struct HazardClassificationColor
            {
                public const string UnsafeAct = "#57478d";
                public const string UnsafeCondition = "#ffbe4f";
                public const string SafeAct = "#9ad8d2";
            }

            public struct TrendSpikesName
            {
                public const string UsualTrend = "Usual Trend";
                public const string Anomaly = "Anomaly";
                public const string TopAnomaly = "Top Anomaly";
            }

            public struct TrendSpikesNameColor
            {
                public const string UsualTrend = "#CCCCCC";
                public const string Anomaly = "#EDAB3D";
                public const string TopAnomaly = "#9B151D";
            }

            public struct QualityCheckingColor
            {
                public const string Good = "#00A19C";
                public const string GoodMisc = "#0075BE";
                public const string Poor = "#EE8886";
            }

            public struct TabName
            {
                public const string CORPORATION = "PETRONAS Group";
                public const string BU = "Business Unit";
                public const string OPU = "OPU";
            }

            public struct IncidentStatus
            {
                public const string Draft = "Draft";
                public const string Approved = "Approved";
                public const string Canceled = "Canceled";
                public const string Closed = "Closed";
                public const string Rejected = "Rejected";
                public const string ReOpen = "Re-open";
                public const string Submitted = "Submitted";
            }

            public struct InvestigationStatus
            {
                public const string InvestigationApproved = "Investigation Approved";
            }

            public struct QualityCheckingType
            {
                public const string Good = "Good";
                public const string Poor = "Poor";
            }

            public struct DateRangeType
            {
                public const string LAST_7_DAYS = "Last 7 days";
                public const string LAST_WEEK = "Last Week";
                public const string LAST_MONTH = "Last Month";
                public const string LAST_QUARTER = "Last Quarter";
                public const string LAST_6_MONTHS = "Last 6 Months";
                public const string LAST_YEAR = "Last Year";
                public const string CUSTOM = "Custom";
            }

            public struct PotentialIncidentCategory
            {
                public const string IllnessInjury = "Illness/Injury";
                public const string FireExplosion = "Fire/Explosion";
                public const string LossOfPrimaryContainmentFull = "Loss Of Primary Containment";
                public const string LossOfPrimaryContainmentShort = "LOPC";
                public const string Others = "Others";
                public const string NonPotentialIncidents = "Non Potential Incidents";
                public const string TotalUC = "Total UC";
            }

            public struct PotentialIncidentCategoryColor
            {
                public const string IllnessInjury = "#1C2C73";
                public const string FireExplosion = "#04A09C";
                public const string LossOfPrimaryContainment = "#CFCADE";
                public const string Others = "#7985cb";
                public const string NonPotentialIncidents = "#7985cb";
                public const string TotalUC = "#a7caf6";
            }

            //public struct ChildTabName
            //{
            //    //public const string Closed = "Closed";
            //    public const string ClosedWithActionItem = "Closed (with Action Item)";
            //    public const string ClosedWithoutActionItem = "Closed (without Action Item)";
            //    public const string OpenHigherDays = "Open ( > [DateRange] days )";
            //    public const string OpenLessDays = "Open ( < [DateRange] days )";
            //    public const string OverdueOpenHigherDays = "Open ( > [DateRange] days to Overdue )";
            //    public const string OverdueOpenLessDays = "Open ( < [DateRange] days to Overdue )";
            //    public const string Overdue = "Overdue";
            //}

            public struct ChildTabCode
            {
                public const string Overdue = "Overdue";
                public const string OverdueLowerOrEqualDay = "OverdueLowerOrEqualDay";
                public const string OverdueGreatDay = "OverdueGreatDay";
                public const string ClosedWithActionItem = "ClosedWithActionItem";
                public const string ClosedWithoutActionItem = "ClosedWithoutActionItem";
            }

            public struct ChildTabNameActionItem
            {
                public const string Overdue = "Overdue";
                public const string OverdueLowerOrEqualDay = "Open ( <= 7 days to Overdue )";
                public const string OverdueGreatDay = "Open ( > 7 days to Overdue )";
                public const string ClosedWithActionItem = "Closed (with Action Item)";
            }

            public struct PotentialZeto
            {
                public const string NonAZeto = "Non A Zeto";
            }

            public struct PreprocessingCategory
            {
                public const string Issue = "Issue";
                public const string Entity = "Entity";
                public const string SpecLocation = "Location";
                public const string Activity = "Activity";
                public const string People = "People";
            }


            public struct SWACategory
            {
                public const string NoCategory = "No Category";
            }

            public struct SWACategoryColor
            {
                public const string NoCategory = "#00A19C";
                public const string NoCategoryMisc = "#0075BE";
            }

            public struct TrendSpikeLifeCycleState
            {
                public const string TERMINATED = "TERMINATED";
            }

            public struct TrendSpikeResultState
            {
                public const string SUCCESS = "SUCCESS";
                public const string FAILED = "FAILED";
            }

            public struct RejectedUnsafeCondition
            {
                public const string UniquelyRejectedReport = "Uniquely Rejected Report";
                public const string RejectedSimilarToApprovedReports = "Rejected Similar to Approved Reports";
            }

            public struct RejectedUnsafeConditionColor
            {
                public const string UniquelyRejectedReport = "#00A19C";
                public const string RejectedSimilarToApprovedReports = "#CFCADE";
            }

            public struct RateOfClosure
            {
                public const string RateOfClosureForUcWithActionItem = "Rate of Closure for UC with Action Item";
                public const string RateOfClosureForUcWithoutActionItem = "Rate of Closure for UC without Action Item";
            }

            public struct RateOfClosureColor
            {
                public const string RateOfClosureForUcWithActionItem = "#00a19c";
                public const string RateOfClosureForUcWithoutActionItem = "#763f98";
            }

            public struct StopWorkLevel
            {
                public const string Level1 = "Level 1";
                public const string Level2 = "Level 2";
                public const string Level3 = "Level 3";
            }

            public struct StopWorkLevelColor
            {
                public const string Level1 = "#4579BB";
                public const string Level2 = "#FFBE4F";
                public const string Level3 = "#C9D2FB";
            }

            public struct StopWorkIsPtwRelated
            {
                public const string Yes = "Yes";
                public const string No = "No";
            }

            public struct StopWorkIsPtwRelatedColor
            {
                public const string Yes = "#4CAF50";
                public const string No = "#E0E0E0";
            }

            public struct PendingForEndorsementCategory
            {
                public const string SWA = "SWA";
                public const string NON_SWA = "Non-SWA";
            }

            public struct PendingForEndorsementCategoryColor
            {
                public const string SWA = "#fcbe1a";
                public const string NON_SWA = "#80d0ce";
            }

            public struct TotalManHoursKpi
            {
                public const string TotalManHoursWorked = "Total Man-Hours Worked";
                public const string TotalManHoursContractor = "Total Man-Hours Contractor";
                public const string TotalManHoursCompany = "Total Man-Hours Company";
            }

            public struct TotalManHoursKpiColor
            {
                public const string TotalManHoursWorked = "#57478d";
                public const string TotalManHoursContractor = "#ffbe4f";
                public const string TotalManHoursCompany = "#9ad8d2";
            }

            public struct PotentialIncidentSubCategory
            {
                public const string FireExplosion = "Fire/Explosion";
                public const string LossOfPrimaryContainmentShort = "LOPC";
                public const string SlightLOPC = "Slight LOPC";
                public const string PotentialLOPC = "Potential LOPC";
                public const string Others = "Others";
            }

            public struct PIFireExplosionSubCategory
            {
                public const string FireCategory = "FireCategory";
                public const string FireCauses = "FireCauses";
            }

            public struct PotentialIncidentSubCategoryLOPCCategory
            {
                public const string AlreadyLOPC = "Already Lopc";
                public const string PotentialLOPC = "Potential Lopc";
            }

            public struct PotentialIncidentSubCategoryColor
            {
                public const string SlightLOPC = "#FFBE4F";
                public const string PotentialLOPC = "#667AD4";
                public const string Others = "#E0E0E0";
            }

            public struct RiskCalculationColor
            {
                public const string NormalNumber = "#008000";
                public const string IncreasedNumber = "#ffff00";
                public const string MoreThanStretch1 = "#ff0000";
            }

            public struct RiskCaculationType
            {
                public const string Base = "Base";
                public const string Stretch1 = "Stretch 1";
                public const string Stretch2 = "Stretch 2";
            }

            public struct RiskCaculationTypeColor
            {
                public const string Base = "#00a19c";
                public const string Stretch1 = "#9fa8da";
                public const string Stretch2 = "#3f51b5";
            }

            public struct ReporterType
            {
                public const string Staff = "Staff";
                public const string Contractor = "Contractor";
            }
        }

        public class UAUCStatisticDashboard
        {
            public const string DateTimeFormat = @"d MMM yyyy HH:mm";
            public const string DateFormat = @"d MMM yyyy";
            public const string DateMonthFormat = @"d MMM"; // Line Chart

            public struct HazardClassificationColor
            {
                public const string UnsafeAct = "#57478d";
                public const string UnsafeCondition = "#ffbe4f";
                public const string SafeAct = "#9ad8d2";
            }

            public struct PopupReportCategory
            {
                public const string CheckList = "Check List";
                public const string HighestDepartmentReporter = "Highest Department Reporter";
                public const string HighestReporter = "Highest Reporter";
                public const string HighestDepartmentReporterWFH = "Highest Department Reporter WFH";
                public const string HighestReporterWFH = "Highest Reporter WFH";
            }

            public struct TrendSpikesName
            {
                public const string UsualTrend = "Usual Trend";
                public const string Anomaly = "Anomaly";
                public const string TopAnomaly = "Top Anomaly";
            }

            public struct TrendSpikesNameColor
            {
                public const string UsualTrend = "#CCCCCC";
                public const string Anomaly = "#EDAB3D";
                public const string TopAnomaly = "#9B151D";
            }

            public struct PotentialIncidentCategoryColor
            {
                public const string IllnessInjury = "#1C2C73";
                public const string FireExplosion = "#04A09C";
                public const string LossOfPrimaryContainment = "#CFCADE";
            }

            public struct QualityCheckingColor
            {
                public const string Good = "#00A19C";
                public const string Poor = "#EE8886";
            }

            public struct TabName
            {
                public const string CORPORATION = "PETRONAS Group";
                public const string BU = "Business Unit";
                public const string OPU = "OPU";
            }

            public struct IncidentStatus
            {
                public const string Draft = "Draft";
                public const string Approved = "Approved";
                public const string Canceled = "Canceled";
                public const string Closed = "Closed";
                public const string Rejected = "Rejected";
                public const string ReOpen = "Re-open";
                public const string Submitted = "Submitted";
            }

            public struct InvestigationStatus
            {
                public const string InvestigationApproved = "Investigation Approved";
            }

            public struct QualityCheckingType
            {
                public const string Good = "Good";
                public const string Poor = "Poor";
            }

            public struct DateRangeType
            {
                public const string LAST_7_DAYS = "Last 7 days";
                public const string LAST_WEEK = "Last Week";
                public const string LAST_MONTH = "Last Month";
                public const string LAST_QUARTER = "Last Quarter";
                public const string LAST_6_MONTHS = "Last 6 Months";
                public const string LAST_YEAR = "Last Year";
                public const string CUSTOM = "Custom";
            }

            public struct PotentialIncidentCategory
            {
                public const string IllnessInjury = "Illness/Injury";
                public const string FireExplosion = "Fire/Explosion";
                public const string LossOfPrimaryContainmentFull = "Loss Of Primary Containment";
                public const string LossOfPrimaryContainmentShort = "LOPC";
            }

            public struct ChildTabName
            {
                public const string Closed = "Closed";
                public const string OpenHigherDays = "Open ( > [DateRange] days )";
                public const string OpenLessDays = "Open ( < [DateRange] days )";
            }

            public struct PotentialZeto
            {
                public const string NonAZeto = "Non A Zeto";
            }

            public struct PreprocessingCategory
            {
                public const string Issue = "Issue";
                public const string Entity = "Entity";
                public const string SpecLocation = "Location";
                public const string Activity = "Activity";
                public const string People = "People";
            }

            public struct SWACategory
            {
                public const string NoCategory = "No Category";
            }

            public struct SWACategoryColor
            {
                public const string NoCategory = "#00A19C";
            }
        }

        public class UAUC
        {
            public struct DoughnutChartStatus
            {
                public const string Overdue = "Overdue";
                public const string Open = "Open";
                public const string Closed = "Closed";
            }
            public struct DashboardBoxType
            {
                public const string Department = "Department";
                public const string Reporter = "Reporter";
                public const string Contractor = "Contractor";
            }

            public struct ReferenceNoFormat
            {
                public const string UAUCReportNo = "UAUC/{0}/{1}/{2:0000}";
                public const string NearMissReportNo = "NMR/{0}/{1}";
                public const string FindingNo = "FIN/{0}/{1:0000}";
                public const string ActionItemNo = "ACT/{0}/{1:0000}";
            }

            public struct SubmitReportType
            {
                public const string SubmitOwnReport = "Submit own report";
                public const string SubmitOnBehalf = "Submit on behalf";
            }

            public struct EnumerationItemName
            {
                public struct ActionCompletionStatus
                {
                    public const string Open = "Open";
                    public const string Completed = "Completed";
                    public const string Cancelled = "Cancelled";
                }

                public struct ActionItemType
                {
                    public const string Correction = "Correction";
                    public const string Preventive = "Preventive";
                    public const string Corrective = "Corrective";
                }

                public struct ObserverCategory
                {
                    public const string PETRONASStaff = "PETRONAS Staff";
                    public const string Contractor = "Contractor";
                    public const string Employee = "Employee";
                }

                public struct HazardClassification
                {
                    public const string UnsafeAct = "Unsafe Act";
                    public const string UnsafeCondition = "Unsafe Condition";
                    public const string NearMiss = "Near Miss";
                    public const string SafeAct = "Safe Act";
                    public const string SafeObservation = "Safe Observation";
                    public const string WorkFromHome = "Remote Work (Work From Home)";
                }

                public const string SafeAct = "Safe Act";
            }

            public struct HazardClassification
            {
                public const string UnsafeAct = "Unsafe Act";
                public const string UnsafeCondition = "Unsafe Condition";
                public const string SafeAct = "Safe Act";
                public const string SafeObservation = "Safe Observation";
                public const string WorkFromHome = "Remote Work (Work From Home)";
                public const string NearMiss = "Near Miss";

                public const string UnsafeActShort = "UA";
                public const string UnsafeConditionShort = "UC";
            }

            public struct Related
            {
                public const string RelatedToZeto = "Related to Zeto";
                public const string RelatedToIncident = "Related to Incident";
            }

            #region Workflow Process

            public struct WorkflowProcess
            {
                public const string UAUCReportObservationCompletion = "Observation Completion";
                public const string FindingCompletion = "Finding Completion";
                public const string ActionItemCompletion = "Action Completion";
                public const string ReportClosure = "Report Closure";
            }

            public enum WorkflowProcessEnum
            {
                NOT_STARTED = 0, //Gray,
                IN_PROGRESS,  // Yellow
                COMPLETED, // Green,
                WARNING, // Red
                CLOSED // Green
            }

            #endregion

            public struct WorkflowStatus
            {
                public struct UAUCReportWorkflowStatus
                {
                    public const string New = "New";
                    public const string Draft = "Draft";
                    public const string PendingEndorsement = "Pending Endorsement";
                    public const string PendingForApproval = "Pending For Approval";
                    public const string Endorsed = "Endorsed";
                    public const string Approved = "Approved";
                    public const string Reverted = "Reverted";
                    public const string Rejected = "Rejected";
                    public const string Closed = "Closed";
                    public const string Open = "Open";
                    public const string PendingActionItemAssignment = "Pending Action Item Assignment";
                    public const string ClosedDueToHipo = "Closed due to Hi-Po";
                    public const string Cancelled = "Cancelled";
                }

                public struct FindingWorkflowStatus
                {
                    public const string Initial = "Initial";
                    public const string Draft = "Draft";
                    public const string Open = "Open";
                    public const string Closed = "Closed";
                }

                public struct ActionItemWorkflowStatus
                {
                    public const string Initial = "Initial";
                    public const string Draft = "Draft";
                    public const string ActionSubmitted = "Action Submitted";

                    public const string PendingReassignActionPartyApproval = "Action Pending Reassign Action Party Approval";
                    public const string ReassignActionPartyReverted = "Action Reassign Action Party Reverted";

                    public const string PendingRevisedDueDateApproval = "Action Pending Revised Due Date Approval";
                    public const string RevisedDueDateReverted = "Action Revised Due Date Reverted";

                    public const string ActionPendingVerification = "Action Pending Verification";
                    public const string ActionVerified = "Action Verified";
                    public const string Unverified = "Action Unverified";

                    public const string PendingCancelledApproval = "Action Pending Cancelled Approval";
                    public const string ActionCancelled = "Action Cancelled";

                }
            }

            public struct AccessRights
            {
                public const string CreateUAUCReport = "Create UAUC Report";
                public const string UpdateUAUCReport = "Update UAUC Report";
                public const string ReadSearchViewUAUCReport = "Read - Search and View UAUC Report";
                public const string DeleteUAUCReport = "Delete UAUC Report";
                public const string EndorseRevertUAUCReport = "Endorse/Revert UAUC Report";
                public const string UpdateActionItemProgress = "Update Action Item Progress";
                public const string VerifyCompletedActionItem = "Verify Completed Action Item";
                public const string RequestDueDateExtension = "Request Due Date Extension";
                public const string ApproveRejectDueDateExtensionRequest = "Approve/Reject Due Date Extension Request";
                public const string RequestReassignActionParty = "Request Reassign Action Party";
                public const string ApproveRejectReassignActionPartyRequest = "Approve/Reject Reassign Action Party Request";
                public const string CloseUAUCReport = "Close UAUC Report";
                public const string ViewWorkflowTracking = "View Workflow Tracking";
                public const string ViewMyTask = "View My Task";
            }

            public struct ExcelTemplateImporting
            {
                public struct ColumnCode
                {
                    public const string A1 = "A1";
                    public const string B1 = "B1";
                    public const string C1 = "C1";
                    public const string D1 = "D1";
                    public const string E1 = "E1";
                    public const string F1 = "F1";
                    public const string G1 = "G1";
                    public const string H1 = "H1";
                    public const string I1 = "I1";
                    public const string J1 = "J1";
                    public const string K1 = "K1";
                    public const string L1 = "L1";
                    public const string M1 = "M1";
                    public const string N1 = "N1";
                    public const string O1 = "O1";
                    public const string P1 = "P1";
                    public const string Q1 = "Q1";
                    public const string R1 = "R1";
                    public const string S1 = "S1";
                    public const string T1 = "T1";
                    public const string U1 = "U1";
                    public const string V1 = "V1";
                    public const string W1 = "W1";
                    public const string X1 = "X1";
                    public const string Y1 = "Y1";
                }

                public struct ColumnName
                {
                    public const string A = "A";
                    public const string B = "B";
                    public const string C = "C";
                    public const string D = "D";
                    public const string E = "E";
                    public const string F = "F";
                    public const string G = "G";
                    public const string H = "H";
                    public const string I = "I";
                    public const string J = "J";
                    public const string K = "K";
                    public const string L = "L";
                    public const string M = "M";
                    public const string N = "N";
                    public const string O = "O";
                    public const string P = "P";
                    public const string Q = "Q";
                    public const string R = "R";
                    public const string S = "S";
                    public const string T = "T";
                    public const string U = "U";
                    public const string V = "V";
                    public const string W = "W";
                    public const string X = "X";
                    public const string Y = "Y";
                }

                public struct ColumnNameUpload
                {
                    public const string RegisteredUser = "Registered User *";
                    public const string PetronasStaff = "Staff";
                    public const string Reporter = "Observer Email Address *";
                    public const string Activity = "Activity *";
                    public const string Remark = "Remark *";
                    public const string ActivityPerformedBy = "Activity Performed By *";
                    public const string Company = "Company";
                    //public const string Department = "Department";
                    public const string OracleCompany = "Company/Department";
                    public const string Location = "Location *";
                    public const string ExactLocation = "Exact Location *";
                    public const string ObsDate = "Observation date and time: * (DD Mmm YYYY HH:MM AM/PM)";
                    public const string Observation = "Observation *";
                    public const string HD = "Hazard Description *";
                    public const string CorrectionImmediateAction = "Correction/Immediate Action/Action Taken *";
                    public const string Endorser = "Endorser Email Address *";
                    public const string IsUnsafeAct = "Unsafe Act *";
                    public const string IsUnsafeCondition = "Unsafe Condition *";
                    public const string SafeAct = "Safe Act *";
                    public const string Remarks = "Remarks *";
                    public const string ErrorMessage = "Error Message";
                    public const string StopWork = "Stop Work";
                    public const string SWACategory = "SWA Category *";
                    public const string Level = "Level *";
                    public const string PTWRelated = "PTW Related? *";
                    public const string PTWNumber = "PTW Number *";
                    public const string ResumptionAuthorityEmailAddress = "Resumption Authority Email Address *";
                }

                public struct UaucColumnNameBatchUpload
                {
                    public const string TypeOfSubmission = "Type of submission";
                    public const string RegisteredUser = "Registered User";
                    public const string Reporter = "Observer Email Address";
                    public const string Activity = "Activity";
                    public const string Remark = "Remark";
                    public const string ActivityPerformedBy = "Activity Performed By";
                    public const string Company = "Company";
                    public const string Department = "Department";
                    public const string SponsoringDepartment = "Sponsoring Department";
                    public const string Location = "Location";
                    public const string ExactLocation = "Exact Location";
                    public const string ObsDate = "Observation date and time: (DD Mmm YYYY HH:MM AM/PM)";
                    public const string Observation = "Observation";
                    public const string CorrectionImmediateAction = "Correction/Immediate Action/Action Taken";
                    public const string Endorser = "Endorser Email Address";
                    public const string IsUnsafeAct = "Unsafe Act";
                    public const string IsUnsafeCondition = "Unsafe Condition";
                    public const string SafeAct = "Safe Act";
                    public const string Remarks = "Remarks";
                    public const string ErrorMessage = "Error Message";
                    public const string StopWork = "Stop Work";
                    public const string PetronasStaff = "Staff";
                    public const string SWACategory = "SWA Category";
                    public const string Level = "Level";
                    public const string PTWRelated = "PTW Related?";
                    public const string PTWNumber = "PTW Number";
                    public const string ResumptionAuthorityEmailAddress = "Resumption Authority Email Address";
                }

                public struct ColumnData
                {
                    public const string HC = "HazzardClassification";
                    public const string PetronasStaff = "PetronasStaff";
                    public const string Reporter = "Reporter";
                    public const string Activity = "Activity";
                    public const string Remark = "Remark";
                    public const string ActivityPerformedBy = "ActivityPerformedBy";
                    public const string Company = "Company";
                    //public const string Department = "Department";
                    //public const string SponsoringDepartment = "SponsoringDepartment";
                    public const string OracleCompany = "OracleCompany";
                    public const string Location = "Location";
                    public const string ExactLocation = "ExactLocation";
                    public const string ObservationDateTime = "ObservationDateTime";
                    public const string Observation = "Observation";
                    public const string HazardDescription = "HazardDescription";
                    public const string CorrectionImmediateAction = "CorrectionImmediateAction";
                    public const string CorrectionImmediateActionStatus = "CorrectionImmediateActionStatus";
                    public const string IsUnsafeAct = "IsUnsafeAct";
                    public const string IsUnsafeCondition = "IsUnsafeCondition";
                    public const string SafeAct = "SafeAct";
                    public const string Remarks = "Remarks";
                    public const string Endorser = "Endorser";
                    public const string RegisteredUser = "RegisteredUser";
                    public const string StopWork = "StopWork";
                    public const string SWACategory = "SWACategory";
                    public const string Level = "Level";
                    public const string PTWRelated = "PTWRelated";
                    public const string PTWNumber = "PTWNumber";
                    public const string ResumptionAuthorityEmailAddress = "ResumptionAuthority";
                    public const string ErrorMessage = "ErrorMessage";
                }

                public struct ErrorMessagesFinding
                {
                    public const string MessErrorRequiredCompletionDate = "Please enter the completion date for the completed Action Item.";
                    public const string MessRequiredField = "You must specify a value for the required field: {0}";
                    public const string MessRequiredFieldCategory = "The provided Category does not exist. Please amend the data.";
                    public const string MessInvalidCategory =
                        "The selected Finding Category must have [Require at least one Action Item to be created?] = Yes. Please contact System Administrator for more detail.";
                    public const string MessErrorDateFormat = "The {0} does not follow the format DD MMM YYYY";
                    public const string MessErrorFindingContainsNoActionItem = "Please add Action Item for this Finding.";
                    public const string MessErrorIntegerFormat = "{0} must be an integer.";
                    public const string MessErrorDuplicateFindingNo = "This Finding Number is already existed.";
                    public const string MessErrorDuplicatedActionItemNo = "This Action Item Number has already existed in the same Finding.";
                    public const string MessErrorActionPartyNotExist = "The assigned Action Party does not exist.";
                    public const string MessErrorActionVerifierNotExist = "The assigned Action Verifier does not exist.";
                    public const string MessErrorActionPartySameWithActionVerifier = "Action Party must be different from the selected Action Verifier";
                    public const string MessErrorActionVerifierSameWithOtherActionParties = "Action Verifier must be different from the selected Other Action Party (s).";
                    public const string MessErrorActionPartySameWithOtherActionParties = "Other Action Party(s) must be different from the selected Action Party";
                    public const string MessErrorReferenceDataNotExist = "The provided {0} does not exist. Please amend the data.";
                    public const string MessErrorRequiredRecommendation = "Please provide information in [Recommendations].";
                    public const string MessErrorRequiredShareToOtherLocation = "At least one value is required in either [Share to External Location] or [Share to Internal Location].";
                    public const string MessErrorIllegalCompletionStatus = "The selected Action Type does not allow Action Item Status to be set as ‘Completed’. Please amend the data or choose the Action Type as ‘Correction’.";
                    public const string MessErrorIllegalCompletionData = "Please remove the data in [Completion Date] and/or [Completion Remark(s)] field as the [Action Item Status] is not 'Completed'";
                    public const string MessErrorRequiredCompletionRemarks = "Please enter the completion remark for the completed Action Item.";
                    public const string MessErrorMinDueDate = "Due Date must be greater than or equal to {0}.";
                    public const string MessErrorMaxDueDate = "Due Date must be less than or equal with {0}.";
                    public const string MessErrorORCFNotExist = "The provided Share to External Location does not exist. Please amend the data.";
                    public const string MessErrorLocationNotExist = "The provided Share to Internal Location does not exist. Please amend the data.";
                    public const string MessErrorIllegalRecommendationData = "Please remove the data in [Recommendations] and/or [Share to External Location] and/or [Share to Internal Location] field as the [Action Type] is not 'Preventive'.";
                    public const string MessErrorIllegalFindingNo = "This [Finding Number] has not been registered in Finding Sheet. Please amend the data.";
                    public const string MessErrorOtherActionPartyNotExist = "The assigned Other Action Party (s) does not exit.";
                    public const string MessErrorUserNotInRole = "The assigned user ({0}) does not have {1} role. Please contact administrator to grant permission.";
                    public const string MessErrorMaxLength = "{0} is exceed the max length defined.";
                }

                public struct ErrorMessagesUAUCReport
                {
                    public const string MessErrorRequiredCompletionDate = "Please enter the completion date for the completed Action Item.";
                    public const string MessRequiredField = "You must specify a value for the required field: {0}";
                    public const string MessRequiredFieldCategory = "The provided Category does not exist. Please amend the data.";
                    public const string MessInvalidCategory =
                        "The selected Finding Category must have [Require at least one Action Item to be created?] = Yes. Please contact System Administrator for more detail.";
                    public const string MessErrorDateFormat = "The {0} does not follow the format DD MMM YYYY";
                    public const string MessErrorTimeFormat = "The {0} does not follow the format HH:MM TT";
                    public const string MessErrorFindingContainsNoActionItem = "Please add Action Item for this Finding.";
                    public const string MessErrorIntegerFormat = "{0} must be an integer.";
                    public const string MessErrorDuplicateFindingNo = "This Finding Number is already existed.";
                    public const string MessErrorDuplicatedActionItemNo = "This Action Item Number has already existed in the same Finding.";
                    public const string MessErrorActionPartyNotExist = "The assigned Action Party does not exist.";
                    public const string MessErrorActionVerifierNotExist = "The assigned Action Verifier does not exist.";
                    public const string MessErrorActionPartySameWithActionVerifier = "Action Party must be different from the selected Action Verifier";
                    public const string MessErrorActionVerifierSameWithOtherActionParties = "Action Verifier must be different from the selected Other Action Party (s).";
                    public const string MessErrorActionPartySameWithOtherActionParties = "Other Action Party(s) must be different from the selected Action Party";
                    public const string MessErrorReferenceDataNotExist = "The provided {0} does not exist. Please amend the data.";
                    public const string MessErrorRequiredRecommendation = "Please provide information in [Recommendations].";
                    public const string MessErrorRequiredShareToOtherLocation = "At least one value is required in either [Share to External Location] or [Share to Internal Location].";
                    public const string MessErrorIllegalCompletionStatus = "The selected Action Type does not allow Action Item Status to be set as ‘Completed’. Please amend the data or choose the Action Type as ‘Correction’.";
                    public const string MessErrorIllegalCompletionData = "Please remove the data in [Completion Date] and/or [Completion Remark(s)] field as the [Action Item Status] is not 'Completed'";
                    public const string MessErrorRequiredCompletionRemarks = "Please enter the completion remark for the completed Action Item.";
                    public const string MessErrorMinDueDate = "Due Date must be greater than or equal to {0}.";
                    public const string MessErrorMaxDueDate = "Due Date must be less than or equal with {0}.";
                    public const string MessErrorORCFNotExist = "The provided Share to External Location does not exist. Please amend the data.";
                    public const string MessErrorLocationNotExist = "The provided Share to Internal Location does not exist. Please amend the data.";
                    public const string MessErrorIllegalRecommendationData = "Please remove the data in [Recommendations] and/or [Share to External Location] and/or [Share to Internal Location] field as the [Action Type] is not 'Preventive'.";
                    public const string MessErrorIllegalFindingNo = "This [Finding Number] has not been registered in Finding Sheet. Please amend the data.";
                    public const string MessErrorOtherActionPartyNotExist = "The assigned Other Action Party (s) does not exit.";
                    public const string MessErrorUserNotInRole = "The assigned user ({0}) does not have {1} role. Please contact administrator to grant permission.";
                    public const string MessErrorMaxLength = "{0} is exceed the max length defined.";
                }

                public struct ErrorMessagesImporting
                {
                    public const string MessErrorBlankField = "{0} is left blank";
                    public const string MessErrorDuplicateFindingNo = "No. is duplicated";
                    public const string MessErrorFieldExit = "{0} doesn’t exist";
                    public const string MessErrorFormatDate = "Observation date and time doesn’t follow the format DD Mmm YYYY HH:MM AM/PM";
                    public const string MessErrorFormatDatePast = "Observation date must be smaller than or equal to current date";
                    public const string MessErrorFormatMinDatePast = "Observation date must be bigger than or equal to 6 previous date";
                    public const string MessErrorNotExistField = "Please specify a value for {0}";
                    public const string MessErrorMaxlength = "{0} can be max 250 characters long.";
                    public const string MessErrorGreaterThanLength5 = "{0} must more than 5 words.";
                    public const string MessErrorLocation = "The selected location must be the lowest level one";
                    public const string MessErrorTypeIntegerField = "{0} is not integer.";
                    public const string MessErrorUserNotInEnterprise = "{0} doesn't exist in this Enterprise";
                    public const string MessErrorEndorserNotMappingLocation = "{0} doesn't mapping Location structure";

                    public const string MessErrorIsSafeAct =
                        "If you chosen a checklist for Safe Act, please remove the checklist of other Hazzard Classification";

                    public const string MessErrorNotSelectAtaTime =
                        "Unsafe Act, Unsafe Condition and Safe Act are not allow select at a time";

                    public const string MessErrorUserHaveNotRole = "{0} have not role in this Enterprise";

                    public const string MessErrorUserHaveNotInLocation = "{0} have not in location";

                    public const string MessErrorMoreThan5Words = "{0} must more than 5 words";

                    public const string MessErrorLocationNotInOpu = "{0} not in OPU";

                    public const string MessErrorLessThan3Words = "{0} must be at least 3 words";

                    public const string MessErrorContainDashes = "{0} must not allow dashes";

                    public const string MessErrorFormatDateCustom = "{0} doesn’t follow the format DD Mmm YYYY HH:MM AM/PM, DD Mmm YYYY or DD/MM/YYYY";
                    public const string MessErrorFormatDatePastCustom = "{0} must be smaller than or equal to current date";
                    public const string MessErrorFormatMinDatePastCustom = "{0} must be bigger than or equal to 6 previous date";
                    public const string MessErrorFormatMinDateMotreThan7 = "{0} is not allowed to select for more than 7 days before current date";
                }

                public struct HazzardClassificationStatus
                {
                    public const string Yes = "Yes";
                    public const string No = "No";
                }

                public struct ColumnDataFinding
                {
                    public const string FindingNumber = "FindingNumber";
                    public const string FindingDetails = "FindingDetails";
                    public const string Category = "Category";
                    public const string ErrorMessage = "FindingErrorMessage";
                }

                public struct ColumnNameFinding
                {
                    public const string FindingNumber = "Finding Number*";
                    public const string FindingDetails = "Finding Details*";
                    public const string Category = "Category*";
                    public const string ErrorMessage = "Error Message";
                }

                public struct ColumnNameUAUCReportImporting
                {
                    public const string TypeOfSubmission = "Type of submission:*";
                    public const string Reporter = "Reporter/ Observer Name:";
                    public const string Department = "Company/ Department:";
                    public const string ExactLocation = "Exact Location:";
                    public const string ObservationDate = "Observation date:*\n(DD MM YYYY)";
                    public const string ObservationTime = "Observation time:*\n(HH:MM TT)";
                    public const string HazardClassification = "Hazard Classification:*";
                    public const string Observation = "Observation:*";
                    public const string HazardDescription = "Hazard Description:*";
                    public const string Correction = "Correction/ Immediate Action:";
                    public const string ProcessSafety = "Process Safety:";
                    public const string ErrorMessage = "Error Message";
                }

                public struct ColumnDataUAUCReportImporting
                {
                    public const string TypeOfSubmission = "TypeOfSubmission";
                    public const string Reporter = "ReporterImporting";
                    public const string Department = "DepartmentImporting";
                    public const string ExactLocation = "ExactLocation";
                    public const string ObservationDate = "ObservationDate";
                    public const string ObservationTime = "ObservationTime";
                    public const string HazardClassification = "HazardClassification";
                    public const string Observation = "Observation";
                    public const string HazardDescription = "HazardDescription";
                    public const string Correction = "CorrectionImmediateAction";
                    public const string ProcessSafety = "ProcessSafety";
                    public const string ErrorMessage = "UAUCReportErrorMessage";
                }

                public struct ColumnDataActionItem
                {
                    public const string FindingNumber = "FindingNumber";
                    public const string ActionItemNo = "ActionItemNo";
                    public const string ActionDescription = "ActionDescription";
                    public const string ActionType = "ActionType";
                    public const string DueDate = "DueDate";
                    public const string ActionPartyEmail = "ActionPartyEmailAddress";
                    public const string OtherActionPartyEmailAddress = "OtherActionPartyEmailAddress";
                    public const string ActionVerifierEmail = "ActionVerifierEmailAddress";
                    public const string CompletionStatus = "CompletionStatus";
                    public const string CompletionRemarks = "CompletionRemarks";
                    public const string CompletionDate = "CompletionDate";
                    public const string Priority = "Priority";
                    public const string Recommendations = "Recommendations";
                    public const string ShareToExternalLocation = "ShareToExternalLocation";
                    public const string ShareToInternalLocation = "ShareToInternalLocation";
                    public const string ErrorMessage = "ActionItemErrorMessage";
                }

                public struct ColumnNameActionItem
                {
                    public const string FindingNumber = "Finding Number*";
                    public const string ActionItemNo = "Action Item Number*";
                    public const string ActionDescription = "Action Description*";
                    public const string ActionType = "Action Type*";
                    public const string DueDate = "Due Date*";
                    public const string ActionPartyEmail = "Action Party (Email Address)*";
                    public const string OtherActionPartyEmailAddress = "Other Action Party (s) (Email Address)";
                    public const string ActionVerifierEmail = "Action Verifier (Email address)*";
                    public const string CompletionStatus = "Action Item Status*";
                    public const string CompletionRemarks = "Completion Remark(s)**";
                    public const string CompletionDate = "Completion Date**";
                    public const string Priority = "Priority*";
                    public const string Recommendations = "Recommendations  **";
                    public const string ShareToExternalLocation = "Share to External Location **";
                    public const string ShareToInternalLocation = "Share to Internal Location **";
                    public const string ErrorMessage = "Error Message";
                }

                public struct ColumnNameSapuraEnergy
                {
                    public const string Status = "Status*";
                    public const string Rig = "Rig";
                    public const string RecordNo = "Record No.";
                    public const string WeekNo = "Week No.";
                    public const string ObservationDate = "Observation Date*Date Format = DD MMM YYYY";
                    public const string Age = "Age";
                    public const string PositiveorHazard = "Positive or Hazard*";
                    public const string HazardType = "Hazard Type";
                    public const string HazardClass = "Hazard Class";
                    public const string Observer = "Observer";
                    public const string Company = "Company*";
                    public const string Department = "Department";
                    public const string GoodSpot = "Good Spot";
                    public const string StopWorkAuthorityUsed = "Stop Work Authority used*";
                    public const string DescriptionOfPositive = "Description of Positive or Hazard Observations*";
                    public const string ActionsTaken = "Description of Actions Taken*";
                    public const string HazardCategories = "Hazard Categories";
                    public const string ActionParty = "Action Party";
                    public const string CompletionDate = "Completion Date";
                    public const string CommentsFeedback = "Comments / Feedback";
                }
                public struct ColumnDataSapuraEnergy
                {
                    public const string Status = "Status";
                    public const string Rig = "Rig";
                    public const string RecordNo = "RecordNo";
                    public const string WeekNo = "WeekNo";
                    public const string ObservationDate = "ObservationDate";
                    public const string Age = "Age";
                    public const string PositiveorHazard = "PositiveorHazard";
                    public const string HazardType = "HazardType";
                    public const string HazardClass = "HazardClass";
                    public const string Observer = "Observer";
                    public const string Company = "Company";
                    public const string Department = "Department";
                    public const string GoodSpot = "GoodSpot";
                    public const string StopWorkAuthorityUsed = "StopWorkAuthorityUsed";
                    public const string DescriptionofPositiveorHazardObservations = "DescriptionofPositiveorHazardObservations";
                    public const string DescriptionofActionsTaken = "DescriptionofActionsTaken";
                    public const string HazardCategories = "HazardCategories";
                    public const string ActionParty = "ActionParty";
                    public const string CompletionDate = "CompletionDate";
                    public const string CommentsFeedback = "CommentsFeedback";
                }
                public struct ColumnNameVelesto
                {
                    public const string Seq = "Seq.";
                    public const string HazardId = "Hazard Id";
                    public const string HazardDate = "Hazard Date*Date Format = DD MMM YYYY";
                    public const string Description = "Description*";
                    public const string ImmediateAction = "Immediate Action*";
                    public const string Company = "Company*";
                    public const string Category = "Category*";
                    public const string SubCategory = "Sub Category*";
                    public const string IsTofs = "Is TOFs?";
                    public const string StopWork = "StopWork?*";
                    public const string HaveSailInr = "Have SAIL / INR?";
                    public const string Condition = "Condition*";
                    public const string Status = "Status*";
                }

                public struct ColumnnDataVelesto
                {
                    public const string Seq = "Seq";
                    public const string HazardId = "HazardId";
                    public const string HazardDate = "HazardDate";
                    public const string Description = "Description";
                    public const string ImmediateAction = "ImmediateAction";
                    public const string Company = "Company";
                    public const string Category = "Category";
                    public const string SubCategory = "SubCategory";
                    public const string IsTofs = "IsTOFs";
                    public const string StopWork = "StopWork";
                    public const string HaveSailInr = "HaveSAILINR";
                    public const string Condition = "Condition";
                    public const string Status = "Status";
                }
            }

            public struct EnumerationName
            {
                public const string CorrectionImmediateActionStatus = "UAUC_Correction/Immediate Action Status";
                public const string ActionItemType = "UAUC_Action Item Type";
                public const string ActionCompletionStatus = "UAUC_Action Completion Status";
                public const string ObserverCategory = "UAUC_Observer Category";
                public const string HazardClassification = "UAUC_Hazard Classification";
                public const string MasterData = "UAUC_MasterData";
                public const string ReportName = "UAUC_Report Name";
            }

            //public struct RoleName
            //{
            //    public const string SystemAdministrator = "SystemAdministrator";
            //    public const string UAUCAdministrator = "UAUC Administrator";
            //    public const string UAUCReporter = "UAUC Reporter";
            //    public const string UAUCEndorser = "UAUC Endorser";
            //    public const string UAUCActionParty = "UAUC Action Party";
            //    public const string UAUCActionVerifier = "UAUC Action Verifier";
            //    public const string UAUCHSEManager = "UAUC HSE Manager";
            //    public const string UAUCReassignmentApprover = "UAUC Reassignment Approver";
            //    public const string UAUCViewer = "UAUC Viewer";
            //    public const string UAUCOtherActionParty = "UAUC Other Action Party";
            //    public const string UAUCDueDateExtensionApprover = "UAUC Due Date Extension Approver";
            //}

            public struct WorkflowConfigurationName
            {
                public const string UAUCReport = "UAUC Report";
                public const string UAUCNearMissReport = "UAUC - Near Miss Report";
                public const string UAUCFinding = "UAUC Finding";
                public const string UAUCActionItem = "UAUC - Action Item";
            }

            public struct UAUCReportStatus
            {
                public const string Start = "New";
                public const string Draft = "Draft";
                public const string PendingEndorsement = "Pending Endorsement";
                public const string Endorsed = "Endorsed";
                public const string Reverted = "Reverted";
                public const string Rejected = "Rejected";
                public const string Closed = "Closed";
                public const string Open = "Open";
                //for Report
                public const string Pending = "Pending";
            }
            public struct ReportChannel
            {
                public const string Web = "Web";
                public const string MobileApp = "Mobile apps";
                public const string PublicForm = "Public Form";
            }
        }

        public struct SchedulerServiceConstant
        {
            public const string SchedulerService = "SchedulerService";
            public const int oneMinute = 60000;
        }

        public struct ChecklistMappingAction
        {
            public const string Update = "Update";
            public const string Add = "Add";
            public const string Inactive = "Inactive";
        }

        public struct TypeLevelCheckList
        {
            public const string Group = "Group Unit";
            public const string BU = "Business Unit";
            public const string SubBU = "Sub Business Unit";
            public const string OPU = "OPU";
        }

        public struct TypeLevelActivity
        {
            public const string Master = "Master";
            public const string BU = "BU";
            public const string OPU = "OPU";
        }


        public struct UserType
        {
            public const string Internal = "Internal";
            public const string Contractor = "Contractor";
        }

        public struct KeyEncrypt
        {
            public const string Key = "A!9HHhi%XjjYY4YP2@Nob009X";
        }

        public struct TypeMobile
        {
            public const string Minor = "Minor";
            public const string Major = "Major";
        }

        public enum TypeOfReporting
        {
            ReportingByLocation = 0,
            ReportingByOserverName,
            ReportingByHazardClassification,
            ReportingByDepartment,
        }

        public struct FeedbackConstant
        {
            public const string PendingForReview = "Pending for Review";
            public const string Reviewed = "Reviewed";
        }

        public struct Level
        {
            public const string LevelOne = "Level 1 - Suspension of task due to UAUC";
            public const string LevelTwo = "Level 2 - Suspension of Work unit";
            public const string LevelThree = "Level 3 - Stop of the operation";
        }

        public struct AISC
        {
            public const string UserName = "PRSB-AISC";
            public const string EnterprisePrsb = "PETRONAS Research Sdn. Bhd. (PRSB)";
            public const string AiscCategory = "AISC";
        }

        public struct EnterpriseTypeMenu
        {
            public const string AiscMenu = AISC.AiscCategory;
            public const string NearMissMenu = "Near Miss";
        }

        public struct LeiaDashboard
        {
            public const string Increase = "increased";
            public const string Decrease = "decreased";


            public struct Color
            {
                public const string Yellow = "Yellow";
                public const string Green = "Green";
                public const string Blue = "Blue";
            }
            public struct CardType
            {
                public const string Warning = "Warning";
                public const string Check = "Check";
                public const string Info = "Info";
            }
        }
        public struct OracleStoreProcedure
        {
            public const string SP_SYNC_COMPANY = "[oracle].[SP_SyncCompany]";
            public const string SP_SYNC_ORGANIZATION_UNIT = "[oracle].[SP_SyncOrganizationUnit]";
            public const string SP_SYNC_EMPLOYEE_BASIC = "[oracle].[SP_SyncEmployeeBasic]";
        }
    }
}