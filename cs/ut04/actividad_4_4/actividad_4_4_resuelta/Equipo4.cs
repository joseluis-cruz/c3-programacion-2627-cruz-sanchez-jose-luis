namespace actividad_4_4;

public class Equipo4
{
    public string Nombre {get; set;}
    public int Jugadores {get; private set;}

    public Equipo4(string nombre)
    {
        Nombre = nombre;
        Jugadores = 0;
    }
    
    public void Fichar(Jugador4 jugador)
    {
        jugador.FicharPor(this);
        Jugadores++;
    }
}