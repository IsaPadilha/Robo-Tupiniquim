// See https://aka.ms/new-console-template for more information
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
