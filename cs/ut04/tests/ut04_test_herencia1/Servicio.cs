namespace ut04_test_herencia1;

using System;

public class Servicio : Producto
{
    public int DuracionMinutos { get; private set; }

    public Servicio(string nombre, int duracionMinutos) : base(nombre)
    {
        if (duracionMinutos <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(duracionMinutos));
        }

        DuracionMinutos = duracionMinutos;
    }

    public double ObtenerPrecioHora()
    {
        if (DuracionMinutos <= 0)
        {
            throw new InvalidOperationException("La duración debe ser positiva.");
        }

        return PrecioVenta * 60.0 / DuracionMinutos;
    }
}