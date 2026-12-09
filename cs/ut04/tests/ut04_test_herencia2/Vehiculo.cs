namespace ut04_test_herencia2;

public class Vehiculo
{
    public string Modelo { get; set; }
    public string Matricula { get; set; }
    public double PrecioDiario { get; set; }

    public Vehiculo(string modelo, string matricula, double precioDiario)
    {
        Modelo = modelo;
        Matricula = matricula;
        PrecioDiario = precioDiario;
    }

    public virtual double Alquilar(int dias)
    {
        return dias * PrecioDiario;
    }

    public void Devolver()
    {
    }
}
