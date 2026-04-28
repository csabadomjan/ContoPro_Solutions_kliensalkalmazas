using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContoPro_kliensterv_strukturaltan.Models
{
    public sealed class CustomerWorkload
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public int EstimatedHours { get; set; }
        public string AssignedAccountantName { get; set; } = string.Empty;
    }
}
