
  UPDATE dbo.UAUCReport 
  SET dbo.UAUCReport.Reporter = (SELECT u.DisplayName
  FROM dbo.AspNetUsers u INNER JOIN dbo.UAUCReport ur 
  ON ur.InsertedById = u.Id 
  WHERE UAUCReport.Id = ur.Id)
  WHERE IsSubmitOwnReport = 1 AND Reporter is NULL AND IsSyncFromUhse = 1 AND TypeOfSubmission = 'Submit own report'






