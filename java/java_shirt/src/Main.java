public class Main {
    public static void main(String[] args) {

        Shirt s1 = new Shirt();
        Shirt s2 = new Shirt(Color.RED, Size.M, 25.50);

        s1.info();
        s2.info();

        s2.setColor(Color.BLUE);
        s2.setSize(Size.L);
        s2.setPrice(30.00);
        s2.info();

        double get = s2.getPrice();
        System.out.println(get);
    }
}
