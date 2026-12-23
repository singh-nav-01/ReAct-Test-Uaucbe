INSERT INTO dbo.SchedulerJobs
(
    Id,
    Status,
    RunningTime,
    RecordId,
    RecordType,
    RecordAction,
    IsDeleted,
    InsertedById,
    InsertedAt,
    UpdatedById,
    UpdatedAt
)
SELECT NEWID(), 'Cover', GETDATE(), j.RecordId, j.RecordType, 'Update', 0, j.InsertedById, GETDATE(), j.UpdatedById, GETDATE() FROM dbo.SchedulerJobs j 
JOIN dbo.UAUCReport r ON j.RecordId = r.Id
WHERE r.MDSWACategoryId is not null