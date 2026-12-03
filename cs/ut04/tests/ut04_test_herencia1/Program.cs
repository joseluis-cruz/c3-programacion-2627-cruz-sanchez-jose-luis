namespace ut04_test_herencia1;

class Program
{
    static void Main(string[] args)
    {
        Producto p1 = new Producto("Producto genérico");
        p1.Comprar(100,10);
        p1.EstablecerMargen(25);
        Console.WriteLine($"Al vender 2 unidades el importe de la venta es de {p1.Vender(2)}");
        // ERROR porque Producto no tiene CodigoBarras
        // Console.WriteLine($"El código de barras de {p1.Nombre} es {p1.CodigoBarras}");

        Material m1 = new Material("Mi primer material","8412345678012");
        m1.Comprar(50,5);
        m1.EstablecerMargen(25);
        Console.WriteLine($"El código de barras de {m1.Nombre} es {m1.CodigoBarras}");
        // ERROR porque Material no tiene DuracionMinutos
        // Console.WriteLine($"La duración de {m1.Nombre} es {m1.DuracionMinutos} min.");
        Console.WriteLine($"Al vender 2 unidades el importe de la venta es de {m1.Vender(2)}");
        Console.WriteLine($"Las existencias tras esa venta es de {m1.Existencias}");

        Servicio s1 = new Servicio("Mi primer servicio",40);
        s1.Comprar(10,40);
        s1.EstablecerMargen(25);
        Console.WriteLine($"La duración de {s1.Nombre} es {s1.DuracionMinutos} min.");
        // ERROR porque Servicio no tiene CodigoBarras
        // Console.WriteLine($"El código de barras de {s1.Nombre} es {s1.CodigoBarras}");
        Console.WriteLine($"Al vender 2 unidades el importe de la venta es de {s1.Vender(2)}");
    }
}
