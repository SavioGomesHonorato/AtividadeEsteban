using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Escolha o exercício:");
        Console.WriteLine("1 - Distância");
        Console.WriteLine("2 - Fórmula R, S e D");
        Console.WriteLine("3 - Média Ponderada");
        Console.WriteLine("4 - Par ou Ímpar");
        Console.WriteLine("5 - Maior valor + Soma");
        Console.WriteLine("6 - Ler três valores");

        Console.Write("Opção: ");
        int opcao = int.Parse(Console.ReadLine()!);

        switch (opcao)
        {
            case 1:
                ATIVIDADE1.Executar();
                break;
            case 2:
                ATIVIDADE2.Executar();
                break;
            case 3:
                ATIVIDADE3.Executar();
                break;
            case 4:
                ATIVIDADE4.Executar();
                break;
            case 5:
                ATIVIDADE5.Executar();
                break;
            case 6:
                ATIVIDADESEPARADA.Executar();
                break;

        }

        Console.ReadKey();
    }
}