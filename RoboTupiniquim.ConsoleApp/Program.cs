// See https://aka.ms/new-console-template for more information
Console.WriteLine("---------------------");
Console.WriteLine("Robô Tupiniquim");
Console.WriteLine("---------------------");

Console.WriteLine("Você irá iniciar na posição 1 2 N");
Console.WriteLine("Seu objetivo é chegar em 1 3 N");
Console.WriteLine("Comandos: EMEMEMEMM");

int posicaoX = 1;
int posicaoY = 2;
char orientacao = 'N';

string comando = "EEMEMEMM";

Console.WriteLine($"Posição inicial: X = {posicaoX} Y = {posicaoY} {orientacao}");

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
Console.WriteLine($"Posição final: X = {posicaoX} Y = {posicaoY} {orientacao}");
