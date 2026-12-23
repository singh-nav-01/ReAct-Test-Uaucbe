using ClosedXML.Excel;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class ContractorRowModel
    {
        #region Properties

        public string Email { get; set; }

        public string Username { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string DisplayName { get; set; }

        public Guid? CredentialSourceId { get; set; }

        public string CredentialSourceName { get; set; }

        public string SuperiorLevel1Name { get; set; }

        public string Pin { get; set; }

        public bool Active { get; set; }

        public bool IsReporter { get; set; }

        public bool IsEndorser { get; set; }

        public bool IsViewer { get; set; }

        public bool IsDueDateExtensionApprover { get; set; }

        public bool IsOpuAdministrator { get; set; }

        public IXLWorksheet Worksheet { get; }

        public IXLRow Row { get; }

        public List<Guid> RoleIds { get; }

        public bool HasErrorAdded { get; set; }

        public string ValidationMessage { get; set; }

        #endregion

        #region Constructor

        public ContractorRowModel(IXLWorksheet worksheet, IXLRow row)
        {
            Worksheet = worksheet;
            Row = row;

            RoleIds = new List<Guid>();
        }

        #endregion
    }
}