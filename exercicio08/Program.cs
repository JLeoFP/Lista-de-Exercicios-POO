namespace exercicio08;
class Lata
{
    public double Radio {get; set;}
    public double Altura {get; set;}

    public Lata(double radio, double altura)
    {
        Radio = radio;
        Altura = altura;
    }
    
    public double Volumen()
    {
        double volumen=(( Math.PI * Radio)-(2*Altura));
        return volumen;
    }
    public void ShowResult()
    {
        Console.WriteLine($"O volumen de lata de oleo e:{Volumen():F2}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        
       Lata obj1 = new Lata(5,10);
       obj1.ShowResult();
    }
}
