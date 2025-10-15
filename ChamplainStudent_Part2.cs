using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_grading
{
    public partial class ChamplainStudent
    {
        public double CalculateRScore(double zScore, double irg)
        {

            double r = ((zScore * 5) + irg + 35) / 60 * 20;
            return Math.Round(r, 2);
        }
    }
}
