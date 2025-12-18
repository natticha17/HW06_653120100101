using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shape
{
    internal class Cylinder
    {
        private double radius;
        private double length;

        public Cylinder(double radius, double length)
        {
            this.radius = radius;
            this.length = length;
        }

        public Cylinder() : this(1.0, 1.0) { }

        public double GetRadius() => radius;
        public void SetRadius(double radius) => this.radius = radius;

        public double GetLength() => length;
        public void SetLength(double length) => this.length = length;

        public double Area() =>
            2 * Math.PI * radius * (radius + length);

        public double Volume() =>
            Math.PI * Math.Pow(radius, 2) * length;

        public void CylinderInfo()
        {
            Console.WriteLine(
                $"Cylinder radius: {radius:N2}, length: {length:N2}, " +
                $"Area: {Area():N2}, Volume: {Volume():N2}"
            );
        }
    }
}
