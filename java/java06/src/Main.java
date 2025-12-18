public class Main {
    public static void main(String[] args) {

        Circle c = new Circle(8);
        Rectangle r = new Rectangle(5, 5);
        Cylinder cy = new Cylinder(9, 9);

        c.circleInfo();
        r.rectangleInfo();
        cy.cylinderInfo();

        c.setRadius(3);
        c.circleInfo();

        r.setHeight(7);
        r.rectangleInfo();

        cy.setLength(6);
        cy.cylinderInfo();

        double get = c.area();
        System.out.printf("\nGet area: %.2f", get);
    }
}
