namespace actividad_4_6;

public class Microbus : Vehiculo
{
    public double Franquicia { get; set; }

    public Microbus(string modelo, string matricula, double precioDiario, double franquicia)
        : base(modelo, matricula, precioDiario)
    {
        Franquicia = franquicia;
    }

    public override double Alquilar(int dias)
    {
        return base.Alquilar(dias) + Franquicia;
    }
}
