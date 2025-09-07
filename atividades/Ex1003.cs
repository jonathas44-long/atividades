using System;

class Ex1003
{
    static double MenorElemento(double[] vetor)
    {
        double menor = vetor[0];
        for (int i = 1; i < vetor.Length; i++)
        {
            if (vetor[i] < menor)
                menor = vetor[i];
        }
        return menor;
    }

    static void Main()
    {
        double[] vetor = { 5.2, 3.1, 7.8, 2.4, 6.0 };
        Console.WriteLine("Vetor:");
        foreach (double num in vetor)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
        Console.WriteLine("Menor elemento: " + MenorElemento(vetor));
    }
}