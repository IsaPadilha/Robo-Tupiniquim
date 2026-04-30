// See https://aka.ms/new-console-template for more information
static class Robo
{
    public static int posicaoX;
    public static int posicaoY;
    public static char orientacao;

    public static void Configurar(int pX, int pY, char o)
    {
        posicaoX = pX;
        posicaoY = pY;
        orientacao = o;
    }

    public static void Executar(string comando)
    {
        char[] instrucoes = comando.ToCharArray();

        foreach (char instrucao in instrucoes)
        {
            switch (instrucao)
            {
                case 'E':
                    if (orientacao == 'N')
                        orientacao = 'O';
                    else if (orientacao == 'O')
                        orientacao = 'S';
                    else if (orientacao == 'S')
                        orientacao = 'L';
                    else if (orientacao == 'L')
                        orientacao = 'N';
                    break;

                case 'D':
                    if (orientacao == 'N')
                        orientacao = 'L';
                    else if (orientacao == 'L')
                        orientacao = 'S';
                    else if (orientacao == 'S')
                        orientacao = 'O';
                    else if (orientacao == 'O')
                        orientacao = 'N';
                    break;

                case 'M':
                    if (orientacao == 'N')
                        posicaoY++;
                    else if (orientacao == 'S')
                        posicaoY--;
                    else if (orientacao == 'O')
                        posicaoX--;
                    else if (orientacao == 'L')
                        posicaoX++;
                    break;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Robo.Configurar(1, 2, 'N');

        Console.WriteLine("---------------------");
        Console.WriteLine("Robô Tupiniquim");
        Console.WriteLine("---------------------");

        Console.WriteLine($"Posição inicial: X = {Robo.posicaoX} Y = {Robo.posicaoY} {Robo.orientacao}");

        Robo.Executar("EEMEMEMM");

        Console.WriteLine($"Posição final: X = {Robo.posicaoX} Y = {Robo.posicaoY} {Robo.orientacao}");

    }
}
