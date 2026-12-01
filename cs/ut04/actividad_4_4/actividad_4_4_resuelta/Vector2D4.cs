namespace actividad_4_4;

public class Vector2D4
{
  public double X { get; set; } 
  public double Y { get; set; } 

  public Vector2D4 ()
  {
    X = 0.0;
    Y = 0.0;
  }
  
  public Vector2D4 (double x, double y)
  {
    X = x;
    Y = y;
  }


  public double ObtenerModulo()
  {
    return Math.Sqrt(X * X + Y * Y);
  }

  public void Invertir()
  {
    X = -X;
    Y = -Y;
  }
}