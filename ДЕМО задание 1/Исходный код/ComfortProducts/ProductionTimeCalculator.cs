using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComfortProducts
{
    public static class ProductionTimeCalculator
    {
        public static int CalculateTotalHours(IEnumerable<double> hoursPerWorkshop)
        {
            double totalHours = 0;
            foreach (double hours in hoursPerWorkshop)
            {
                if (hours > 0)
                {
                    totalHours += hours;
                }
            }
            return (int)Math.Ceiling(Math.Round(totalHours, 6));
        }
    }
}
