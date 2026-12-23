using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Model.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class FakeDataHandler : BaseHandler, ICommandHandler<FakeDataCommand, bool>
    {
        #region Constructor
        public FakeDataHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        public async Task<bool> ExecuteAsync(FakeDataCommand request)
        {
            var uaucReportIds = unitOfWork.UAUCReportRepository.GetQuery().Select(d => d.Id).ToList();
            var uAUCAnalyticZetos = unitOfWork.UAUCAnalyticZetoRepository.GetQuery().ToList();
            var analiticIds = unitOfWork.UAUCAnalyticRepository.GetQuery().Select(d => d.Id).ToList();
            int count = 0;

            foreach (var reportId in uaucReportIds)
            {
                if (!analiticIds.Any(x => x == reportId))
                {
                    var random = new Random();
                    int index = random.Next(uAUCAnalyticZetos.Count);

                    var array = new[] { false, false, false };
                    array[RandomNumber(0, array.Length - 1)] = true;

                    var entity = new UAUCAnalytic
                    {
                        Id = reportId,
                        PotentialZeto = uAUCAnalyticZetos[index],
                        IllnessInjury = array[0],
                        FireExplosion = array[1],
                        Lopc = array[2],
                        Rid = (byte)RandomNumber(),
                        PoorQuality = RandomTrueFalse(),
                    };

                    unitOfWork.UAUCAnalyticRepository.AddOrUpdate(h => h.Id, entity);
                    count++;
                }

                if (count == 10000)
                {
                    await unitOfWork.SaveChangesAsync();
                    count = 0;
                }
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #region Private Methods

        private bool RandomTrueFalse()
        {
            return DateTime.Now.Millisecond % 2 == 0;
        }

        private int RandomNumber()
        {
            int min = 1;
            int max = 5;
            Random random = new Random();
            return random.Next(min, max);
        }

        private int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }

        #endregion
    }
}
