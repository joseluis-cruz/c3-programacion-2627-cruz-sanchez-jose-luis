namespace ut04_test_constructores_Producto;

class Program
{
    static void Main(string[] args)
    {
        Producto p1 = new Producto();
        p1.Nombre = "Test producto 1";
        Console.WriteLine($"El nombre de p1 es {p1.Nombre}");
    }
}
