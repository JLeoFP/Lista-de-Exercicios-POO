namespace exercicio07;
class Vendedor
{
    public double Salariobase {get; private set;}
    public double TotalVentas {get; private set;}
    public double PorcentualVentas {get; private set;}

    public Vendedor(double salariobase, double totalVentas, double porcentVentas)
    {
        Salariobase = salariobase;
        TotalVentas = totalVentas;
        PorcentualVentas = porcentVentas;
    }
    public double PagoTotal()
    {   
        double pagodelmes = Salariobase +(TotalVentas * (PorcentualVentas / 100));
        return  pagodelmes;
    }
    public void ShowSalario()
    {
        Console.WriteLine($"O salário base é:{Salariobase}");
        Console.WriteLine($"Mais uma {PorcentualVentas}% das vendas realizadas no mês:{TotalVentas}");
        Console.WriteLine($"Seu salário final é::{PagoTotal()}");
    } 
}
class Program
{
    static void Main(string[] args)
    {
        Vendedor funcionario01 = new  Vendedor(1300,25000,10);
        
        funcionario01.ShowSalario();

    }
}



/* 7) Crie um programa para calcular o salário total de um vendedor. Deverá ser
informado o salário base e o total de vendas. A comissão é calculada com um
percentual (informado pelo usuário) sobre o total de vendas.*/ 

// salariototal = salariobase + (totalVentas * 0.10))