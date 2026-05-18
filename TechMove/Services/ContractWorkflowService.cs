using System;
using TechMove.Models;

namespace TechMove.Services
{
    public interface IContractWorkflowService
    {
        bool ActivateContract(IContract contract);
    }

    public class ContractWorkflowService : IContractWorkflowService
    {
        public bool ActivateContract(IContract contract)
        {
            // 1. Core State Validation Rule
            if (contract.Status != "Draft")
            {
                // Can't activate something that isn't a fresh draft!
                return false;
            }

            // 2. Execute Polymorphic Validation Rules across Step 2 objects
            if (!contract.Validate())
            {
                return false; // Failed custom contract parameter checks
            }

            // 3. Complete Workflow State Mutation
            contract.Status = "Active";
            return true;
        }
    }
}