namespace ut04_test_herencia2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("¿Qué tipo de turismo quiere alquilar?");
        Console.WriteLine("1. Turismo");
        Console.WriteLine("2. Microbús");
        int tipoVehiculo = Int32.Parse(Console.ReadLine());
        Console.Write("Indique la marca y modelo: ");
        string marca = Console.ReadLine();
        Console.Write("Indique matrícula: ");
        string matricula = Console.ReadLine();
        Console.Write("Indique precio diario: ");
        double precioDiario = Double.Parse(Console.ReadLine());

        // declaración genérica de objeto "Vehiculo"
        Vehiculo v1;

        // instanciación del objeto en base a la elección anterior
        switch (tipoVehiculo)
        {
            case 1:
                v1 = new Turismo(marca,matricula,precioDiario);
                break;
                
            case 2:
                Console.Write("Indique franquicia: ");
                double franquicia = Double.Parse(Console.ReadLine());
                v1 = new Microbus(marca,matricula,precioDiario,franquicia);
                break;

            default:
                throw new Exception("El tipo seleccionado no es válido");
                break;
        }
        
        // Preguntamos por el número de días de alquiler, ahora que ya lo tenemos todo
        Console.Write("Indique días de alquiler: ");
        int diasAlquiler = Int32.Parse(Console.ReadLine());

        // Imprimimos el importe de alquiler del vehículo elegido:
        Console.WriteLine($"El alquiler de {diasAlquiler} días de {v1.Modelo} es de {v1.Alquilar(diasAlquiler)}€");
    }
}
