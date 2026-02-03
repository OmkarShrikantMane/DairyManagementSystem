namespace DairyManagementSystem.Models
{
    public class RateRule
    {
        public int RateRuleId { get; set; }

        public decimal MinFat { get; set; }
        public decimal MaxFat { get; set; }

        public decimal RatePerLiter { get; set; }
    }
}
