namespace Exercício_3_Input_Output_Covert;

    class Program
    {
        static void Main(string[] args)
        {
            const int ano_atual = 2026;

            Console.Write("Digite a sua idade: ");
            int idade = Convert.ToInt32(Console.ReadLine());

            int ano_nascimento = ano_atual - idade;
            Console.WriteLine($"Voce nasceu em: {ano_nascimento}");
        }
    }

