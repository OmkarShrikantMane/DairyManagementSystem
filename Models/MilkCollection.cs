using System.ComponentModel.DataAnnotations;

namespace DairyManagementSystem.Models
{
    public class MilkCollection
    {
        public int MilkCollectionId { get; set; }   // FIXED

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        public int FarmerId { get; set; }

        public Farmer? Farmer { get; set; }

        [Required]
        [Range(0.5, 100)]
        public decimal Quantity { get; set; }

        [Required]
        [Range(1, 15)]
        public decimal Fat { get; set; }

        [Required]
        [Range(10, 200)]
        public decimal Rate { get; set; }

        public string Session { get; set; } = "Morning";

      

        public decimal Amount { get; set; }
    }
}
