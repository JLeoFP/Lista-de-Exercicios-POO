using System;
using System.Diagnostics.Contracts;
using System.Formats.Asn1;

class Cilindro
{
    public double Radio {get; set;}
    public double Altura {get; set;}

    public Cilindro(double radio, double altura)
    {
        Radio = radio;
        Altura = altura;
    }

    public double CalcularVolumen()
    {   
        double area = (Math.PI * Radio* Radio);
        return area * Altura;
    }
    
    public void ShowResult()
    {
        Console.WriteLine($"Dimensiones {Radio} cm, {Altura} cm.");
        Console.WriteLine($"Volumen: {CalcularVolumen()}");
    }
}

class Program
{
    static void Main(string[] arg)
    {
        
        Cilindro cosa1 = new Cilindro(5,7);
        cosa1.ShowResult();

    }
}

//volumne = 3.41 * radio * radio * h -> altura