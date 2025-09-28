using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_4
{
    internal class Circle
    {
        public int Radie { get; set; }

        public double GetArea(int radie)
        {
            double area = radie * radie * Math.PI;
            return area;
        }

        public double GetOmkrets(int radie)
        {
            double omkrets = 2 * Math.PI * radie;
            return omkrets;
        }

        public double GetVolym(int radie)
        {
            double volym = (4 * Math.PI * Math.Pow(radie, 3)) / 3;
            return volym;
        }

    }
}
