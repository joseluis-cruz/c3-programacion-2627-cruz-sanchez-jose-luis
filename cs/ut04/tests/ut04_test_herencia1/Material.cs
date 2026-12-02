namespace ut04_test_herencia1;

public class Material : Producto
{
    public string CodigoBarras { get; private set; }
    public int Existencias { get; private set; }

    public Material(string nombre, string codigoBarras) : base(nombre)
    {
        CodigoBarras = codigoBarras;
    }
}