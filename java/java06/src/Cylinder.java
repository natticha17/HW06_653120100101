public class Cylinder {
    private double radius;
    private double length;

    public Cylinder(double radius, double length) {
        this.radius = radius;
        this.length = length;
    }

    public Cylinder() {
        this(1.0, 1.0);
    }

    public double getRadius() {
        return radius;
    }

    public void setRadius(double radius) {
        this.radius = radius;
    }

    public double getLength() {
        return length;
    }

    public void setLength(double length) {
        this.length = length;
    }

    public double area() {
        return 2 * Math.PI * radius * (radius + length);
    }

    public double volume() {
        return Math.PI * Math.pow(radius, 2) * length;
    }

    public void cylinderInfo() {
        System.out.printf(
                "\nCylinder radius: %.2f length: %.2f Area: %.2f Volume: %.2f",
                radius, length, area(), volume()
        );
    }
}
