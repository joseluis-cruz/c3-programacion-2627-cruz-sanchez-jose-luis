namespace ut04_test_herencia1;

public class Material : Producto
{
    public string CodigoBarras { get; private set; }
    public int Existencias { get; private set; }

    public Material(string nombre, string codigoBarras) : base(nombre)
    {
        CodigoBarras = codigoBarras;
    }

    public override void Comprar(int cantidad, double precio)
    {
        base.Comprar(cantidad, precio);
        Existencias += cantidad;
    }

    public override double Vender(int cantidad)
    {
        double importe = base.Vender(cantidad);
        if (cantidad>Existencias)
        {
            throw new InvalidOperationException("No hay existencias suficientes.");
        }
        Existencias -= cantidad;
        return importe;
    }


}