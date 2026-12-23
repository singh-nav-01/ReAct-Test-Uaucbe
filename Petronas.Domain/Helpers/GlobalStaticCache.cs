using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Helpers
{
    public static class GlobalStaticCache
    {

        private static List<CredentialSource> _listCredentialSources;
        public static List<CredentialSource> ListCredentialSources
        {
            get
            {
                if (_listCredentialSources == null)
                {
                    using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                    {
                        _listCredentialSources = unitOfWork.CredentialSourceRepository.GetQuery().ToList();
                    }
                }

                return _listCredentialSources;
            }
        }

        private static List<MDAccessRightViewModel> _listAccessRight;
        public static List<MDAccessRightViewModel> ListAccessRight
        {
            get
            {
                if (_listAccessRight == null)
                {
                    using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                    {
                        _listAccessRight = unitOfWork.MDAccessRightRepository.GetQuery().Select(x => new MDAccessRightViewModel
                        {
                            Id = x.Id,
                            Name = x.Name,
                        }).ToList();
                    }
                }

                return _listAccessRight;
            }
        }

        private static List<RoleAccessRightMappingViewModel> _roleAccessRightMappings;
        public static List<RoleAccessRightMappingViewModel> RoleAccessRightMappings
        {
            get
            {
                if (_roleAccessRightMappings == null)
                {
                    using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                    {
                        _roleAccessRightMappings = unitOfWork.RoleAccessRightMappingRepository.GetQuery().Select(x => new RoleAccessRightMappingViewModel
                        {
                            RoleId = x.RoleId,
                            MDAccessRightId = x.MDAccessRightId,
                        }).ToList();
                    }
                }

                return _roleAccessRightMappings;
            }
        }

        private static List<KeyValueViewModel> _listCredentialSourceKeyValue;
        public static List<KeyValueViewModel> ListCredentialSourceKeyValue
        {
            get
            {
                if (_listCredentialSourceKeyValue == null)
                {
                    _listCredentialSourceKeyValue = ListCredentialSources.Select(m => new KeyValueViewModel()
                    {
                        IdGuid = m.Id,
                        Name = m.DomainName
                    })
                    .ToList();
                }

                return _listCredentialSourceKeyValue;
            }
        }

        public static List<KeyValueViewModel> CredentialSourceListHasFullInfo
        {
            get
            {
                if (_listCredentialSourceKeyValue == null)
                {
                    _listCredentialSourceKeyValue = ListCredentialSources
                        .Where(p => !string.IsNullOrEmpty(p.UserName) && !string.IsNullOrEmpty(p.Password) && !string.IsNullOrEmpty(p.ConnectionString))
                        .Select(m => new KeyValueViewModel()
                        {
                            IdGuid = m.Id,
                            Name = m.DomainName
                        }).ToList();
                }

                return _listCredentialSourceKeyValue;
            }
        }

        private static List<Petronas.Domain.ViewModel.Common.TreeNodeViewModel> _listEnterprise;
        public static List<Petronas.Domain.ViewModel.Common.TreeNodeViewModel> ListEnterprises
        {
            get
            {
                if (_listEnterprise == null)
                {
                    using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                    {
                        _listEnterprise = unitOfWork.MDEnterpriseRepository.GetQuery()
                            .OrderBy(m => m.Order)
                            .ThenBy(m => m.Name)
                            .Select(r => new Petronas.Domain.ViewModel.Common.TreeNodeViewModel
                            {
                                Id = r.Id,
                                Name = r.Name,
                                ParentId = r.EnterpriseParentId,
                                EnterpriseTypeName = r.EnterpriseType.Name,
                            })
                            .ToList();
                    }
                }

                return _listEnterprise;
            }
        }
    }
}
