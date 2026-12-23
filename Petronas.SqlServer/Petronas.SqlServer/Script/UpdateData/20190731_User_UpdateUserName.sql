UPDATE uaucUser
SET UserName = ('PETRONAS\' + RIGHT(TRIM(u.UserName), LEN(TRIM(u.UserName)) - CHARINDEX('\', TRIM(u.UserName))))
FROM IP_Products_HSEOnline_Profile_Production_2.dbo.[User] u
    JOIN
    (
        SELECT Emails,
               MAX(LastLoginDate) LastLoginDate,
               MAX(UpdatedAt) LastUpdatedAt
        FROM IP_Products_HSEOnline_Profile_Production_2.dbo.[User]
        WHERE UserStatus = 'Active'
        GROUP BY Emails
    ) userGroup
        ON u.Emails = userGroup.Emails
           AND
           (
               userGroup.LastLoginDate IS NOT NULL
               AND userGroup.LastLoginDate = u.LastLoginDate
           )
           OR
           (
               userGroup.LastLoginDate IS NULL
               AND userGroup.LastUpdatedAt = u.UpdatedAt
           )
    JOIN dbo.AspNetUsers uaucUser
        ON uaucUser.Email = u.Emails
WHERE (RIGHT(u.UserName, LEN(u.UserName) - CHARINDEX('\', u.UserName))) <> (RIGHT(uaucUser.UserName, LEN(uaucUser.UserName)
                                                                                                     - CHARINDEX(
                                                                                                                    '\',
                                                                                                                    uaucUser.UserName
                                                                                                                ))
                                                                           )
      AND u.CredentialSource = 'ActiveDirectory';
