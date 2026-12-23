using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ExternalService
{
    public class AIIRADataCommand : ICommand
    {
        public string Location { get; set; }
    }

    public class AIIRADataModel
    {
        public Guid Id { get; set; }
        public string Opu { get; set; }
        public string Location { get; set; }
        public string ExactLocation { get; set; }
        public string Category { get; set; }
    }
    public class AIIRADataHandler : ICommandHandler<AIIRADataCommand, AppResult<List<AIIRADataModel>>>
    {
        private readonly IPetronasUnitOfWork _unitOfWork;

        public AIIRADataHandler(IPetronasUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AppResult<List<AIIRADataModel>>> ExecuteAsync(AIIRADataCommand query)
        {
            try
            {
                if (query is null || string.IsNullOrEmpty(query.Location))
                {
                    return AppResult<List<AIIRADataModel>>.Fail("The Location field is required");
                }
                var rawQuery = @"SELECT 
    r.Id, 
    m.Name AS Opu, 
    l.Name AS Location, 
    r.ExactLocation AS ExactLocation, 
    r.ParentChecklistNames AS Category 
FROM 
    dbo.UAUCReport r
JOIN 
    dbo.MDLocation l ON r.LocationId = l.Id
JOIN 
    dbo.MDEnterprise m ON r.MDEnterpriseId = m.Id
JOIN 
    dbo.UAUCAnalytic u ON r.Id = u.Id
WHERE 
    l.Name = @Location And r.IsDeleted = 0";

                var parameter = new SqlParameter("@Location", query.Location);

                var result = _unitOfWork.SqlQuery<AIIRADataModel>(rawQuery, parameter);
                return new AppResult<List<AIIRADataModel>>(result);
            }
            catch (Exception ex)
            {
                return AppResult<List<AIIRADataModel>>.Fail(StringFormatHelper.GetErrorMessage(ex));
            }
        }


    }
}
