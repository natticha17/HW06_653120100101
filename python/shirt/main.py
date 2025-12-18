from shirt import Shirt
from color import Color
from size import Size

s1 = Shirt()
s2 = Shirt(Color.RED, Size.M, 20.99)

print(s1.Info())
print(s2.Info())

s2.set_color(Color.BLUE)
print(s2.Info())

s2.set_size(Size.L)
print(s2.Info())

s2.set_price(22.99)
print(s2.Info())

s3 = s2.get_color()
print(s3.name)
