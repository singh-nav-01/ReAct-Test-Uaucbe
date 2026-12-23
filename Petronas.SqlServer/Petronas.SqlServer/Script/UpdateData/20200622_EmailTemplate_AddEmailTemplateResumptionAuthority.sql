IF NOT EXISTS (SELECT * FROM EmailTemplate WHERE Name='UAUC Report has been submitted notification')
BEGIN
INSERT INTO EmailTemplate
(
Id
,Name
,Description
,EmailSubject
,EmailBody
,IsActive
,IsDeleted
,InsertedById
,InsertedAt
,UpdatedById
,UpdatedAt
)
VALUES
(
NEWID(),
N'UAUC Report has been submitted notification',
N'Once Reporter submitted UAUC Report',
N'UAUC Report Submission Notification: [Model.ReportNo]',
N'<p>Dear Person In Charge,<br /><br />
UAUC Report No: <a href="[Model.Link]">[Model.ReportNo]</a>
hyperlink has been submitted. Please refer to the Report detail status table below for your action:
</p>

<table>
<tbody>
<tr>
<th style="background-color:#d9d9d9; text-align:center">No</th>
<th style="background-color:#d9d9d9; text-align:center">Task</th>
<th style="background-color:#d9d9d9; text-align:center">Action By</th>
<th style="background-color:#d9d9d9; text-align:center">Action Date &amp; Time</th>
<th style="background-color:#d9d9d9; text-align:center">Status</th>
</tr>
<tr>
<td style="text-align:center">[Model.ReportNo]</td>
<td style="text-align:center">[Model.Task]</td>
<td style="text-align:center">[Model.ActionBy]</td>
<td style="text-align:center">[Model.ActionDate]</td>
<td style="text-align:center">[Model.Status]</td>
</tr>
</tbody>
</table>

<p><br />
Please click on the UAUC Report No link above to view the Report record detail.<br />
<br />
This is computer generated notification, signature is not required.</p>
',
1,
0,
'00000000-0000-0000-0000-000000000000',
GETDATE(),
'00000000-0000-0000-0000-000000000000',
GETDATE()
)
END
GO

IF NOT EXISTS (SELECT * FROM EmailTemplate WHERE Name='UAUC Report has been approved notification')
BEGIN
INSERT INTO EmailTemplate
(
Id
,Name
,Description
,EmailSubject
,EmailBody
,IsActive
,IsDeleted
,InsertedById
,InsertedAt
,UpdatedById
,UpdatedAt
)
VALUES
(
NEWID(),
N'UAUC Report has been approved notification',
N'Once Resumption Authority approved UAUC Report',
N'UAUC Report has been approved: [Model.ReportNo]',
N'<p>Dear Person In Charge,<br /><br />
UAUC Report No: <a href="[Model.Link]">[Model.ReportNo]</a>
hyperlink has been approved. Please refer to the Report detail status table below for your action:
</p>

<table>
<tbody>
<tr>
<th style="background-color:#d9d9d9; text-align:center">No</th>
<th style="background-color:#d9d9d9; text-align:center">Task</th>
<th style="background-color:#d9d9d9; text-align:center">Action By</th>
<th style="background-color:#d9d9d9; text-align:center">Action Date &amp; Time</th>
<th style="background-color:#d9d9d9; text-align:center">Status</th>
</tr>
<tr>
<td style="text-align:center">[Model.ReportNo]</td>
<td style="text-align:center">[Model.Task]</td>
<td style="text-align:center">[Model.ActionBy]</td>
<td style="text-align:center">[Model.ActionDate]</td>
<td style="text-align:center">[Model.Status]</td>
</tr>
</tbody>
</table>

<p><br />
Please click on the UAUC Report No link above to view the Report record detail.<br />
<br />
This is computer generated notification, signature is not required.</p>
',
1,
0,
'00000000-0000-0000-0000-000000000000',
GETDATE(),
'00000000-0000-0000-0000-000000000000',
GETDATE()
)
END
GO