from earth import Earth
from circle import Circle
from rectangle import Rectangle
from cylinder import Cylinder;

e = Earth()
print(f"Earth G: {e.G}, Radius: {e.RADIUS}, Mass: {e.MASS}")

c1 = Circle(5)
c1.circleInfo()

r1 = Rectangle(4, 6)
r1.rectangleInfo()

cy1 = Cylinder(3, 7)
cy1.cylinderInfo()

c1.set_radius(10)
c1.circleInfo()

r1.set_height(12)
r1.rectangleInfo()

cy1.set_length(14)
cy1.cylinderInfo()

cy2 = cy1.get_radius()
print(cy2)
