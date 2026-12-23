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
    public class CreateMdKeywordHandler : BaseHandler, ICommandHandler<CreateMDKeywordsCommand, bool>
    {
        public CreateMdKeywordHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(CreateMDKeywordsCommand request)
        {
            var existsKeyword = await unitOfWork.MDKeywordRepository.GetQuery(true)
                                            .Where(x => x.Name == request.Name)
                                            .AnyAsync();
            if (existsKeyword)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Keyword is already exists.");
            }

            var mdKeyword = new Model.Entities.MasterData.MDKeyword
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Type = request.Type,
                IsActive = request.IsActive,
            };

            unitOfWork.MDKeywordRepository.Add(mdKeyword);

            var duplicateKeywordMapping = request.ListKeywordMapping.GroupBy(x => x.Name)
                                          .Where(g => g.Count() > 1)
                                          .Select(y => y.Key)
                                          .FirstOrDefault();

            if (duplicateKeywordMapping != null)
            {
                throw new ArgumentException(Constant.ErrorFromServer + $"There is duplicate value exist for this tagging. " +
                    $"Please enter at least ONE nearest tagging word other than this");
            }

            var keywordMappingTemp = request.ListKeywordMapping.Select(x => x.Name).ToList();

            var keywordMappingExists = await unitOfWork.MDKeywordMappingRepository
                                                    .GetQuery(true)
                                                    .Where(x => keywordMappingTemp.Contains(x.Name)
                                                                    && x.MDKeywordId == mdKeyword.Id)
                                                    .FirstOrDefaultAsync();

            if (keywordMappingExists != null)
            {
                throw new ArgumentException(Constant.ErrorFromServer + $"There is duplicate value exist for this tagging. " +
                    $"Please enter at least ONE nearest tagging word other than this");
            }
            else
            {
                foreach (var item in request.ListKeywordMapping)
                {
                    var mdKeywordMapping = new Model.Entities.MasterData.MDKeywordMapping
                    {
                        Id = Guid.NewGuid(),
                        Name = item.Name,
                        MDKeywordId = mdKeyword.Id,
                        IsActive = request.IsActive,
                    };

                    unitOfWork.MDKeywordMappingRepository.Add(mdKeywordMapping);
                }
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
