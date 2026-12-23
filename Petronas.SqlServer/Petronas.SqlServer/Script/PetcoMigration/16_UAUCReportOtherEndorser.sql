INSERT INTO dbo.UAUCReportOtherEndorser
(
    Id,
    UAUCReportId,
    UserName,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt,
    UserId
)

SELECT roe.Id,
		uaucReport.Id,	
		roe.UserName,
		roe.IsDeleted,
		u.Id,
		GETDATE(),
		u2.Id,
		GETDATE(),
		u3.Id

FROM IP_Products_UAUC_Main_PETCO.dbo.UAUCReportOtherEndorser roe
	JOIN IP_Products_UAUC_Main_PETCO.dbo.UAUCReport r
		ON roe.UAUCReportId = r.Id

	JOIN dbo.UAUCReport uaucReport
		ON r.ReportNo = uaucReport.ReportNo

	JOIN dbo.MDEnterprise e
		ON e.UhseTenantId = roe.TenantId

	JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] insertedBy 
		ON insertedBy.Id = roe.InsertedBy

	JOIN dbo.AspNetUsers u
		ON insertedBy.Emails = u.Email
			AND e.UhseTenantId = insertedBy.TenantId

	JOIN IP_Products_UAUC_Profile_PETCO.dbo.[User] updatedBy 
		ON updatedBy.Id = roe.UpdatedBy

	JOIN dbo.AspNetUsers u2
		ON updatedBy.Emails = u2.Email
		AND e.UhseTenantId = updatedBy.TenantId

	LEFT JOIN dbo.AspNetUsers u3
		ON 'PETRONAS\' + r.EndorserUserName = u3.UserName COLLATE Latin1_General_CS_AS