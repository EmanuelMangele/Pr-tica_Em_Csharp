namespace Exercicio_8_Analise_Emprestimo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o valor do emprestimo: ");
            double valorEmprestimo = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a quantidade de parcelas: ");
            int quantidadeParcelas = Convert.ToInt32(Console.ReadLine());

            double valorParcela = valorEmprestimo / quantidadeParcelas;

            if (valorParcela <= 1000)
            {
                Console.WriteLine($"Emprestimo aprovado! Valor da parcela: {valorParcela:C}");
            }
            else
            {
                Console.WriteLine($"Emprestimo negado! Valor da parcela: {valorParcela:C}");
            }
        }
    }
}