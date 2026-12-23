INSERT INTO dbo.WorkflowHistory
(
    Id,
    RecordId,
    CommandExecuted,
    FromState,
    ToState,
    Remark,
    WorkflowName,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    ReferenceNumber
)

SELECT wih.Id,
		wi.RecordId,
		NULL,
		wih.CurrentState,
		wih.TriggeredState,
		wih.Remark,
		(SElECT CAST(
					CASE 
						WHEN config.WorkflowName = 'UAUC Report'
							THEN 'UAUC Report'
						WHEN config.WorkflowName = 'UAUC - Finding'
							THEN 'UAUC Finding'
						WHEN config.WorkflowName = 'UAUC - Action Item'
							THEN 'UAUC ActionItem'
					END as NVARCHAR(MAX) )),
		wih.IsDeleted,
		u.Id,
		GETDATE(),
		u2.Id,
		GETDATE(),
		--NULL
		(SElECT CAST(
					CASE 
						WHEN config.WorkflowName = 'UAUC Report'
							THEN (SELECT uauc.ReportNo FROM IP_Products_UAUC_Main_PETCO.dbo.UAUCReport uauc WHERE uauc.Id = wi.RecordId)

						WHEN config.WorkflowName = 'UAUC - Finding'
							THEN (SELECT 'FIN/' + uaucReport.ReportNo + '/' + (SELECT CAST(
													CASE
														WHEN finding.RunningNumber < 10
															THEN '000' + CONVERT(NVARCHAR(MAX), finding.RunningNumber)
														WHEN finding.RunningNumber < 100
															THEN '00' + CONVERT(NVARCHAR(MAX), finding.RunningNumber)
														WHEN finding.RunningNumber < 1000
															THEN '0' + CONVERT(NVARCHAR(MAX), finding.RunningNumber)
										END AS NVARCHAR(MAX)))
							
									FROM IP_Products_UAUC_Main_PETCO.dbo.Finding finding 
										JOIN IP_Products_UAUC_Main_PETCO.dbo.UAUCReport uaucReport
											ON uaucReport.Id = finding.UAUCReportId
										WHERE finding.Id = wi.RecordId)

						WHEN config.WorkflowName = 'UAUC - Action Item'
							THEN (SELECT 'ACT/' + uaucReport.ReportNo + '/' + (SELECT CAST(
													CASE
														WHEN act.RunningNumber < 10
															THEN '000' + CONVERT(NVARCHAR(MAX), act.RunningNumber)
														WHEN act.RunningNumber < 100
															THEN '00' + CONVERT(NVARCHAR(MAX), act.RunningNumber)
														WHEN act.RunningNumber < 1000
															THEN '0' + CONVERT(NVARCHAR(MAX), act.RunningNumber)
										END AS NVARCHAR(MAX)))
									FROM IP_Products_UAUC_Main_PETCO.dbo.ActionItem act 
										JOIN IP_Products_UAUC_Main_PETCO.dbo.UAUCReport uaucReport
											ON act.UAUCReportId = uaucReport.Id
									WHERE act.Id = wi.RecordId)
					END as NVARCHAR(MAX) ))

FROM IP_Products_UAUC_Common_PETCO.dbo.WorkflowInstanceHistory wih
	JOIN dbo.MDEnterprise e
		ON e.UhseTenantId = wih.TenantId

	JOIN IP_Products_UAUC_Common_PETCO.dbo.WorkflowInstance wi
		ON wi.Id = wih.WorkflowInstanceId
			AND e.UhseTenantId = wi.TenantId

	JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] insertedBy 
		ON insertedBy.Id = wih.InsertedBy

	JOIN dbo.AspNetUsers u
		ON insertedBy.Emails = u.Email
			AND e.UhseTenantId = insertedBy.TenantId

	JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] updatedBy 
		ON updatedBy.Id = wih.InsertedBy
			
	JOIN dbo.AspNetUsers u2
		ON updatedBy.Emails = u2.Email
			AND e.UhseTenantId = updatedBy.TenantId

	JOIN IP_Products_UAUC_Common_PETCO.dbo.WorkflowConfiguration config
		ON wi.WorkflowConfigurationId = config.Id
			AND e.UhseTenantId = config.TenantId