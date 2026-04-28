using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContoPro_kliensterv_strukturaltan.Models
{
    public sealed class AssignmentRow
    {
        public int AccountantId { get; set; }
        public string AccountantName { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int EstimatedHours { get; set; }
        public string AssignedAt { get; set; } = string.Empty;
    }
}
