using System.Threading.Tasks;

namespace Petronas.LocationJobService
{
    static class Program
    {
        static void Main(string[] args)
        {
            MainAsync(args).Wait();
        }

        static async Task MainAsync(string[] args)
        {
            var locationJobHelper = new LocationJobHelper();
            await locationJobHelper.UpdateLocationJob();
        }
    }
}