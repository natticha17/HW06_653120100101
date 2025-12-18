
namespace shape;

internal class Program
{
    static void Main(string[] args)
    {
        var c = new Circle(5);
        var r = new Rectangle(4, 6);
        var cy1 = new Cylinder(3, 6);

        Console.WriteLine("Earth G: " + Earth.G);

        c.CircleInfo();
        r.RectangleInfo();
        cy1.CylinderInfo();

        c.SetRadius(8);
        c.CircleInfo();

        var get = c.GetRadius();
        Console.WriteLine(get);
    }
}
