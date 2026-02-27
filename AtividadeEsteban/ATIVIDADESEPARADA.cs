using System;

class ATIVIDADESEPARADA
{
    public static void Executar()
    {
        int A, B, C;

        Console.Write("Digite o valor de A: ");
        A = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de B: ");
        B = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de C: ");
        C = int.Parse(Console.ReadLine());

        // Encontrando o maior valor
        int maior;

        if (A > B && A > C)
        {
            maior = A;
        }
        else if (B > A && B > C)
        {
            maior = B;
        }
        else
        {
            maior = C;
        }

        Console.WriteLine($"\nO maior valor é: {maior}");

        // Calculando a soma
        int soma = A + B + C;

        // Verificando se é par ou ímpar
        if (soma % 2 == 0)
        {
            Console.WriteLine($"A soma ({soma}) é PAR.");
        }
        else
        {
            Console.WriteLine($"A soma ({soma}) é ÍMPAR.");
        }

        Console.ReadKey();
    }
}