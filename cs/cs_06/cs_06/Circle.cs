using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shape
{
    internal class Circle
    {
        private double radius;

        public Circle(double radius)
        {
            this.radius = radius;
        }

        public Circle() : this(1.0) { }

        public double GetRadius() => radius;
        public void SetRadius(double radius) => this.radius = radius;

        public double Area() => Math.PI * Math.Pow(radius, 2);

        public void CircleInfo()
        {
            Console.WriteLine(
                $"Circle radius: {radius:N2}, Area: {Area():N2}"
            );
        }
    }
}
