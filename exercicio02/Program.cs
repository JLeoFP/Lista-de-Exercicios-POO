using System.Diagnostics.Contracts;

class ConversorTemperatura
{   public double Fahren {get; set;}
    public double Celcius {get; set;}

    public ConversorTemperatura(double fahren)
    {
        Fahren = fahren;
        
    }
    public ConversorTemperatura(double celcius, bool esCelcius)
    {
        
        Celcius = celcius;
    }
    public double ConvertFahrenToCelcius()
    {
        return (Fahren - 32) / 1.8;
    }

    public double ConverCelciusToFahren()       //F = (((9 * C)+ 160)/5);
    {   
        
        return (Celcius * 1.8) +32;
    }
    public void ShowResultToCelcius()
    {
        double celcius = ConvertFahrenToCelcius();
        Console.WriteLine($"{Fahren}°F = {celcius:F2}°C");
    }
    public void ShowResultToFahren( )
    {
        double fahren = ConverCelciusToFahren();
        Console.WriteLine($"{Celcius}°C = {fahren}°F");
    }
}    
class Program
{
    static void Main(string[] args)
    {

        ConversorTemperatura temp1 = new ConversorTemperatura(70);
        temp1.ShowResultToCelcius();

        // exercicio06
        ConversorTemperatura temp2 = new ConversorTemperatura(40, true);
        temp2.ShowResultToFahren();
        
    }
}