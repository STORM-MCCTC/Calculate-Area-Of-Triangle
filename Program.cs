using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculateArea_Triangle_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("------------------------------------");
                Console.Write("Enter the base of the triangle: ");
                double tribase = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter the height of the triangle: ");
                double triheight = Convert.ToDouble(Console.ReadLine());
                triangle_area(tribase, triheight);
            }
        }

        static void triangle_area(double tribase, double triheight)
        {
            double area = 0.5 * tribase * triheight;
            Console.WriteLine($"The area of the triangle is: {area}");
        }
    }
}
