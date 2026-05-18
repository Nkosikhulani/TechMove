using System;
using TechMove.Models; // This allows the factory to find the IContract interface!

namespace TechMove.Factories
{
    public interface IContractFactory
    {
        IContract BuildInitialContract(string contractType, int clientId, string serviceLevel);
        IContract CreateContract(string contractType, string serviceLevel);
    }

    public class LogisticsContractFactory : IContractFactory
    {
        public IContract CreateContract(string contractType, string serviceLevel)
        {
            return contractType.ToLower() switch
            {
                "freight" => new FreightContract
                {
                    Status = "Draft",
                    ServiceLevel = serviceLevel
                },
                "warehouse" => new WarehouseContract
                {
                    Status = "Draft",
                    ServiceLevel = serviceLevel
                },
                _ => throw new ArgumentException($"Invalid contract type: {contractType}")
            };
        }

        public IContract BuildInitialContract(string contractType, int clientId, string serviceLevel)
        {
            var contract = CreateContract(contractType, serviceLevel);

            // Map the input parameters to our concrete contract instance
            if (contract is Contract baseContract)
            {
                baseContract.ClientId = clientId;
                baseContract.StartDate = DateTime.Now;
                baseContract.EndDate = DateTime.Now.AddMonths(12);
            }

            return contract;
        }
    }
}