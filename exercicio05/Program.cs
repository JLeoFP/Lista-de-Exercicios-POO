namespace exercicio05;
class Esfera
{
    public double Radio {get; set;}

    public Esfera(double radio)
    {
        Radio = radio;
    }

    public double CalcuVolumen()
    {   
        double volumen = ((4* Math.PI * Math.Pow(Radio,3)/3));
        return volumen;
    }

    public void ShowResult()
    {
        Console.WriteLine($"Volumen de uma Esfera:{CalcuVolumen():F2}.");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Esfera coisa1 = new Esfera(5);
        coisa1.ShowResult();
        Console.ReadLine();
    }
}
//volume = (( 4 * pi * Math.Pow(raio,3)/3));