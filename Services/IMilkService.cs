namespace DairyManagementSystem.Services
{
    public interface IMilkService
    {
        decimal CalculateAmount(decimal quantity, decimal rate);
    }
}
