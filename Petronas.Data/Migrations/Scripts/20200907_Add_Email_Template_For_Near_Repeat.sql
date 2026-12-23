IF NOT EXISTS
(
    SELECT *
    FROM dbo.EmailTemplate
    WHERE Name = 'Near Repeats and Duplicate'
)
BEGIN
    INSERT INTO dbo.EmailTemplate
    (
        Id,
        Name,
        Description,
        EmailSubject,
        EmailBody,
        IsActive,
        IsDeleted,
        InsertedById,
        InsertedAt,
        UpdatedById,
        UpdatedAt
    )
    VALUES
    (   NEWID(),                                                                                                                                                                                                     -- Id - uniqueidentifier
        N'Near Repeats and Duplicate',                                                                                                                                                                               -- Name - nvarchar(max)
        N'Near Repeats and Duplicate',                                                                                                                                                                               -- Description - nvarchar(max)
        N'UAUC Near Repeats and Duplicate',                                                                                                                                                                          -- EmailSubject - nvarchar(max)
        N'<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">Dear Endorser/Area Owner,</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">&nbsp;</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">HSSE UAUC system has detected Near Repeats and Duplicated Reports during the <strong>past week</strong> <strong>(7 days)&nbsp;</strong>as attached for your kind reference and action (if needed).</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">&nbsp;</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">For your information, the followings are the definitions of Near Repeats and Duplicates that are currently identified via HSSE UAUC analytic tools:</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">&nbsp;</p>
<ul style=list-style-type: undefined;margin-left:0in;>
    <li><span style="font-family:Times New Roman;">Near Repeats are similar observations that occurred in the same location. A NLP (Natural Language Processing) model is used to capture the similarities between UAUC <span style=color:black;>observations type&nbsp;</span>(Unsafe Act, Unsafe Condition, Safe Act). This is to provide visible information to assist you in rectifying the cause of UAUC repeated <span style=color:black;>observations</span><span style=color:red;>&nbsp;</span> in your area.</span></li>
    <li><span style="font-family:Times New Roman;">Duplicates <span style=color:black;>are observations&nbsp;</span>that are similar both in location and also in the UAUC report details. It can be caused by repeated <span style=color:black;>reporting</span> with unsolved UAUC over a period of time.</span></li>
</ul>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">&nbsp;</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">This email serves as a notification to highlight Near Repeats and Duplicates in UAUC Reports. The Endorser/Area Owner is accountable to validate and escalate any appropriate further action on the information above.</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">&nbsp;</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">Thank you for your cooperation.</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;">&nbsp;</p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;"><strong><span style="font-size:12px;font-family:Verdana,sans-serif;color:#262626;">Yours truly,</span></strong></p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;"><strong><span style="font-size:12px;font-family:Verdana,sans-serif;color:#00B1A9;">&nbsp;</span></strong></p>
<p style="margin:0in;margin-bottom:.0001pt;font-size:15px;font-family:Calibri,sans-serif;"><strong><span style="font-size:12px;font-family:Verdana,sans-serif;color:#00B1A9;">HSSE UAUC System</span></strong></p>', -- EmailBody - nvarchar(max)
        1,                                                                                                                                                                                                           -- IsActive - bit
        0,                                                                                                                                                                                                           -- IsDeleted - bit
        '00000000-0000-0000-0000-000000000000',                                                                                                                                                                      -- InsertedById - uniqueidentifier
        GETDATE(),                                                                                                                                                                                                   -- InsertedAt - datetime
        '00000000-0000-0000-0000-000000000000',                                                                                                                                                                      -- UpdatedById - uniqueidentifier
        GETDATE()                                                                                                                                                                                                    -- UpdatedAt - datetime
        );

END;