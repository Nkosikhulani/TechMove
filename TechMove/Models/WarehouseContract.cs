namespace TechMove.Models
{
    public class WarehouseContract : Contract, IContract
    {
        public decimal StorageCapacity { get; set; }

        public bool Validate()
        {
            return StartDate < EndDate && StorageCapacity > 0;
        }
    }
}