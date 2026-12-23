UPDATE dbo.WorkflowConfiguration
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowState
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowActor
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowParameter
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateCommand
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateCommandAuthorize
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateControl
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateControlAuthorize
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateEmail
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateEmailAuthorize
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateTask
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.WorkflowStateTaskAuthorize
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.MDSWACategory
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';
UPDATE dbo.RoleAccessRightMapping
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';

	UPDATE dbo.EmailTemplate
SET InsertedById = '00000000-0000-0000-0000-000000000000',
    UpdatedById = '00000000-0000-0000-0000-000000000000';



DELETE dbo.ActionItemOtherActionParty;
DELETE dbo.ActionVerifiers;
DELETE dbo.ActionItemRecommendedLocation;
DELETE dbo.ActionItem;
DELETE dbo.Finding;
DELETE dbo.UAUCReportChecklist;
DELETE dbo.UAUCReportOtherEndorser;
DELETE dbo.UAUCReport;
DELETE dbo.MDCheckListEnterpriseMapping;
DELETE dbo.MDChecklist;
DELETE dbo.Priority;
DELETE dbo.MDFindingCategory;
DELETE dbo.RoleGroupPropertyUserMapping;
DELETE dbo.MDRoleGroupProperty;
DELETE dbo.MDLocation;
DELETE dbo.MDLocationType;
DELETE dbo.MDEnterpriseUserMapping;
DELETE dbo.WorkflowTaskViewAuthorize;
DELETE dbo.WorkflowTaskView;
DELETE dbo.EmailQueue;
DELETE dbo.HistoryTrackingValue;
DELETE dbo.HistoryTracking;
DELETE dbo.WorkflowHistory;
DELETE dbo.WorkflowInstance;
DELETE dbo.SchedulerJobs;
DELETE dbo.MDEmailSetting;
DELETE dbo.AspNetUserRoles;
DELETE dbo.AspNetUsers
WHERE Id <> '00000000-0000-0000-0000-000000000000'
