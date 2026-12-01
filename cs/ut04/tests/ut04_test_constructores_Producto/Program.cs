namespace ut04_test_constructores_Producto;

class Program
{
    static void Main(string[] args)
    {
        // Aquí se crean objetos p1 a p4, cada uno usando un constructor diferente
        Producto p1 = new Producto("Test producto 1"); // sólo nombre
        Producto p2 = new Producto("Test producto 2","8412345678012"); // nombre + código barras
        Producto p3 = new Producto("Test producto 3","8412345678012",5.6); // nombre + código barras + coste
        Producto p4 = new Producto("Test producto 4",100); // nombre + existencias iniciales

        // Aquí puede verse el contenido de cada objeto, por consola        
        Console.WriteLine($"El nombre de p1 es {p1.Nombre}, su código de barras es <<{p1.CodigoBarras}>>, su coste es de {p1.PrecioCoste} y sus existencias {p1.Existencias}");
        Console.WriteLine($"El nombre de p2 es {p2.Nombre}, su código de barras es <<{p2.CodigoBarras}>>, su coste es de {p2.PrecioCoste} y sus existencias {p2.Existencias}");
        Console.WriteLine($"El nombre de p3 es {p3.Nombre}, su código de barras es <<{p3.CodigoBarras}>>, su coste es de {p3.PrecioCoste} y sus existencias {p3.Existencias}");
        Console.WriteLine($"El nombre de p4 es {p4.Nombre}, su código de barras es <<{p4.CodigoBarras}>>, su coste es de {p4.PrecioCoste} y sus existencias {p4.Existencias}");
    }
}
