using System.ComponentModel.DataAnnotations;

namespace DairyManagementSystem.Models
{
    public class Farmer
    {
        public int FarmerId { get; set; }   // FIXED

        [Required]
        public string Name { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Address { get; set; } = "";

        public bool IsActive { get; set; } = true;
    }
}
