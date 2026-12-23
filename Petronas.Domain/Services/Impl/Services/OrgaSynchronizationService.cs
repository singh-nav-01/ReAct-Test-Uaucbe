using MoreLinq;
using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Data.OrgaService;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Services
{
    public interface IOrgaSynchronizationService
    {

    }
    public class OrgaSynchronizationService : IOrgaSynchronizationService
    {
        private readonly IPetronasUnitOfWork unitOfWork;
        private const string UpdateUserCompany = @"UPDATE u
SET u.CompanyOid = e.CompanyOid,
    u.OracleCompanyName = e.CompanyName
FROM dbo.AspNetUsers u
    JOIN oracle.EmployeeBasic e
        ON u.Email = e.Email COLLATE SQL_Latin1_General_CP1_CI_AS
WHERE u.CompanyOid IS NULL;
";
        public OrgaSynchronizationService(IPetronasUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task SyncFromOrganization()
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(ConfigurationManager.AppSettings[Constant.Configuration.ORGAUrl]),
            };
            var errorMessage = string.Empty;

            try
            {
                // Your username and password
                var username = ConfigurationManager.AppSettings[Constant.Configuration.ORGACredentialUserName];
                var password = ConfigurationManager.AppSettings[Constant.Configuration.ORGACredentialPassword];

                // Encode the username and password
                var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
                var credentials = Convert.ToBase64String(byteArray);
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                var currentDate = DateTime.Now;
                #region Sync Company
                var companyResponse = GetWithResponse<VCompanyResponse>(httpClient, "VCompany");
                if (companyResponse != null && companyResponse.Company != null && companyResponse.Company.Any())
                {
                    var companies = companyResponse.Company;
                    if (companies != null && companies.Any())
                    {
                        var dbCompanies = await unitOfWork.OracleCompanyRepository.GetQuery().Where(t => t.Oid.Length < 10).ToListAsync();
                        var dbCompanyOids = dbCompanies.Select(t => t.Oid).ToList();
                        //await petronasUnitOfWork.ExecuteSqlCommandAsync("TRUNCATE TABLE dbo.OrgaCompanies");
                        foreach (var company in dbCompanies)
                        {
                            var orgaCompany = companies.FirstOrDefault(t => t.Oid == company.Oid);
                            if (orgaCompany != null)
                            {
                                company.Description = orgaCompany.Description;
                                company.Name = orgaCompany.Name;
                                unitOfWork.OracleCompanyRepository.Update(company);
                            }
                        }

                        var newCompanies = companies.Where(t => !dbCompanyOids.Contains(t.Oid)).ToList();

                        foreach (var company in newCompanies)
                        {
                            var newCompany = new OracleCompany
                            {
                                Oid = company.Oid,
                                Name = company.Name,
                                Description = company.Description,
                                Id = Guid.NewGuid(),
                                InsertedAt = currentDate,
                                UpdatedAt = currentDate,
                            };
                            unitOfWork.OracleCompanyRepository.Add(newCompany);
                        }

                        await unitOfWork.SaveChangesAsync();
                    }
                }
                #endregion

                #region Sync Organization Unit

                var organizationResponse = GetWithResponse<VOrgUnitResponse>(httpClient, "VOrgUnit");
                if (organizationResponse != null && organizationResponse.VOrgUnit != null && organizationResponse.VOrgUnit.Any())
                {
                    var organizationUnits = organizationResponse.VOrgUnit;
                    var tblOrganizationUnit = organizationUnits.Select(addItem => new
                    {
                        Id = Guid.NewGuid(),
                        addItem.Oid,
                        addItem.Name,
                        addItem.Description,
                        addItem.Attributes,
                        IsDeleted = false,
                        InsertedAt = currentDate,
                        UpdatedAt = currentDate,
                    })
                        .ToDataTable();
                    var sqlParam = new SqlParameter("InputTable", 0)
                    {
                        TypeName = "[oracle].[tblOrganizationUnit]",
                        SqlDbType = SqlDbType.Structured,
                        SqlValue = tblOrganizationUnit,
                    };
                    var countUpdated = await unitOfWork.DataContext.ExecuteStoredProcedureNonQueryAsync(Constant.OracleStoreProcedure.SP_SYNC_ORGANIZATION_UNIT, sqlParam);
                }

                #endregion

                #region Sync User Data
                var pageNum = 1;
                var allUsers = new List<VEmployeeBasic2>();

                while (true)
                {
                    var employeeResponse = GetWithResponse<VEmployeeBasicResponse>(httpClient, $"VEmployeeBasic?pageNum={pageNum}");

                    if (employeeResponse?.VEmployeeBasic == null || !employeeResponse.VEmployeeBasic.Any())
                    {
                        break;
                    }
                    allUsers.AddRange(employeeResponse.VEmployeeBasic);
                    pageNum++;
                }
                if (allUsers.Any())
                {
                    var tblEmployeeBasic = allUsers.Select(d => new
                    {
                        Id = Guid.NewGuid(),
                        d.Oid,
                        d.Title,
                        d.FirstName,
                        d.LastName,
                        d.MiddleName,
                        d.FullName,
                        d.ADUsername,
                        d.Email,
                        d.CompanyId,
                        d.CompanyOid,
                        d.CompanyName,
                        d.OrgUnitId,
                        d.OrgUnitOid,
                        d.OrgUnitName,
                        d.SuperiorId,
                        d.SuperiorOid,
                        d.SuperiorName,
                        d.DivisionCode,
                        d.DepartmentCode,
                        d.PositionOid,
                        d.PositionName,
                        d.PhoneNo,
                        IsDeleted = false,
                        InsertedAt = currentDate,
                        UpdatedAt = currentDate,
                    }).ToDataTable();

                    var sqlParam = new SqlParameter("InputTable", 0)
                    {
                        TypeName = "[oracle].[tblEmployeeBasic]",
                        SqlDbType = SqlDbType.Structured,
                        SqlValue = tblEmployeeBasic,
                    };
                    var countUpdated = await unitOfWork.DataContext.ExecuteStoredProcedureNonQueryAsync(Constant.OracleStoreProcedure.SP_SYNC_EMPLOYEE_BASIC, sqlParam);

                }
            }
            catch (Exception)
            {
                //ignore
            }
            finally
            {
                httpClient.Dispose();
            }
            #endregion
        }

        public async Task UpdateUserInformation()
        {
            await unitOfWork.DataContext.Database.ExecuteSqlCommandAsync(UpdateUserCompany);
        }


        private T GetWithResponse<T>(HttpClient client, string resourceName) where T : class
        {
            try
            {
                var response = client.GetAsync(resourceName).Result;
                var responseContent = response.Content.ReadAsStringAsync().Result;

                // Deserialize the JSON response into the object
                var result = JsonConvert.DeserializeObject<T>(responseContent);
                return result;
            }
            catch
            {
                return null;
            }
        }
    }
}
