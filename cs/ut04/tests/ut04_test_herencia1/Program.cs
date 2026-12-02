namespace ut04_test_herencia1;

class Program
{
    static void Main(string[] args)
    {
        Producto p1 = new Producto("Producto genérico");
        p1.Comprar(100,10);

        Material m1 = new Material("Mi primer material","8412345678012");
        m1.Comprar(50,5);
    }
}
