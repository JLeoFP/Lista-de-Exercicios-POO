using System.Security.Cryptography;

namespace exercicio04;
class CalculadorConsumoKm
{
    public double KmInicio {get; set;}
    public double KmFinal {get; set;}
    public double Consumo {get; set;}

    public  CalculadorConsumoKm(double kmIncio, double kmFinal, double consumo)
    {
        KmInicio = kmIncio;
        KmFinal = kmFinal;
        Consumo = consumo;
    }
    
    public double CalculaGasto()
    {   
        double distancia = KmFinal - KmInicio;
        double gasto = distancia / Consumo;
        return  gasto;
    }
    public void Informar()
    {
        Console.WriteLine($"Kilometros al incio:{KmInicio}, al final del destino:{KmFinal}.");
        Console.WriteLine($"El consumo de Combustible fue de {CalculaGasto()} km/L");
    }

}
class Program
{
    static void Main(string[] args)
    {
        CalculadorConsumoKm auto1 = new CalculadorConsumoKm(30000,32542,20);
        auto1.Informar();
    }
}
