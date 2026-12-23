using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Jobs
{
    public interface IImportLocationStructureJob
    {
        #region Methods

        /// <summary>
        /// Import user into system asynchronously.
        /// </summary>
        /// <returns></returns>
        Task ImportLocationStructureAsync(Guid importTemplateUploadHistoryId, Guid selectedOpuId);

        #endregion
    }
}