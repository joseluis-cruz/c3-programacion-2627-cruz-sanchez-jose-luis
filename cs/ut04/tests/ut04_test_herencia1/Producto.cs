namespace ut04_test_herencia1;

using System;

public class Producto
{
    public string Nombre { get; private set; }
    public double PrecioCoste { get; private set; }
    public double PrecioVenta { get; private set; }

    public Producto(string nombre)
    {
        Nombre = nombre;
    }

    public virtual void Comprar(int cantidad, double precio)
    {
        if (cantidad < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad),
                "La cantidad no puede ser negativa.");
        }

        PrecioCoste = precio;
    }

    public virtual double Vender(int cantidad)
    {
        if (cantidad < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad),
                "La cantidad no puede ser negativa.");
        }

        return cantidad * PrecioVenta;
    }

    public void EstablecerMargen(double porcentaje)
    {
        PrecioVenta = PrecioCoste * (1 + porcentaje / 100);
    }
}