using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Jobs
{
    public interface IImportChecklistTemplateJob
    {
        #region Methods

        /// <summary>
        /// Import user into system asynchronously.
        /// </summary>
        /// <returns></returns>
        Task ImportChecklistAsync(Guid importTemplateUploadHistoryId, Guid selectedOpuId);

        #endregion
    }
}