IF NOT EXISTS (SELECT * FROM dbo.Enumeration WHERE Name = 'Level')
BEGIN
    DECLARE @pEnumerationId UNIQUEIDENTIFIER;
    SET @pEnumerationId = NEWID();

    INSERT INTO Enumeration
    VALUES
    (@pEnumerationId, 'Level', 'Level', '1', '0', '00000000-0000-0000-0000-000000000000', GETDATE(),
     '00000000-0000-0000-0000-000000000000', GETDATE());

    INSERT INTO EnumerationItem
    VALUES
    (NEWID(), 'Level 1 - Suspension of task due to UAUC', 'Level 1 - Suspension of task due to UAUC', NULL, @pEnumerationId, '1', '0', '00000000-0000-0000-0000-000000000000', GETDATE(),
     '00000000-0000-0000-0000-000000000000', GETDATE());

    INSERT INTO EnumerationItem
    VALUES
    (NEWID(), 'Level 2 - Suspension of Work unit', 'Level 2 - Suspension of Work unit', NULL, @pEnumerationId, '1', '0', '00000000-0000-0000-0000-000000000000', GETDATE(),
     '00000000-0000-0000-0000-000000000000', GETDATE());

    INSERT INTO EnumerationItem
    VALUES
    (NEWID(), 'Level 3 - Stop of the operation', 'Level 3 - Stop of the operation', NULL, @pEnumerationId, '1', '0', '00000000-0000-0000-0000-000000000000', GETDATE(),
     '00000000-0000-0000-0000-000000000000', GETDATE());

END;
GO