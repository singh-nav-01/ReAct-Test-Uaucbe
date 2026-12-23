using Autofac;
using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.IGA;
using Petronas.Domain.ViewModel.IGA;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.IGA
{
    public class IgaGetTreeHandler : BaseHandler, ICommandHandler<IgaGetTreeCommand, AppResult<IgaTreeDto>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly IStorageUnitOfWork _storageUnitOfWork;
        public bool EndorsementWorkflow { get; set; } = true;

        public IgaGetTreeHandler(IPetronasUnitOfWork unitOfWork,
            IComponentContext componentContext,
            IApplicationSignInManager signInManager,
            IStorageUnitOfWork storageUnitOfWork) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _storageUnitOfWork = storageUnitOfWork;
        }

        public async Task<AppResult<IgaTreeDto>> ExecuteAsync(IgaGetTreeCommand request)
        {
            var trees = await unitOfWork.MDEnterpriseRepository.GetQuery().AsNoTracking().Select(t => new IgaTreeRawDto()
            {
                Id = t.Id,
                LevelType = "Enterprise",
                Name = t.Name,
                ParentId = t.EnterpriseParentId
            }).ToListAsync();

            trees.AddRange(await unitOfWork.MDLocationRepository.GetQuery().AsNoTracking().Select(t => new IgaTreeRawDto()
            {
                Id = t.Id,
                LevelType = "Location",
                Name = t.Name,
                ParentId = t.LocationParentId ?? t.MDEnterpriseId
            }).ToListAsync());

            var root = trees.Where(t => !t.ParentId.HasValue).Select(t => new IgaTreeDto()
            { Id = t.Id, LevelType = t.LevelType, Name = t.Name }).FirstOrDefault();

            if (root != null)
            {
                AddChildren(root, trees);
            }

            return new AppResult<IgaTreeDto>(root);
        }

        public void AddChildren(IgaTreeDto parent, List<IgaTreeRawDto> data)
        {
            parent.Children = data.Where(t => t.ParentId == parent.Id).Select(t => new IgaTreeDto()
            { Id = t.Id, LevelType = t.LevelType, Name = t.Name }).ToList();
            foreach (var child in parent.Children)
            {
                AddChildren(child, data);
            }
        }
    }
}
