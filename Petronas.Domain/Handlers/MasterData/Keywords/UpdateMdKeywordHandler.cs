using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.Keywords;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Keywords
{
    public class UpdateMdKeywordHandler : BaseHandler, ICommandHandler<UpdateMDKeywordsCommand, bool>
    {
        public UpdateMdKeywordHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(UpdateMDKeywordsCommand request)
        {
            var keywordExists = await unitOfWork.MDKeywordRepository.GetQuery()
                                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id);
            if (keywordExists)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Keyword is already exists.");
            }

            var entityKeyword = await unitOfWork.MDKeywordRepository.GetQuery(true).FirstOrDefaultAsync(i => i.Id == request.Id);

            if (entityKeyword != null)
            {
                entityKeyword.Name = request.Name;
                entityKeyword.IsActive = request.IsActive;

                unitOfWork.MDKeywordRepository.Update(entityKeyword);

                var duplicateKeywordMapping = request.ListKeywordMapping.GroupBy(x => x.Name)
                                          .Where(g => g.Count() > 1)
                                          .Select(y => y.Key)
                                          .FirstOrDefault();

                if (duplicateKeywordMapping != null)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + $"There is duplicate value exist for this tagging. " +
                            $"Please enter at least ONE nearest tagging word other than this.");
                }

                var newKeywordMapping = request.ListKeywordMapping.Select(x => x.Name).ToList();

                var keywordMappingInDB = await unitOfWork.MDKeywordMappingRepository
                                                        .GetQuery(true)
                                                        .Where(x => x.MDKeywordId == entityKeyword.Id)
                                                        .ToListAsync();

                var keywordMappingInDBTemp = keywordMappingInDB.Select(x => x.Name);

                var addKeywordMapping = newKeywordMapping.Except(keywordMappingInDBTemp);

                if (addKeywordMapping.Any())
                {
                    foreach (var item in addKeywordMapping)
                    {
                        var mdKeywordMapping = new Model.Entities.MasterData.MDKeywordMapping
                        {
                            Id = Guid.NewGuid(),
                            Name = item,
                            MDKeywordId = entityKeyword.Id,
                            IsActive = request.IsActive,
                        };

                        unitOfWork.MDKeywordMappingRepository.Add(mdKeywordMapping);
                    }
                }

                var deleteKeywordMapping = keywordMappingInDBTemp.Except(newKeywordMapping);

                if (deleteKeywordMapping.Any())
                {
                    unitOfWork.MDKeywordMappingRepository.Delete(x => deleteKeywordMapping.Contains(x.Name));
                }

            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
