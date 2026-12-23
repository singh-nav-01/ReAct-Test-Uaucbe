BEGIN  --UAUC Report
    --UAUC Report Closure
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Report Closure')
    BEGIN
        UPDATE EmailTemplate
        SET EmailBody = '
        <p>
            Dear UAUC Reporter,<br />
            <br />
            UAUC Report No. <a href="[Model.Link]">[Model.ReportNo]</a> has been closed. Please refer to the report details below:<br />
            &nbsp;
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Observation type</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                </tr>
                <tr>
                    <td style="text-align: center;">[Model.ReportNo]</td>
                    <td style="text-align: center;">[Model.ObservationType]</td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            Thank you for your submission!<br />
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png">
        '
        WHERE Name = 'Report Closure'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Report Closure')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Report Closure')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Report Closure'))
            AND WorkflowActorId NOT IN (SELECT wa.Id
                                            FROM WorkflowActor wa
                                            WHERE wa.IsDeleted = 0
                                            AND wa.Name in ('Endorser (in Report)','Resumption Authority (in Report)'))
        
        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Report Closure'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Observer (in Report)')
                                                            AND wa.CustomImplementation = 'Petronas.Workflow.UAUC.Report.Actor.CustomOtherObserver')
                             AND IsDeleted = 0                                
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Report Closure'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Observer (in Report)')
                        AND wa.CustomImplementation = 'Petronas.Workflow.UAUC.Report.Actor.CustomOtherObserver')
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            ) 
        END
    END

    --Report is pending for Endorser
    IF NOT EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'UAUC Report is pending for endorsement notification')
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
        VALUES (NEWID(), 
			  N'UAUC Report is pending for endorsement notification', -- Name - nvarchar
              N'Once UAUC Reporter submitted UC report with Stop Work Level 1 or without Stop Work ', -- Description - nvarchar
              N'UAUC_Report is pending for your Endorsement: [Model.ReportNo]', -- EmailSubject - nvarchar
			  N'<p>
                    Dear UAUC Endorser,<br />
                    <br />
                    Please refer to the report details below and click on the Ref No. link to complete the task to Endorse.
                </p>
                <table>
                    <tbody>
                        <tr>
                            <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                            <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                            <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                            <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                            <th style="background-color: #d9d9d9; text-align: center;">Endorser</th>
                            <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                            <th style="background-color: #d9d9d9; text-align: center;">Overdue Task</th>
                        </tr>
                        <tr>
                            <td style="text-align: center;"><a href="[Model.Link]">[Model.ReportNo]</a></td>
                            <td style="text-align: center;">[Model.ActionBy]</td>
                            <td style="text-align: center;">[Model.ActionDate]</td>
                            <td style="text-align: center;">[Model.Status]</td>
                            <td style="text-align: center;">[Model.EndorserUser]</td>
                            <td style="text-align: center;">[Model.Task]</td>
                            <td style="text-align: center;">[Model.OverdueTask]</td>
                        </tr>
                    </tbody>
                </table>
                <p>
                    <br />
                    This is computer generated notification.
                </p>
                <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
              ', --[EmailBody]
              1,--Active
			  0, --IsDeleted - bit
              N'00000000-0000-0000-0000-000000000000', --InsertedById - uniqueidentifier
              GETDATE(), --InsertedAt - datetime
              N'00000000-0000-0000-0000-000000000000', --UpdatedById - uniqueidentifier
              GETDATE() --UpdatedAt - datetime
              );

        INSERT INTO [dbo].[WorkflowStateEmail]
           ([Id]
           ,[Name]
           ,[Description]
           ,[Subject]
           ,[Body]
           ,[CustomImplementation]
           ,[EmailTemplateId]
           ,[WorkflowStateId]
           ,[IsDeleted]
           ,[InsertedById]
           ,[InsertedAt]
           ,[UpdatedById]
           ,[UpdatedAt])
        VALUES
            (NEWID()
            ,(SELECT et.Name FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification')
            ,(SELECT et.[Description] FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification')
            ,(SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification')
            ,(SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification')
            ,null
            ,(SELECT et.Id FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification')
            ,N'c613fd26-4b74-416c-9cc4-871034ba2842'
            ,0, --IsDeleted - bit
              N'00000000-0000-0000-0000-000000000000', --InsertedById - uniqueidentifier
              GETDATE(), --InsertedAt - datetime
              N'00000000-0000-0000-0000-000000000000', --UpdatedById - uniqueidentifier
              GETDATE() --UpdatedAt - datetime
            )

           
        -- UPDATE WorkflowStateEmail
        -- SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification'),
        -- EmailTemplateId =  (SELECT et.Id FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification'),
        -- Subject =  (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification')
        -- WHERE IsDeleted = 0
        -- AND EmailTemplateId In (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report is pending for endorsement notification')


        INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
           ([Id]
           ,[WorkflowStateEmailId]
           ,[WorkflowActorId]
           ,[Type]
           ,[IsDeleted]
           ,[InsertedById]
           ,[InsertedAt]
           ,[UpdatedById]
           ,[UpdatedAt])
        VALUES
           (NEWID()
           ,(SELECT ID 
              FROM WorkflowStateEmail wfe 
              WHERE IsDeleted = 0 
                 AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report is pending for endorsement notification'))
           ,(SELECT wa.Id
              FROM WorkflowActor wa
              WHERE wa.IsDeleted = 0
                AND wa.Name in ('Endorser (in Report)'))
           ,0 -- ToList
           ,0
           ,N'00000000-0000-0000-0000-000000000000'
           , GETDATE()
           ,N'00000000-0000-0000-0000-000000000000'
           , GETDATE()
           )

        INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
           ([Id]
           ,[WorkflowStateEmailId]
           ,[WorkflowActorId]
           ,[Type]
           ,[IsDeleted]
           ,[InsertedById]
           ,[InsertedAt]
           ,[UpdatedById]
           ,[UpdatedAt])
        VALUES
           (NEWID()
           ,(SELECT ID 
              FROM WorkflowStateEmail wfe 
              WHERE IsDeleted = 0 
                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report is pending for endorsement notification'))
           ,(SELECT wa.Id
              FROM WorkflowActor wa
              WHERE wa.IsDeleted = 0
                AND wa.Name in ('Other Endorser (in Report)'))
           ,0
           ,0
           ,N'00000000-0000-0000-0000-000000000000'
           , GETDATE()
           ,N'00000000-0000-0000-0000-000000000000'
           , GETDATE()
           )


        -- UPDATE WorkflowStateEmailAuthorize
        -- SET IsDeleted = 1
        -- WHERE IsDeleted = 0
        --     AND [Type] = 1 -- CcList
        --     AND WorkflowStateEmailId IN (SELECT ID 
        --                                     FROM WorkflowStateEmail wfe 
        --                                     WHERE IsDeleted = 0 
        --                                         AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report is pending for endorsement notification'))
    END
    ELSE
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = N'UAUC_Report is pending for your Endorsement: [Model.ReportNo]',
        EmailBody = '
        <p>
            Dear UAUC Endorser,<br />
            <br />
            Please refer to the report details below and click on the Ref No. link to complete the task to Endorse.
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Endorser</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Overdue Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ReportNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.EndorserUser]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                    <td style="text-align: center;">[Model.OverdueTask]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'UAUC Report is pending for endorsement notification'

        IF EXISTS (SELECT 1 FROM [dbo].[WorkflowStateEmail] WHERE EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report is pending for endorsement notification'))
            BEGIN
                UPDATE WorkflowStateEmail
                SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification'),
                Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification')
                WHERE IsDeleted = 0
                AND  EmailTemplateId =  (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report is pending for endorsement notification')
            END
        ELSE
            BEGIN 
                UPDATE WorkflowStateEmail
                SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification'),
                Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report is pending for endorsement notification'),
                EmailTemplateId =  (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report is pending for endorsement notification')
                WHERE IsDeleted = 0
                AND EmailTemplateId = '2672e0d3-f21a-48f5-bd75-d3f613bb45e6'
            END
    END

    --Endorsed
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'UAUC Report has been endorsed notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Report has been endorsed and pending for closure: [Model.ReportNo]',
        EmailBody = '
        <p>
            Dear UAUC Endorser,<br />
            <br />
            Please proceed to submit finding and action item if required. Else, please close the report.
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ReportNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png">
        '
        WHERE Name = 'UAUC Report has been endorsed notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report has been endorsed notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report has been endorsed notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been endorsed notification')

        UPDATE WorkflowStateEmailAuthorize
        SET Type = 0 -- ToList
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been endorsed notification'))
            AND WorkflowActorId IN (SELECT wa.Id
                                            FROM WorkflowActor wa
                                            WHERE wa.IsDeleted = 0
                                            AND wa.Name in ('Other Endorser (in Report)'))
    END

    --Report is pending for approval
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'UAUC Report has been submitted notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Report is pending for approval: [Model.ReportNo]',
        EmailBody = '
        <p>
            Dear UAUC Resumption Authority,<br />
            <br />
            Please refer to the report details below and click on the Ref No. link to complete the task:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Resumption Authority</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Overdue Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ReportNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.ResumptionAuthority]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                    <td style="text-align: center;">[Model.OverdueTask]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification..
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'UAUC Report has been submitted notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report has been submitted notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report has been submitted notification')
        WHERE IsDeleted = 0
            AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been submitted notification')
            AND CustomImplementation = 'Petronas.Workflow.UAUC.Report.Email.CustomImplementationPendingForApprovalEmail'

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been submitted notification'))

        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] IN (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been submitted notification'))
                             AND [WorkflowActorId] IN (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Resumption Authority (in Report)'))
                             AND IsDeleted = 0
                        )
        BEGIN                                       
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been submitted notification')
                        AND wfe.CustomImplementation = 'Petronas.Workflow.UAUC.Report.Email.CustomImplementationPendingForApprovalEmail')
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Resumption Authority (in Report)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            )
        END                                        
    END

    --approved
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'UAUC Report has been approved notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Report has been approved and pending for closure: [Model.ReportNo]',
        EmailBody = '
        <p>
            Dear UAUC Resumption Authority,<br />
            <br />
            Please proceed to submit finding and action item if required. Else, please close the report.
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ReportNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'UAUC Report has been approved notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report has been approved notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report has been approved notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been approved notification')

        UPDATE WorkflowStateEmailAuthorize
        SET  [IsDeleted] = 1 
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been approved notification'))

        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] IN (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been approved notification'))
                             AND [WorkflowActorId] IN (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Resumption Authority (in Report)'))
                             AND IsDeleted = 0
                        )
        BEGIN                                       
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been approved notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Resumption Authority (in Report)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            )
        END                                        
    END

    --reverted
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'UAUC Report has been reverted notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Report has been reverted for your re-submission: [Model.ReportNo]',
        EmailBody = '
        <p>
            Dear UAUC Reporter,<br />
            <br />
            UAUC Report No&nbsp;:&nbsp;<a href="[Model.Link]">[Model.ReportNo]</a> has been reverted with following remark:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>

                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ReportNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>

                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            Please check, update and re-submit the report<br />
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'UAUC Report has been reverted notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report has been reverted notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report has been reverted notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been reverted notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been reverted notification'))
        
        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been reverted notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Observer (in Report)')
                                                            AND wa.CustomImplementation = 'Petronas.Workflow.UAUC.Report.Actor.CustomOtherObserver')
                             AND IsDeleted = 0                                
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been reverted notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Observer (in Report)')
                        AND wa.CustomImplementation = 'Petronas.Workflow.UAUC.Report.Actor.CustomOtherObserver')
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            ) 
        END
    END

    --rejected
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'UAUC Report has been rejected notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC Report has been rejected: [Model.UAUCReportNo]',
        EmailBody = '
        <p>
            Dear UAUC Reporter,<br />
            <br />
            UAUC Report No&nbsp;:&nbsp;<a href="[Model.Link]">[Model.ReportNo]</a> has been rejected with following remark:<br />
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ReportNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            Please re-submit a new report if required.<br />
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'UAUC Report has been rejected notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'UAUC Report has been rejected notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'UAUC Report has been rejected notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been rejected notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been rejected notification'))

        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been rejected notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Observer (in Report)')
                                                            AND wa.CustomImplementation = 'Petronas.Workflow.UAUC.Report.Actor.CustomOtherObserver')
                             AND IsDeleted = 0                                
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'UAUC Report has been rejected notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Observer (in Report)')
                        AND wa.CustomImplementation = 'Petronas.Workflow.UAUC.Report.Actor.CustomOtherObserver')
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            ) 
        END                                        
    END
END

BEGIN --ActionItem
    --Action Item submitted
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Action Submitted Notification')
    BEGIN
     UPDATE EmailTemplate
      SET Name = 'Action Item has been submitted'
      WHERE Name = 'Action Submitted Notification'
    END

    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Action Item has been submitted')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Action Item is pending for your completion: [Model.ActionItemNo]',
        EmailBody = '
        <style>
        table th,
        td {
            border: 1px solid black;
            padding: 5px;
        }
        table {
            border-spacing: 0px;
            border-collapse: collapse;
            border: 1px solid black;
        }
        table th {
            background-color: #00a19c;
            color: white;
        }
        </style>
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to update action item status:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="text-align: center;">Ref No</th>
                    <th style="text-align: center;">Action By</th>
                    <th style="text-align: center;">Action Date &amp; Time</th>
                    <th style="text-align: center;">Status</th>
                    <th style="text-align: center;">Task</th>
                    <th style="text-align: center;">Action Description</th>
                    <th style="text-align: center;">Action Item Due Date</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">Action Submitted</td>
                    <td style="text-align: center;">Require Completing</td>
                    <td style="text-align: center;">[Model.ActionDescription]</td>
                    <td style="text-align: center;">[Model.DueDateDisplay]</td>
                </tr>
            </tbody>
        </table>
        <br />
        Below is the Finding details for your reference: <br />
        <br />
        <table>
            <tbody>
                <tr>
                    <th style="text-align: center;">Finding</th>
                    <th style="text-align: center;">Location</th>
                    <th style="text-align: center;">Exact Location</th>
                    <th style="text-align: center;">Attachment</th>
                </tr>
                <tr>
                    <td style="text-align: center;">[Model.FindingDetails]</td>
                    <td style="text-align: center;">[Model.Location]</td>
                    <td style="text-align: center;">[Model.ExactLocation]</td>
                    <td style="text-align: left;">[Model.Attachment]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            <br />
            Please click on the Action Item Reference No. link above to view the record detail.<br />
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Action Item has been submitted'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Action Item has been submitted'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Action Item has been submitted')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action Item has been submitted')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT wfe.ID 
                                            FROM WorkflowStateEmail wfe 
                                            JOIN  WorkflowState ws on ws.Id = wfe.WorkflowStateId
                                                      WHERE wfe.IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action Item has been submitted')
                                                            AND ws.IsDeleted =  0
                                                            AND ws.InternalName = 'Action Submitted')
    
         IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT wfe.ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      JOIN  WorkflowState ws on ws.Id = wfe.WorkflowStateId
                                                      WHERE wfe.IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action Item has been submitted')
                                                            AND ws.IsDeleted =  0
                                                            AND ws.InternalName = 'Action Submitted')
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Action Party (in Record)'))
                             AND IsDeleted = 0                                
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT wfe.ID  
                    FROM WorkflowStateEmail wfe 
                    JOIN  WorkflowState ws on ws.Id = wfe.WorkflowStateId
                    WHERE wfe.IsDeleted = 0 
                          AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action Item has been submitted')
                          AND ws.IsDeleted =  0
                          AND ws.InternalName = 'Action Submitted')
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Action Party (in Record)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            ) 
        END   
    END

    --Action item is pending for verification
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Action item completed notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Action Item is pending for your verification: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Verifier,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to approve the action item:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Action item completed notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Action item completed notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Action item completed notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item completed notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item completed notification'))
        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item completed notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Action Item Verifier (in Record)'))
                             AND IsDeleted = 0                                
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item completed notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Action Item Verifier (in Record)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            ) 
        END

    END

    --Action Verified
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Action item verified notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Action Item has been verified: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Action item verified notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Action item verified notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Action item verified notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item verified notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item verified notification'))
    END

    --Action Unverified
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Action item un-verified notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Action Item has been reverted for your further action: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link for further action:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Action item un-verified notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Action item un-verified notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Action item un-verified notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item un-verified notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item un-verified notification'))
    END

    --Action Pending Reassign Action Party Approval
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Request re-assign action party notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Reassign Action Party request is pending for your approval: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear [Model.UserRole],<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to approve the request:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">New ActionParty</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.ActionParty]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Request re-assign action party notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Request re-assign action party notification'),
        Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Request re-assign action party notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request re-assign action party notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            --AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request re-assign action party notification'))

        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request re-assign action party notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Endorser (in ReportUAUC)'))
                             AND IsDeleted = 0
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
               ([Id]
               ,[WorkflowStateEmailId]
               ,[WorkflowActorId]
               ,[Type]
               ,[IsDeleted]
               ,[InsertedById]
               ,[InsertedAt]
               ,[UpdatedById]
               ,[UpdatedAt])
            VALUES
           (NEWID()
               ,(SELECT ID 
                  FROM WorkflowStateEmail wfe 
                  WHERE IsDeleted = 0 
                    AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request re-assign action party notification'))
               ,(SELECT wa.Id
                  FROM WorkflowActor wa
                  WHERE wa.IsDeleted = 0
                    AND wa.Name in ('Endorser (in ReportUAUC)'))
               ,0 -- ToList
               ,0
               ,N'00000000-0000-0000-0000-000000000000'
               , GETDATE()
               ,N'00000000-0000-0000-0000-000000000000'
               , GETDATE()
           )
        END


         IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request re-assign action party notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('ResumptionAuthority (in ReportUAUC)'))
                             AND IsDeleted = 0                              
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
           ([Id]
           ,[WorkflowStateEmailId]
           ,[WorkflowActorId]
           ,[Type]
           ,[IsDeleted]
           ,[InsertedById]
           ,[InsertedAt]
           ,[UpdatedById]
           ,[UpdatedAt])
        VALUES
           (NEWID()
           ,(SELECT ID 
              FROM WorkflowStateEmail wfe 
              WHERE IsDeleted = 0 
                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request re-assign action party notification'))
           ,(SELECT wa.Id
              FROM WorkflowActor wa
              WHERE wa.IsDeleted = 0
                AND wa.Name in ('ResumptionAuthority (in ReportUAUC)'))
           ,0 -- ToList
           ,0
           ,N'00000000-0000-0000-0000-000000000000'
           , GETDATE()
           ,N'00000000-0000-0000-0000-000000000000'
           , GETDATE()
           )
        END
    END

    --Reassign Action Party Approval Notification
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Reassign Action Party Approval Notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Reassign Action Party request has been approved: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">New ActionParty</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.ActionParty]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Reassign Action Party Approval Notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Reassign Action Party Approval Notification'),
		Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Reassign Action Party Approval Notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Reassign Action Party Approval Notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Reassign Action Party Approval Notification'))
       
        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Reassign Action Party Approval Notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Action Party (in Record)'))
                              AND IsDeleted = 0                            
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Reassign Action Party Approval Notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Action Party (in Record)'))
                ,1 -- CCList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            )
        END

         IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Reassign Action Party Approval Notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Re-assigned Action Party'))
                             AND IsDeleted = 0                              
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Reassign Action Party Approval Notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Re-assigned Action Party'))
                ,1 -- CCList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            )
        END
    END

    --Revert re-assign action party notification
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Revert re-assign action party notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Reassign Action Party request has been reverted for your further action: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to update the action item status:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Revert re-assign action party notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Revert re-assign action party notification'),
		Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Revert re-assign action party notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert re-assign action party notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert re-assign action party notification'))

         IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert re-assign action party notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Action Party (in Record)'))
                             AND IsDeleted = 0                               
                        )
         BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
            (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert re-assign action party notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Action Party (in Record)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            )
         END
    END

     --Action Pending Revised Due Date Approval
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Request revised due date notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Due Date Extension request pending for your approval: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Endorser,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to complete the task:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Current Due Date</th>
                    <th style="background-color: #d9d9d9; text-align: center;">New Due Date</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.DueDateDisplay]</td>
                    <td style="text-align: center;">[Model.RevisedDueDateDisplay]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification, signature is not required.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Request revised due date notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Request revised due date notification'),
		Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Request revised due date notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request revised due date notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request revised due date notification'))

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 0 -- ToList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Request revised due date notification'))
            AND WorkflowActorId NOT IN (SELECT wa.Id
                                            FROM WorkflowActor wa
                                            WHERE wa.IsDeleted = 0
                                            AND wa.Name in ('Endorser (in ReportUAUC)','ResumptionAuthority (in ReportUAUC)'))
    END

    --Due Date Extension Approval Notification
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Due Date Extension Approval Notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Due Date Extension request has been approved: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to complete the task:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">New Due Date</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.DueDateDisplay]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Due Date Extension Approval Notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Due Date Extension Approval Notification'),
		Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Due Date Extension Approval Notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Due Date Extension Approval Notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Due Date Extension Approval Notification'))

        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Due Date Extension Approval Notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Action Party (in Record)'))
                              AND IsDeleted = 0                               
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Due Date Extension Approval Notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Action Party (in Record)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ) 
        END
    END

    --Action Revised Due Date Reverted
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Revert Revised Due Date notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Due Date Extension request has been reverted for your further action: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to complete the task:
        </p>
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Due Date</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.DueDateDisplay]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Revert Revised Due Date notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Revert Revised Due Date notification'),
		Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Revert Revised Due Date notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert Revised Due Date notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert Revised Due Date notification'))
         
         IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert Revised Due Date notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Action Party (in Record)'))
                             AND IsDeleted = 0                                
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Revert Revised Due Date notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Action Party (in Record)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            ) 
        END
    END

    --Action Cancell  -  Action item cancellation approval notification
    IF EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE Name = N'Action item cancellation approval notification')
    BEGIN
        UPDATE EmailTemplate
        SET EmailSubject = 'UAUC_Action Item has been cancelled: [Model.ActionItemNo]',
        EmailBody = '
        <p>
            Dear UAUC Action Party,<br />
            <br />
            Please refer to the action item details below and click on Ref No. link to complete the task:
        <table>
            <tbody>
                <tr>
                    <th style="background-color: #d9d9d9; text-align: center;">Ref No</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action By</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Action Date &amp; Time</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Status</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Remarks</th>
                    <th style="background-color: #d9d9d9; text-align: center;">Task</th>
                </tr>
                <tr>
                    <td style="text-align: center;"><a href="[Model.Link]">[Model.ActionItemNo]</a></td>
                    <td style="text-align: center;">[Model.ActionBy]</td>
                    <td style="text-align: center;">[Model.ActionDate]</td>
                    <td style="text-align: center;">[Model.Status]</td>
                    <td style="text-align: center;">[Model.Remarks]</td>
                    <td style="text-align: center;">[Model.Task]</td>
                </tr>
            </tbody>
        </table>
        <p>
            <br />
            This is computer generated notification.
        </p>
        <img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png" />
        '
        WHERE Name = 'Action item cancellation approval notification'

        UPDATE WorkflowStateEmail
        SET Body = (SELECT et.EmailBody FROM EmailTemplate et WHERE NAME = 'Action item cancellation approval notification'),
		Subject = (SELECT et.EmailSubject FROM EmailTemplate et WHERE NAME = 'Action item cancellation approval notification')
        WHERE IsDeleted = 0
        AND EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item cancellation approval notification')

        UPDATE WorkflowStateEmailAuthorize
        SET IsDeleted = 1
        WHERE IsDeleted = 0
            --AND [Type] = 1 -- CcList
            AND WorkflowStateEmailId IN (SELECT ID 
                                            FROM WorkflowStateEmail wfe 
                                            WHERE IsDeleted = 0 
                                                AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item cancellation approval notification'))

        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item cancellation approval notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Action Party (in Record)'))
                             AND IsDeleted = 0
                        )
        BEGIN                                       
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item cancellation approval notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Action Party (in Record)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            )
        END

        IF NOT EXISTS (SELECT 1 
                       FROM [dbo].[WorkflowStateEmailAuthorize] 
                       WHERE [WorkflowStateEmailId] = (SELECT ID 
                                                      FROM WorkflowStateEmail wfe 
                                                      WHERE IsDeleted = 0 
                                                            AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item cancellation approval notification'))
                             AND [WorkflowActorId] = (SELECT wa.Id
                                                      FROM WorkflowActor wa
                                                      WHERE wa.IsDeleted = 0
                                                            AND wa.Name in ('Other Action Party (in Record)'))
                             AND IsDeleted = 0
                        )
        BEGIN
            INSERT INTO [dbo].[WorkflowStateEmailAuthorize]
                ([Id]
                ,[WorkflowStateEmailId]
                ,[WorkflowActorId]
                ,[Type]
                ,[IsDeleted]
                ,[InsertedById]
                ,[InsertedAt]
                ,[UpdatedById]
                ,[UpdatedAt])
            VALUES
                (NEWID()
                ,(SELECT ID 
                    FROM WorkflowStateEmail wfe 
                    WHERE IsDeleted = 0 
                        AND wfe.EmailTemplateId = (SELECT ID FROM EmailTemplate WHERE NAME = 'Action item cancellation approval notification'))
                ,(SELECT wa.Id
                    FROM WorkflowActor wa
                    WHERE wa.IsDeleted = 0
                        AND wa.Name in ('Other Action Party (in Record)'))
                ,0 -- ToList
                ,0
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
                ,N'00000000-0000-0000-0000-000000000000'
                , GETDATE()
            ) 
        END
    END
END