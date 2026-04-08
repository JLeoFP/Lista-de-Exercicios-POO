namespace exercicio09;
class Alumno
{
    public double Nota1 {get; set;}
    public double Nota2 {get; set;}
    public double Nota3 {get; set;}
    public double Nota4 {get; set;}
    
    public Alumno(double nota1, double nota2, double nota3, double nota4)
    {
        Nota1 = nota1;
        Nota2 = nota2;
        Nota3 = nota3;
        Nota4 = nota4;
    }
    public double MediaHarmonica()
    {   
        double resultado = (4 / (
            (1/Nota1)+
            (1/Nota2)+
            (1/Nota3)+
            (1/Nota4)));
        return resultado;

    }
    public double MeiaPonderada()  //exercicio 10
    {
        int pesoNota1 = 1;
        int pesoNota2 = 2;

        double mediaPonderada1 = Nota1 * pesoNota1;
        double mediaPonderada2 = Nota2 * pesoNota2;

        double totalMeiaPonderada = (mediaPonderada1 + mediaPonderada2) / (pesoNota1+pesoNota2);
        return totalMeiaPonderada;
    }
    public void ShowMediaH()
    {
        Console.WriteLine($"A media harmonica do aluno e: {MediaHarmonica():F2}.");
    }
    public void ShowMeiaPonderada()   //exercicio 10
    {
        Console.WriteLine($"A media ponderada do aluno e: {MeiaPonderada():F2}.");
    }
}   
class Program
{
    static void Main(string[] args)
    {
        Alumno persona1= new Alumno(9,6,8,7);
        persona1.ShowMediaH();
        persona1.ShowMeiaPonderada();
    }
}
