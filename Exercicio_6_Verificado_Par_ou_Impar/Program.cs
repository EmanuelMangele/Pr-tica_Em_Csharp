namespace Exercicio_6_Verificado_Par_ou_Impar;

    class Program
{
        static void Main(string[] args)
    {
            Console.Write("Digite um numero inteiro: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            if(numero % 2 == 0)
        {
            Console.WriteLine($"O numero {numero} e par");
        }

        else{
            Console.WriteLine($"O numero {numero} e Impar");
        }

    }
}
