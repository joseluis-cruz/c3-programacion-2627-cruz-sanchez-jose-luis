namespace actividad_4_5_resuelta;
class Program
{
    static void Main(string[] args)
    {
        Contacto t1 = new Contacto();
        t1.Nombre = "Contacto 1";
        t1.Dni = "12345678Z";
        t1.Telefono = "968123456";
        /* Estos miembros no existen en la clase base y darían error:
        t1.AplicaIVA = true; // solo existe en la subclase Cliente
        t1.FormaPago = "Contado"; // solo existe en la subclase Cliente
        t1.Sueldo = 1500; // solo existe en la subclase Empleado
        t1.Departamento = "Ventas";// solo existe en la subclase Empleado
        */
        Console.WriteLine(t1.ObtenerInfo());
        ImprimeContacto(t1);

        Cliente c1 = new Cliente();
        c1.Nombre = "Cliente 1";
        c1.Dni = "45678912A";
        c1.Telefono = "968456789";
        c1.AplicaIVA = true;
        c1.FormaPago = "Contado";
        /* Estos miembros no existen en esta clase y darían error:
        c1.Sueldo = 1500; // solo existe en la subclase Empleado
        c1.Departamento = "Ventas";// solo existe en la subclase Empleado
        */
        Console.WriteLine(c1.ObtenerInfo());
        ImprimeContacto(c1);

        Empleado e1 = new Empleado();
        e1.Nombre = "Empleado 1";
        e1.Dni = "78945612F";
        e1.Telefono = "968789456";
        /* Estos miembros no existen en la clase base y darían error:
        e1.AplicaIVA = true; // solo existe en la subclase Cliente
        e1.FormaPago = "Contado"; // solo existe en la subclase Cliente
        */
        e1.Sueldo = 1500;
        e1.Departamento = "Ventas";
        Console.WriteLine(e1.ObtenerInfo());        
        ImprimeContacto(e1);
    }

    static void ImprimeContacto(Contacto c)
    {
        Console.WriteLine(c.ObtenerInfo() + " // impreso desde ImprimeContacto()");
    }
}
