using LoadTransactionAPI.Data;
using LoadTransactionAPI.Models;

namespace LoadTransactionAPI.Services
{
    public class AppService
    {
        private readonly DataService dataService;

        public AppService(DataService dataService) 
        {
            this.dataService = dataService;
        }

        public List<Load> ViewLoads()
        {
            return dataService.GetAll();
        }

        public Load? GetLoad(int id)
        {
            return dataService.GetById(id);
        }

        public void AddLoad(
        string mobile,
        string network,
        string amount)
        {
            var load = new Load
            {
                MobileNumber = mobile,
                Network = network,
                Amount = amount
            };

            dataService.Add(load);
        }

        public void UpdateLoad(
        int id,
        string mobile,
        string network,
        string amount)
        {
            var load = new Load
            {
                Id = id,
                MobileNumber = mobile,
                Network = network,
                Amount = amount
            };

            dataService.Update(id, load);
        }

        public void DeleteLoad(int id)
        {
            dataService.Delete(id);
        }
    }
}