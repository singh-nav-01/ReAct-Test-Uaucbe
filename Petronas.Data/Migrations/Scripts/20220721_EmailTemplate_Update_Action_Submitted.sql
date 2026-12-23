UPDATE dbo.EmailTemplate
SET EmailBody = '<style>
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
<p>Dear UAUC Action Party,<br /> <br /> Action Item Reference No. <a href="[Model.Link]">[Model.ActionItemNo]</a> has
    been submitted. Please refer to the HSE detail status table below for your action:<br /> &nbsp;</p>
<table>
    <tbody>
        <tr>
            <th style="text-align:center">Ref No</th>
            <th style="text-align:center">Task</th>
            <th style="text-align:center">Action By</th>
            <th style="text-align:center">Action Date &amp; Time</th>
            <th style="text-align:center">Status</th>
            <th style="text-align:center">Action Description</th>
            <th style="text-align:center">Action Item Due Date</th>
        </tr>
        <tr>
            <td style="text-align:center">[Model.ActionItemNo]</td>
            <td style="text-align:center">Require Completing</td>
            <td style="text-align:center">[Model.ActionBy]</td>
            <td style="text-align:center">[Model.ActionDate]</td>
            <td style="text-align:center">Action Submitted</td>
            <td style="text-align:center">[Model.ActionDescription]</td>
            <td style="text-align:center">[Model.DueDateDisplay]</td>
        </tr>
    </tbody>
</table> <br /> Below is the Finding details for your reference: <br /><br />
<table>
    <tbody>
        <tr>
            <th style="text-align:center">Finding</th>
            <th style="text-align:center">Location</th>
            <th style="text-align:center">Exact Location</th>
            <th style="text-align:center">Attachment</th>
        </tr>
        <tr>
            <td style="text-align:center">[Model.FindingDetails]</td>
            <td style="text-align:center">[Model.Location]</td>
            <td style="text-align:center">[Model.ExactLocation]</td>
            <td style="text-align:left">[Model.Attachment] </td>
        </tr>
    </tbody>
</table>
<p><br /> <br /> Please click on the Action Item Reference No. link above to view the record detail.<br /> <br /> This
    is computer generated notification, signature is not required.</p>

<img src="https://hsseuauc.petronas.com/api/content/images/footer-email.png">'
WHERE Name = 'Action Submitted Notification';