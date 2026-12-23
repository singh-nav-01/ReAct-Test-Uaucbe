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
SELECT NEWID(), 'Init', GETDATE(), a.Id, 'Attachment', 'Update', 0, a.InsertedById, GETDATE(), a.UpdatedById, GETDATE() FROM dbo.Attachments a 
JOIN dbo.UAUCReport u ON u.Id = a.ReferenceId
Where u.IsSyncFromUhse = 0


