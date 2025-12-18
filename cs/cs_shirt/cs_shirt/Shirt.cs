using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_shirt;

public class Shirt
{
    private Color _color;
    private Size _size;
    private double _price;

    public Shirt(Color color, Size size, double price)
    {
        _color = color;
        _size = size;
        _price = price;
    }

    public Shirt() : this(Color.BLACK, Size.S, 18.5) { }

    public Color Color
    {
        get => _color;
        set => _color = value;
    }

    public Size Size
    {
        get => _size;
        set => _size = value;
    }

    public double Price
    {
        get => _price;
        set => _price = value;
    }

    public void Info()
    {
        Console.WriteLine(
            $"Color: {_color}, Size: {_size}, Price: {_price:N2}"
        );
    }
}

