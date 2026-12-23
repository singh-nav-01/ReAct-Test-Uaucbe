namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class script_update_actionitem_workflow : DbMigration
    {
        public override void Up()
        {
            Sql(@"--UPDATE ActionItem PENDING Cancellation

UPDATE wi
SET wi.WorkflowStateId = '11BD16FC-E068-4CFF-82E2-C6AFFDCD1CD3'
FROM ActionItem ai
JOIN WorkflowInstance wi
	ON ai.Id = wi.RecordId
WHERE ai.Status = 'Action Pending Cancelled Approval'

UPDATE wtv
SET wtv.IsDeleted = 1
FROM ActionItem ai
JOIN WorkflowTaskView wtv
	ON ai.Id = wtv.RecordId
WHERE ai.Status = 'Action Pending Cancelled Approval'
AND wtv.Status <> 'Completed'
AND wtv.IsDeleted = 0


UPDATE ActionItem
SET Status = 'Action Cancelled'
WHERE Status = 'Action Pending Cancelled Approval'
AND IsDeleted = 0

--Action Pending Revised Due Date Approval
--Action Pending Reassign Action Party Approval

--SELECT
--	wtv.*
--FROM ActionItem ai
--JOIN UAUCReport u
--	ON ai.UAUCReportId = u.Id
--JOIN WorkflowTaskView wtv
--	ON ai.Id = wtv.RecordId
--JOIN WorkflowTaskViewAuthorize wtva
--	ON wtv.Id = wtva.WorkflowTaskViewId
--WHERE (ai.Status = 'Action Pending Revised Due Date Approval'
--OR ai.Status = 'Action Pending Reassign Action Party Approval')
--AND wtv.RequireAction = 'Require Approval/ Reverting'
--AND wtv.Status <> 'Completed'
--AND wtv.IsDeleted = 0
--ORDER BY wtv.RecordId

-- Delete old tasks 

UPDATE wtva
SET wtva.IsDeleted = 1
   ,UpdatedAt = GETDATE()
FROM ActionItem ai
JOIN UAUCReport u
	ON ai.UAUCReportId = u.Id
JOIN WorkflowTaskView wtv
	ON ai.Id = wtv.RecordId
JOIN WorkflowTaskViewAuthorize wtva
	ON wtv.Id = wtva.WorkflowTaskViewId
WHERE (ai.Status = 'Action Pending Revised Due Date Approval'
OR ai.Status = 'Action Pending Reassign Action Party Approval')
AND wtv.RequireAction = 'Require Approval/ Reverting'
AND wtv.Status <> 'Completed'
AND wtv.IsDeleted = 0

-- Add new task

INSERT INTO WorkflowTaskViewAuthorize (Id, WorkflowTaskViewId, UserId, RoleId, IsSendToRole, IsDeleted, InsertedById, InsertedAt, UpdatedById, UpdatedAt)
	SELECT
		NEWID()
	   ,wtv.Id
	   ,CASE
			WHEN u.EndorserUserId IS NOT NULL THEN u.EndorserUserId
			ELSE u.ResumptionAuthorityId
		END
	   ,NULL
	   ,0
	   ,0
	   ,'00000000-0000-0000-0000-000000000000'
	   ,GETDATE()
	   ,'00000000-0000-0000-0000-000000000000'
	   ,GETDATE()
	FROM ActionItem ai
	JOIN UAUCReport u
		ON ai.UAUCReportId = u.Id
	JOIN WorkflowTaskView wtv
		ON ai.Id = wtv.RecordId
	WHERE (ai.Status = 'Action Pending Revised Due Date Approval'
	OR ai.Status = 'Action Pending Reassign Action Party Approval')
	AND wtv.RequireAction = 'Require Approval/ Reverting'
	AND wtv.Status <> 'Completed'
	AND wtv.IsDeleted = 0;");


            // Update UAUC and Finding status 
            Sql(@"UPDATE r
SET r.Status = 'Closed'
FROM UAUCReport r
JOIN ActionItem ai
	ON r.Id = ai.UAUCReportId
WHERE r.IsDeleted = 0
AND ai.IsDeleted = 0
AND r.Status <> 'Closed'
AND r.IsDeleted = 0
AND NOT EXISTS (SELECT
		*
	FROM UAUCReport er
	JOIN ActionItem rai
		ON er.Id = rai.UAUCReportId
	WHERE rai.Status <> 'Action Cancelled'
	AND rai.Status <> 'Action Verified'
	AND rai.IsDeleted = 0
	AND er.Id = r.Id)

UPDATE r
SET r.Status = 'Closed'
FROM Finding r
JOIN ActionItem ai
	ON r.Id = ai.FindingId
WHERE r.IsDeleted = 0
AND ai.IsDeleted = 0
AND r.Status <> 'Closed'
AND r.IsDeleted = 0
AND NOT EXISTS (SELECT
		*
	FROM Finding er
	JOIN ActionItem rai
		ON er.Id = rai.FindingId
	WHERE rai.Status <> 'Action Cancelled'
	AND rai.Status <> 'Action Verified'
	AND rai.IsDeleted = 0
	AND er.Id = r.Id)

UPDATE i
SET i.WorkflowStateId = 'E60F32D2-EE6E-4C35-8CEA-23941C3E3695'
FROM UAUCReport r
JOIN WorkflowInstance i
	ON r.Id = i.RecordId
WHERE r.Status = 'Closed'
AND i.WorkflowStateId <> 'E60F32D2-EE6E-4C35-8CEA-23941C3E3695'

UPDATE i
SET i.WorkflowStateId = 'F5C41A67-421C-4B80-B9FA-F6350D740A34'
FROM Finding r
JOIN WorkflowInstance i
	ON r.Id = i.RecordId
WHERE r.Status = 'Closed'
AND i.WorkflowStateId <> 'F5C41A67-421C-4B80-B9FA-F6350D740A34'");
        }

        public override void Down()
        {
        }
    }
}
