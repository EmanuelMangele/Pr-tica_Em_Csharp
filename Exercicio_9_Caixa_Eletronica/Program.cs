namespace Exercicio_9_Caixa_Eletronica;

internal class Program
{
    
    static void Main(string[] args)
    {
        
        double saldo = 100.0;
        double pagamento = 50.00;
        double despesa = 20.00;

        saldo += pagamento;
        saldo -= despesa;
        saldo *=2;

        Console.WriteLine($"Kz {saldo:F2}");
            

    }

}