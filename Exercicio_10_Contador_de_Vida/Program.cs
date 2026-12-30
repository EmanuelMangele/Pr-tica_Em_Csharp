namespace  Exercicio_10_Contador_de_Vida;

internal class Program
{
    
    static void Main(string[] args)
    {
        int vidas = 3;
        int pontuacao = 0;

        pontuacao += 100;
        vidas ++;
        vidas --;

        Console.WriteLine($"VIDA: {vidas} \n PONTUACAO: {pontuacao}");
        


    }


}
