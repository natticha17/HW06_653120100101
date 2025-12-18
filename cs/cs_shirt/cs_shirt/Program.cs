using System.Drawing;

namespace cs_shirt;

internal class Program
{
    static void Main(string[] args)
    {
        var s1 = new Shirt();
        var s2 = new Shirt(Color.WHITE, Size.L, 23.55);

        s1.Info();
        s2.Info();

        s2.Color = Color.RED;
        s2.Info();

        s2.Size = Size.M;
        s2.Info();

        s2.Price = 14.36;
        s2.Info();

        var s3 = s2.Color;
        Console.WriteLine(s3);
    }
}
