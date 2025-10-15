using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.question_1
{
    internal class Circle : ICircle
    {
        public   double r { get; set;  }
        public double area => Math.PI * r * r;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"radius ={r} and area ={area} ");
           
        }
    }
}
