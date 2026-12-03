namespace actividad_4_5_resuelta;
public class Empleado : Contacto
{
    public string Departamento { get; set; }

    public double Sueldo { get; set; }

    public void ActualizarSueldo (double incremento)
    {
        Sueldo = Sueldo * (1 + incremento/100.0);
    }

    public override string ObtenerInfo ()
    {
        return base.ObtenerInfo() + " " + Departamento;
    }
}