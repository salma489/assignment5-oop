using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.question_1
{
    internal class Recangle : IRecangle
    {
        public double width { get  ; set; }
        public double height { get; set; }
        public double area => width * height;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"recangle area ={area}");
        }
    }
}
