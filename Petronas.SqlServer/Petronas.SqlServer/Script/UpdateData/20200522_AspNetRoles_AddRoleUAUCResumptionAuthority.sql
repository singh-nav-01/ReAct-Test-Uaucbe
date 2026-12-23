IF NOT EXISTS (SELECT * FROM AspNetRoles WHERE Name='UAUC Resumption Authority')
	BEGIN
		INSERT INTO AspNetRoles
		VALUES(
		NEWID(),
		'UAUC Resumption Authority',
		1,
		0,
		'00000000-0000-0000-0000-000000000000',
		GETDATE(),
		'00000000-0000-0000-0000-000000000000',
		GETDATE(),
		'UAUC Resumption Authority')
	END
GO