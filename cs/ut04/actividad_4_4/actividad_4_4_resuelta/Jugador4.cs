namespace actividad_4_4;

public class Jugador4
{
    public string Nombre {get; set;}
    public string Apodo {get; set;}
    public Equipo4 EquipoJuega {get; private set;}
    public int Dorsal {get; set;}

    public Jugador4(string nombre)
    {
        Nombre = nombre;
        Apodo = nombre;
        EquipoJuega = null;
        Dorsal = 0;
    }

    public Jugador4(string nombre, string apodo)
    {
        Nombre = nombre;
        Apodo = apodo;
        EquipoJuega = null;
        Dorsal = 0;
    }

    public Jugador4(string nombre, string apodo, Equipo4 equipo)
    {
        Nombre = nombre;
        Apodo = apodo;
        equipo.Fichar(this);
        Dorsal = 0;
    }
    public Jugador4(string nombre, string apodo, Equipo4 equipo, int dorsal)
    {
        Nombre = nombre;
        Apodo = apodo;
        equipo.Fichar(this);
        Dorsal = dorsal;
    }


    public void FicharPor(Equipo4 equipo)
    {
        EquipoJuega = equipo;
    }

    public string NombreCorto
    {
        get
        {
            string nombre_corto;
            if (Apodo!="")
            {
                nombre_corto = Apodo;
            }
            else
            {
                nombre_corto = Nombre;
            }
            return nombre_corto;            
        }
    }

    public string NombreEquipo
    {
        get
        {
            if (EquipoJuega!=null)
            {
                return EquipoJuega.Nombre;
            }
            else
            {
                return "<<sin equipo>>";
            }            
        }
    }
    
}