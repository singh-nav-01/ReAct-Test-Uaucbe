UPDATE  R 
SET R.RejectedById = WH.InsertedById, 
	R.RejectedDate = WH.InsertedAt, 
	R.ReasonForRejection = WH.Remark
FROM dbo.UAUCReport R
	JOIN dbo.WorkflowHistory WH 
		ON R.Id = WH.RecordId 
WHERE WH.ToState = 'Rejected' AND R.Status = 'Rejected' AND R.RejectedById IS NULL