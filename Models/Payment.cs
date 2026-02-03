using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairyManagementSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int FarmerId { get; set; }

        [ForeignKey("FarmerId")]
        public Farmer Farmer { get; set; }   // FIXED (was string ❌)

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal TotalAmount { get; set; }

        public bool IsPaid { get; set; }

        public DateTime? PaidDate { get; set; }
    }
}
