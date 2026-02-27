using System;

class ATIVIDADE2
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

        double R = Math.Pow(A + B, 2);
        double S = Math.Pow(B + C, 2);
        double D = (R + S) / 2;

        Console.WriteLine($"R = {R}");
        Console.WriteLine($"S = {S}");
        Console.WriteLine($"D = {D}");

        Console.ReadKey();
    }
}