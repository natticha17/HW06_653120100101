using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shape
{
    internal class Rectangle
    {
        private double width;
        private double height;

        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        public Rectangle() : this(1.0, 1.0) { }

        public double GetWidth() => width;
        public void SetWidth(double width) => this.width = width;

        public double GetHeight() => height;
        public void SetHeight(double height) => this.height = height;

        public double Area() => width * height;

        public void RectangleInfo()
        {
            Console.WriteLine(
                $"Rectangle width: {width:N2}, height: {height:N2}, Area: {Area():N2}"
            );
        }
    }
}
