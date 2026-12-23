using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Jobs
{
    public interface IImportUserTemplateJob
    {
        #region Methods

        /// <summary>
        /// Import user into system asynchronously.
        /// </summary>
        /// <returns></returns>
        Task ImportUserAsync(Guid importTemplateUploadHistoryId, Guid id);

        #endregion
    }
}