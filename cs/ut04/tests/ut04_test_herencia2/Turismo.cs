namespace ut04_test_herencia2;

public class Turismo : Vehiculo
{
    public string Combustible { get; set; }
    public string Transmision { get; set; }

    public Turismo(string modelo, string matricula, double precioDiario)
        : base(modelo, matricula, precioDiario)
    {
        // Invocando a base(m,m,p) se inicializan esas 3 propiedades,
        // pero queda que inicializar las propiedades propias de Turismo:
        Combustible = "";
        Transmision = "";
    }
}
