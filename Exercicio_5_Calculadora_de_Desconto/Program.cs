namespace Exercício_5_Calculadora_de_Desconto;

    internal class Program
    {
        static void Main(string[] args)
        {
              Console.Write("Digite o nome do produto: ");
              string nomeProduto = Console.ReadLine()!;

              Console.Write("Digite o preço do produto: ");
              double precoProduto = Convert.ToDouble(Console.ReadLine());

                Console.Write("Digite a porcentagem de desconto: ");
                double desconto = Convert.ToDouble(Console.ReadLine());

                double valorDesconto = precoProduto * (desconto / 100);
                double precoFinal = precoProduto - valorDesconto;

                Console.WriteLine($"Nome do produto: {nomeProduto} ");
                Console.WriteLine($"Preço do produto: R$ {precoFinal:F2}");

        }
    }

