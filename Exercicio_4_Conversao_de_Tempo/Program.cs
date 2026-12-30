namespace Exercício_4_Conversao_de_Tempo
{
    class Program
    {
        static void Main(string[] args)
        {
          int total_Minutos = 135;
            int horas = total_Minutos / 60;   
            int minutos = total_Minutos % 60;     
            Console.WriteLine($"O total de {total_Minutos} minutos é equivalente a {horas} horas e {minutos} minutos.");



        }
    }
}
