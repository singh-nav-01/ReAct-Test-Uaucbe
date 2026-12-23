DECLARE @PetronasCredentialSourceId UNIQUEIDENTIFIER

SELECT @PetronasCredentialSourceId = Id FROM dbo.CredentialSource
WHERE DomainName LIKE '%PETRONAS%'

UPDATE dbo.AspNetUsers
SET CredentialSourceId = @PetronasCredentialSourceId
WHERE UserName LIKE 'petronas\%'
