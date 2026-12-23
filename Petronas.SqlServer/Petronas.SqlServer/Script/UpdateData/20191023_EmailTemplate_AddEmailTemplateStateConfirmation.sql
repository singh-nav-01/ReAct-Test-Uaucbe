IF NOT EXISTS (SELECT * FROM EmailTemplate WHERE Name='UAUC Report has been forwarded notification')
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
N'UAUC Report has been forwarded notification',
N'Once Endorser forwarded UAUC Report',
N'UAUC Report has been forwarded notification: [Model.ReportNo]',
N'<p>Dear Person In Charge,<br /><br />
UAUC Report No: <a href="[Model.Link]">[Model.ReportNo]</a>
hyperlink has been forwarded. Please refer to the Report detail status table below for your action:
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

IF NOT EXISTS (SELECT * FROM EmailTemplate WHERE Name='UAUC Report has been closed is Vendor HSE notification')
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
N'UAUC Report has been closed is Vendor HSE notification',
N'UAUC Report has been closed is Vendor HSE notification',
N'UAUC – UAUC Closure Thank You',
N'<p>Dear [Model.Reporter],<br /><br />
Please be informed that this UAUC report is now classified as a HSE related matter.
</p>

<table>
<tbody>
<tr>
<th style="background-color:#d9d9d9; text-align:center">Name</th>
<th style="background-color:#d9d9d9; text-align:center">Mobile / Ext. Number</th>
<th style="background-color:#d9d9d9; text-align:center">Level/Tower</th>
<th style="background-color:#d9d9d9; text-align:center">Email</th>
<th style="background-color:#d9d9d9; text-align:center">Descriptions</th>
</tr>
<tr>
<td style="text-align:center">[Model.Reporter]</td>
<td style="text-align:center">[Model.ReporterMobile]</td>
<td style="text-align:center">[Model.Location]</td>
<td style="text-align:center">[Model.ReporterEmail]</td>
<td style="text-align:center">[Model.Observation]</td>
</tr>
</tbody>
</table>

<p><br />
We thank you for your initiative to report this UAUC. Action will be taken in due course by KLCC Urus Harta.<br />
<br />
<b>Thank you,</b></br>
Tenant Care</p>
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