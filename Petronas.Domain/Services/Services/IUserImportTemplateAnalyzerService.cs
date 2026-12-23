using ClosedXML.Excel;
using Petronas.Domain.Models;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using System.Collections.Generic;

namespace Petronas.Domain.Services.Services
{
    public interface IUserImportTemplateAnalyzerService
    {
        #region Methods

        /// <summary>
        /// Find contractors from excel workbook.
        /// </summary>
        /// <returns></returns>
        List<ContractorRowModel> FindContractorsFromExcelWorkbook(XLWorkbook xlWorkbook,
            Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource,
            Dictionary<string, ApplicationRole> nameToRole,
            ref int errorsCounter);

        /// <summary>
        /// Find staffs from excel workbook.
        /// </summary>
        /// <param name="xlWorkbook"></param>
        /// <param name="credentialSourceNameToCredentialSource"></param>
        /// <param name="nameToRole"></param>
        /// <param name="errorsCounter"></param>
        /// <returns></returns>
        List<ContractorRowModel> FindStaffsFromExcelWorkbook(XLWorkbook xlWorkbook,
            Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource,
            Dictionary<string, ApplicationRole> nameToRole,
            ref int errorsCounter);

        /// <summary>
        /// Find value in dictionary.
        /// Regardless key case sensitive.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dictionary"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        TValue FindValueInDictionary<TValue>(Dictionary<string, TValue> dictionary, string key);

        #endregion
    }
}