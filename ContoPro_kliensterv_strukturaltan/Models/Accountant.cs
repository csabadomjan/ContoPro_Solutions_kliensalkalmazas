using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContoPro_kliensterv_strukturaltan.Models
{
    public sealed class Accountant
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int MonthlyCapacityHours { get; set; }
        public int AssignedHours { get; set; }
        public int RemainingHours => MonthlyCapacityHours - AssignedHours;
    }
}
