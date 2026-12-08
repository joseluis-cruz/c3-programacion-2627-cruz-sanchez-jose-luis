namespace actividad_4_6;

class Program
{
    static void Main(string[] args)
    {
        Vehiculo v1 = new Vehiculo("Renault Kangoo", "1234BCD", 35);
        /* Estos miembros no existen en la clase base y darían error:
        v1.Combustible = "Gasolina"; // solo existe en la subclase Turismo
        v1.Transmision = "Manual"; // solo existe en la subclase Turismo
        v1.Franquicia = 200; // solo existe en la subclase Microbus
        */
        Console.WriteLine($"{v1.Modelo} ({v1.Matricula}): {v1.PrecioDiario} euros al día.");
        ImprimeAlquiler(v1, 3);
        v1.Devolver();

        Turismo t1 = new Turismo("Seat Ibiza", "4567DEF", 45);
        t1.Combustible = "Gasolina";
        t1.Transmision = "Manual";
        /* Este miembro no existe en Turismo y daría error:
        t1.Franquicia = 200; // solo existe en la subclase Microbus
        */
        Console.WriteLine($"{t1.Modelo} ({t1.Matricula}): {t1.PrecioDiario} euros al día.");
        Console.WriteLine($"Combustible: {t1.Combustible}. Transmisión: {t1.Transmision}.");
        ImprimeAlquiler(t1, 2);
        t1.Devolver();

        Microbus m1 = new Microbus("Ford Transit", "7890LMN", 80, 150);
        /* Estos miembros no existen en Microbus y darían error:
        m1.Combustible = "Diésel"; // solo existe en la subclase Turismo
        m1.Transmision = "Automática"; // solo existe en la subclase Turismo
        */
        Console.WriteLine($"{m1.Modelo} ({m1.Matricula}): {m1.PrecioDiario} euros al día.");
        Console.WriteLine($"Franquicia: {m1.Franquicia} euros.");
        ImprimeAlquiler(m1, 4);
        m1.Devolver();
    }

    static void ImprimeAlquiler(Vehiculo v, int dias)
    {
        // Acepta cualquier objeto de la jerarquía. Si es un Microbus,
        // se ejecuta su override de Alquilar y se añade la franquicia.
        Console.WriteLine($"El alquiler de {dias} días de {v.Modelo} cuesta: {v.Alquilar(dias)} € // impreso desde ImprimeAlquiler()");
    }
}

