using ContoPro_kliensterv_strukturaltan.Models;


namespace ContoPro_kliensterv_strukturaltan.Services
{
    public sealed class WorkloadCalculator
    {
        public void Recalculate(List<Accountant> accountants, List<AssignmentRow> assignments)
        {
            foreach (var accountant in accountants)
            {
                accountant.AssignedHours = assignments
                    .Where(x => x.AccountantId == accountant.Id)
                    .Sum(x => x.EstimatedHours);
            }
        }
    }
}
