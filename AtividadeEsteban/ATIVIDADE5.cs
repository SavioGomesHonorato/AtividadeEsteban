using System;

class ATIVIDADE5
{
    public static void Executar()
    {
        int A, B, C;

        Console.Write("Digite A: ");
        A = int.Parse(Console.ReadLine());

        Console.Write("Digite B: ");
        B = int.Parse(Console.ReadLine());

        Console.Write("Digite C: ");
        C = int.Parse(Console.ReadLine());

        int maior;

        if (A > B && A > C)
            maior = A;
        else if (B > C)
            maior = B;
        else
            maior = C;

        Console.WriteLine($"Maior valor: {maior}");

        int soma = A + B + C;

        if (soma % 2 == 0)
            Console.WriteLine("A soma é PAR.");
        else
            Console.WriteLine("A soma é ÍMPAR.");

        Console.ReadKey();
    }
}
