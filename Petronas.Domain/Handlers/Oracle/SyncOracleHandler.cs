using MoreLinq;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SyncOracleHandler : BaseHandler, ICommandHandler<SyncOracleCommand, int>
    {
        private const string UpdateUserCompany = @"UPDATE u
SET u.CompanyOid = e.CompanyOid,
    u.OracleCompanyName = e.CompanyName
FROM dbo.AspNetUsers u
    JOIN oracle.EmployeeBasic e
        ON u.Email = e.Email COLLATE SQL_Latin1_General_CP1_CI_AS
WHERE u.CompanyOid IS NULL;
";
        public SyncOracleHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<int> ExecuteAsync(SyncOracleCommand request)
        {
            var stopwatch = Stopwatch.StartNew();

            //var countCompanyUpdate = await SyncOracleCompany(request);
            var countOrganizationUnitUpdate = await SyncOracleOrganizationUnit(request);
            var countEmployeeBasicUpdate = await SyncOracleEmployeeBasic(request);

            stopwatch.Stop();
            Console.WriteLine($"[FetchPhoto] Time spent: {stopwatch.Elapsed.Hours} hours, {stopwatch.Elapsed.Minutes} minutes, {stopwatch.Elapsed.Seconds} seconds, {stopwatch.Elapsed.Milliseconds} miliseconds.");

            var totalUpdated = countOrganizationUnitUpdate + countEmployeeBasicUpdate;
            return totalUpdated;
        }

        private async Task<int> SyncOracleCompany(SyncOracleCommand request)
        {
            var client = new HttpClient();
            try
            {
                client.BaseAddress = new Uri(request.IntegrationRootUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.GetAsync("api/SyncFromOrga/GetOrgaCompany");
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Call API get OracleCompany record error!");
                    return 0;
                }

                var datas = await Util.Deserialize<List<OracleCompanyModel>>(await response.Content.ReadAsStreamAsync());
                if (!datas.Any())
                {
                    Console.WriteLine("Don't have OracleCompany record to migrate");
                    return 0;
                }

                var distinctDatas = datas.GroupBy(d => d.Oid).Select(grp => grp.FirstOrDefault()).ToList();
                var tblCompany = distinctDatas.Select(d => new
                {
                    Id = d.Id,
                    Oid = d.Oid,
                    Name = d.Name,
                    Description = d.Description,
                    IsDeleted = d.IsDeleted,
                    InsertedAt = d.InsertedAt,
                    UpdatedAt = d.UpdatedAt,
                })
                        .ToDataTable();
                var sqlParam = new SqlParameter("InputTable", 0)
                {
                    TypeName = "[oracle].[tblCompany]",
                    SqlDbType = SqlDbType.Structured,
                    SqlValue = tblCompany,
                };
                var countUpdated = await unitOfWork.DataContext.ExecuteStoredProcedureNonQueryAsync(Constant.OracleStoreProcedure.SP_SYNC_COMPANY, sqlParam);
                Console.WriteLine("countCompanyUpdated = " + countUpdated);

                return countUpdated;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
            finally
            {
                client.Dispose();
            }

            return 0;
        }

        private async Task<int> SyncOracleOrganizationUnit(SyncOracleCommand request)
        {
            var client = new HttpClient();
            try
            {
                client.BaseAddress = new Uri(request.IntegrationRootUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.GetAsync("api/SyncFromOrga/getOrganizationUnit");
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Call API get OrganizationUnit record error!");
                    return 0;
                }

                var datas = await Util.Deserialize<List<OracleOrganizationUnitModel>>(await response.Content.ReadAsStreamAsync());
                if (!datas.Any())
                {
                    Console.WriteLine("Don't have OrganizationUnit record to migrate");
                    return 0;
                }

                var distinctDatas = datas.GroupBy(d => d.Oid).Select(grp => grp.FirstOrDefault()).ToList();
                var tblOrganizationUnit = distinctDatas.Select(addItem => new
                {
                    Id = addItem.Id,
                    Oid = addItem.Oid,
                    Name = addItem.Name,
                    Description = addItem.Description,
                    Attributes = addItem.Attributes,
                    IsDeleted = addItem.IsDeleted,
                    InsertedAt = addItem.InsertedAt,
                    UpdatedAt = addItem.UpdatedAt,
                })
                        .ToDataTable();
                var sqlParam = new SqlParameter("InputTable", 0)
                {
                    TypeName = "[oracle].[tblOrganizationUnit]",
                    SqlDbType = SqlDbType.Structured,
                    SqlValue = tblOrganizationUnit,
                };
                var countUpdated = await unitOfWork.DataContext.ExecuteStoredProcedureNonQueryAsync(Constant.OracleStoreProcedure.SP_SYNC_ORGANIZATION_UNIT, sqlParam);
                Console.WriteLine("countOrganizationUnitUpdated = " + countUpdated);

                return countUpdated;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
            finally
            {
                client.Dispose();
            }

            return 0;
        }

        private async Task<int> SyncOracleEmployeeBasic(SyncOracleCommand request)
        {
            var client = new HttpClient();
            try
            {
                client.BaseAddress = new Uri(request.IntegrationRootUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var pageSize = 9999999;
                var response = await client.GetAsync($"api/SyncFromOrga/GetEmployeeBasic?pagesize={pageSize}&pageindex=1");
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Call API get EmployeeBasic record error!");
                    return 0;
                }

                var datas = await Util.Deserialize<PaginatedResult<OracleEmployeeBasicModel>>(await response.Content.ReadAsStreamAsync());
                if (!datas.Items.Any())
                {
                    Console.WriteLine("Don't have EmployeeBasic record to migrate");
                    return 0;
                }
                //var distinctDatas = datas.Items.GroupBy(d => d.Oid).Select(grp => grp.FirstOrDefault()).ToList();
                //Console.WriteLine(distinctDatas.Count);

                var tblEmployeeBasic = datas.Items.Select(d => new
                {
                    Id = d.Id,
                    Oid = d.Oid,
                    Title = d.Title,
                    FirstName = d.FirstName,
                    LastName = d.LastName,
                    MiddleName = d.MiddleName,
                    FullName = d.FullName,
                    ADUsername = d.ADUsername,
                    Email = d.Email,
                    CompanyId = d.CompanyId,
                    CompanyOid = d.CompanyOid,
                    CompanyName = d.CompanyName,
                    OrgUnitId = d.OrgUnitId,
                    OrgUnitOid = d.OrgUnitOid,
                    OrgUnitName = d.OrgUnitName,
                    SuperiorId = d.SuperiorId,
                    SuperiorOid = d.SuperiorOid,
                    SuperiorName = d.SuperiorName,
                    DivisionCode = d.DivisionCode,
                    DepartmentCode = d.DepartmentCode,
                    PositionOid = d.PositionOid,
                    PositionName = d.PositionName,
                    PhoneNo = d.PhoneNo,
                    IsDeleted = d.IsDeleted,
                    InsertedAt = d.InsertedAt,
                    UpdatedAt = d.UpdatedAt,
                })
                        .ToDataTable();
                var sqlParam = new SqlParameter("InputTable", 0)
                {
                    TypeName = "[oracle].[tblEmployeeBasic]",
                    SqlDbType = SqlDbType.Structured,
                    SqlValue = tblEmployeeBasic,
                };
                var countUpdated = await unitOfWork.DataContext.ExecuteStoredProcedureNonQueryAsync(Constant.OracleStoreProcedure.SP_SYNC_EMPLOYEE_BASIC, sqlParam);
                Console.WriteLine("countEmployeeBasicUpdated = " + countUpdated);

                await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync(UpdateUserCompany);

                return countUpdated;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
            finally
            {
                client.Dispose();
            }

            return 0;
        }
    }
}