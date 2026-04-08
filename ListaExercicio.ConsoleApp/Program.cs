namespace ListaExercicio.ConsoleApp;
class CajaRactangular
{
    public double Largo {get; set;}
    public double Ancho {get; set;}
    public double Alto {get; set;}

    public CajaRactangular(double largo, double ancho, double alto)
    {
        Largo = largo;
        Ancho = ancho;
        Alto = alto;
    }

    public double CalcularVolumen()
    {
        return Largo * Ancho * Largo;
    }
    
    public void MostarResultado()
    {
        Console.WriteLine($"Dimensiones:{Largo},{Ancho},{Largo}");
        Console.WriteLine($"Volumen:{CalcularVolumen()} unidades³");
    }
}
class Program
{
    static void Main(string[] args)
    {

        CajaRactangular caja = new CajaRactangular(5,3,2);
        caja.MostarResultado();
    }
}
