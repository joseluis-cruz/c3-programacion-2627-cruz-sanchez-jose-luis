namespace actividad_4_5_resuelta;
public class Empleado : Contacto
{
    public string Departamento { get; set; }

    public double Sueldo { get; set; }

    public override string ObtenerInfo ()
    {
        return base.ObtenerInfo() + " " + Departamento;
    }
}