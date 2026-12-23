using DocumentFormat.OpenXml.EMMA;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.ExternalService;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.ExternalService;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ExternalService
{
    public class MarsKpiHandler : ICommandHandler<MarsKpiCommand, MarsKpiModel>
    {
        private readonly IPetronasUnitOfWork _unitOfWork;

        public MarsKpiHandler(IPetronasUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MarsKpiModel> ExecuteAsync(MarsKpiCommand request)
        {
            var result = new MarsKpiModel();
            var query = _unitOfWork.UAUCReportRepository.GetQuery(t =>
                t.MDEnterpriseId == request.EnterpriseId && t.ObservationDateTime.HasValue &&
                t.ObservationDateTime.Value.Year == request.Year && t.ObservationDateTime.Value.Month == request.Month);

            var lstLocationParentIds = await _unitOfWork.MDLocationRepository
                .GetQuery(t => t.MDEnterpriseId == request.EnterpriseId).Select(t => new LocationParentIdModel() { Id = t.Id, LocationParentId = t.LocationParentId })
                .ToListAsync();
            var lstLocationIds = new List<Guid>();

            if (request.LocationId.HasValue)
            {
                //var locationId = _unitOfWork.MDLocationRepository.GetQuery(t => t.Id == request.LocationId)
                //    .Select(t => t.Id).FirstOrDefault();
                //if (locationId == Guid.Empty)
                //{
                //    return new MarsKpiModel();
                //}

                var mappingIds = _unitOfWork.MDLocationMarsMappingRepository
                    .GetQuery(t => t.LocationId == request.LocationId).Select(t => t.MappingIds).FirstOrDefault();

                if (!string.IsNullOrEmpty(mappingIds))
                {
                    try
                    {
                        var lstMappingLocationIds = mappingIds.Split(';').Select(t => new Guid(t)).ToList();
                        foreach (var locationId in lstMappingLocationIds)
                        {
                            lstLocationIds.AddRange(EnterpriseLocationHelper.GetAllChildLocationIds(
                                lstLocationParentIds,
                                locationId, null));
                        }

                        lstLocationIds = lstLocationIds.Distinct().ToList();
                    }
                    catch
                    {
                        lstLocationIds = EnterpriseLocationHelper.GetAllChildLocationIds(lstLocationParentIds,
                            request.LocationId.Value, null);
                    }
                }
                else
                {
                    lstLocationIds = EnterpriseLocationHelper.GetAllChildLocationIds(lstLocationParentIds,
                        request.LocationId.Value, null);
                }


                query = query.Where(t => lstLocationIds.Contains(t.LocationId.Value));
            }

            var lstStatus = new List<string>
            {
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed
            };
            query = query.Where(t => lstStatus.Contains(t.Status));

            if (request.InternalNames == null || !request.InternalNames.Any() ||
                request.InternalNames.Contains("NumberofUnsafeAct") || request.InternalNames.Any(t => t.Contains("NumberofUnsafeAct")))
            {
                var kpiQuery = query.Where(t => t.IsUnsafeAct);
                await AddResultDataInKpis(result, kpiQuery, "NumberofUnsafeAct");
            }

            if (request.InternalNames == null || !request.InternalNames.Any() ||
                request.InternalNames.Contains("NumberofUnsafeCondition") || request.InternalNames.Any(t => t.Contains("NumberofUnsafeCondition")))
            {
                var kpiQuery = query.Where(t => t.IsUnsafeCondition);
                await AddResultDataInKpis(result, kpiQuery, "NumberofUnsafeCondition");
            }

            if (request.InternalNames == null || !request.InternalNames.Any() ||
                request.InternalNames.Contains("NumberofSafeAct") || request.InternalNames.Any(t => t.Contains("NumberofSafeAct")))
            {
                var kpiQuery = query.Where(t => t.IsSafeAct);
                await AddResultDataInKpis(result, kpiQuery, "NumberofSafeAct");
            }

            if (request.InternalNames == null || !request.InternalNames.Any() ||
                request.InternalNames.Contains("StopWorkAuthorityIssued") || request.InternalNames.Any(t => t.Contains("StopWorkAuthorityIssued")))
            {
                result.Kpis.Add(await GetSwaData(query));
            }

            return result;
        }

        private static async Task AddResultDataInKpis(MarsKpiModel result, IQueryable<UAUCReport> kpiQuery, string internalName)
        {
            var model = new MarsKpiItemModel()
            {
                InternalName = internalName,
            };

            if (kpiQuery.Any())
            {
                var kpiQueryInfo = await kpiQuery.OrderByDescending(t => t.UpdatedAt).Select(t => new { t.UpdatedAt, UserUpdate = t.UpdatedBy.DisplayName, t.Remark }).FirstOrDefaultAsync();

                model.Value = await kpiQuery.CountAsync();
                model.LastUpdatedAtDateTime = kpiQueryInfo?.UpdatedAt;
                model.UpdatedBy = kpiQueryInfo?.UserUpdate;
                model.Remarks = kpiQueryInfo?.Remark;
                model.LastUpdatedAt = model.LastUpdatedAtDateTime.HasValue ? model.LastUpdatedAtDateTime.Value.ToString("dd MMM yyyy hh:mm:ss tt") : string.Empty;
            }

            result.Kpis.Add(model);
        }

        public async Task<MarsKpiItemModel> GetSwaData(IQueryable<UAUCReport> query)
        {
            var kpiItem = new MarsKpiItemModel()
            {
                InternalName = "StopWorkAuthorityIssued",
                ReferenceIds = new List<MarsKpiReferenceItemModel>(),
            };

            var lstSwa = await query.Where(t =>
                                                t.StopWork.HasValue &&
                                                t.StopWork.Value &&
                                                t.ObservationDateTime.HasValue)
                .Select(t =>
                new
                {
                    t.ObservationDateTime,
                    t.Observation,
                    t.LevelId,
                    SwaCategoryName = t.SWACategory.Name,
                    t.Status,
                    t.Id,
                    t.UpdatedAt,
                    t.ReportNo,
                    UserUpdate = t.UpdatedBy.DisplayName,
                    t.Remark,
                }).ToListAsync();

            if (lstSwa.Any())
            {
                var dicLevels = await _unitOfWork.EnumerationItemRepository.GetQuery(t => t.Enumeration.Name == "Level")
                    .ToDictionaryAsync(t => t.Id, t => t.Name);
                //var dicSwaCategory = await _unitOfWork.MDSWACategoryRepository.GetQuery()

                var stringType = typeof(string).FullName;
                //    .ToDictionaryAsync(t => t.Id, t => t.Name);
                var references = lstSwa.Select(t => new MarsKpiReferenceItemModel()
                {
                    Id = t.Id,
                    LastUpdatedAt = t.UpdatedAt,
                    UpdatedBy = t.UserUpdate,
                    Remarks = t.Remark,
                    Properties = new List<MarsKpiRefecenceItemPropertyModel>()
                    {
                        new MarsKpiRefecenceItemPropertyModel()
                        {
                            SubFieldName = "EventDate",
                            SubFieldType = "System.DateTime",
                            SubFieldValue = t.ObservationDateTime.Value.ToString("O")
                        },
                        new MarsKpiRefecenceItemPropertyModel()
                        {
                            SubFieldName = "Description",
                            SubFieldType = stringType,
                            SubFieldValue = t.Observation
                        },
                        new MarsKpiRefecenceItemPropertyModel()
                        {
                            SubFieldName = "LevelOfSwa",
                            SubFieldType = stringType,
                            SubFieldValue = t.LevelId.HasValue && dicLevels.ContainsKey(t.LevelId.Value)
                                ? dicLevels[t.LevelId.Value]
                                : string.Empty
                        },
                        new MarsKpiRefecenceItemPropertyModel()
                        {
                            SubFieldName = "CategoryOfSwa",
                            SubFieldType = stringType,
                            SubFieldValue = t.SwaCategoryName
                        },
                        new MarsKpiRefecenceItemPropertyModel()
                        {
                            SubFieldName = "Status",
                            SubFieldType = stringType,
                            SubFieldValue = t.Status
                        },
                        new MarsKpiRefecenceItemPropertyModel()
                        {
                            SubFieldName = "ReferenceNo",
                            SubFieldType = stringType,
                            SubFieldValue = t.ReportNo
                        },
                    }
                }).ToList();

                var lstSwaInfo = lstSwa.OrderByDescending(t => t.UpdatedAt).Select(t => new { t.UpdatedAt, t.UserUpdate, t.Remark })
                      .FirstOrDefault();
                kpiItem.ReferenceIds = references;
                kpiItem.LastUpdatedAtDateTime = lstSwaInfo?.UpdatedAt;
                kpiItem.LastUpdatedAt = kpiItem.LastUpdatedAtDateTime.HasValue ? kpiItem.LastUpdatedAtDateTime.Value.ToString("dd MMM yyyy hh:mm:ss tt") : string.Empty;
                kpiItem.Value = lstSwa.Count;
                kpiItem.UpdatedBy = lstSwaInfo?.UserUpdate;
                kpiItem.Remarks = lstSwaInfo?.Remark;
            }

            return kpiItem;
        }
    }
}
