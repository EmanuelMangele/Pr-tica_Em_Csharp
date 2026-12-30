namespace Exercicio_7_Classificador_Nota
{
     class Program
    {
        static void Main()
        {
                Console.WriteLine("Digite a sua nota: ");
                double nota = Convert.ToDouble(Console.ReadLine());
                
                if(nota >= 7.0)
            {
                Console.Write("Aprovado(a)");
            }

            else if (nota >= 5.0)
            {
                Console.Write("Recurso");
            }

            else
            {
                Console.Write("Reprovado(a)");
            }

        }
    }
}
