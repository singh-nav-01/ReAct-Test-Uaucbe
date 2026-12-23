UPDATE EmailTemplate
SET EmailBody = '<style>
    table {
        border-collapse: collapse;
        margin: 25px 0;
        font-size: 0.9em;
        font-family: sans-serif;
        min-width: 400px;
        box-shadow: 0 0 20px rgba(0, 0, 0, 0.15);
    }

    table thead tr {
        background-color: #00a19c;
        color: #ffffff;
        text-align: left;
    }

    table tbody tr th {
        background-color: #00a19c !important;
        color: #ffffff;
        text-align: left;
    }

    table th,
    table td {
        padding: 12px 15px;
    }

    table tbody tr {
        border-bottom: 1px solid #dddddd;
    }

    table tbody tr:last-of-type {
        border-bottom: 2px solid #00a19c;
    }

    table tbody tr.active-row {
        font-weight: bold;
        color: #00a19c;
    }

    table tbody tr:first-child {
        background-color: #00a19c;
        color: #ffffff;
        text-align: left;
    }
</style>' + EmailBody
WHERE IsDeleted = 0
AND EmailBody NOT LIKE '<style>%'