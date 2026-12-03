namespace actividad_4_5_resuelta;
public class Contacto
{
    public string Nombre { get; set; }
    public string Dni { get; set; }
    public string Telefono { get; set; }

    public virtual string ObtenerInfo ()
    {
        return Nombre + " " + Telefono;
    }
}