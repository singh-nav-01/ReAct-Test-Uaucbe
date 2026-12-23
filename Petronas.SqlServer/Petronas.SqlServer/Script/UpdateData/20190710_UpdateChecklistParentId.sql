UPDATE RC
SET RC.ParentChecklistId = C.ParentId
FROM dbo.UAUCReportChecklist RC
    JOIN dbo.MDChecklist C
        ON RC.ChecklistId = C.Id
WHERE RC.ParentChecklistId IS NULL;

UPDATE RC
SET RC.ParentChecklistId = RC.ChecklistId
FROM dbo.UAUCReportChecklist RC
WHERE RC.ParentChecklistId IS NULL;
