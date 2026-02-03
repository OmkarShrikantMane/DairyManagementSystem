namespace DairyManagementSystem.Services
{
    public class MilkService : IMilkService
    {
        public decimal CalculateAmount(decimal quantity, decimal rate)
        {
            return quantity * rate;
        }
    }
}
