using System;

class Program
{
    static void Main()
    {
        int[,] A = new int[4, 4];
        int[,] B = new int[4, 4];
        int[,] Soma = new int[4, 4];

        //matriz A
        Console.WriteLine("Digite os valores da matriz A:");
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write($"A[{i},{j}]: ");
                A[i, j] = int.Parse(Console.ReadLine());
            }
        }

        //matriz B
        Console.WriteLine("\nDigite os valores da matriz B:");
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write($"B[{i},{j}]: ");
                B[i, j] = int.Parse(Console.ReadLine());
            }
        }

        // Soma matrizes
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Soma[i, j] = A[i, j] + B[i, j];
            }
        }

        //mostra a matriz soma
        Console.WriteLine("\nMatriz Soma (A + B):");
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write(Soma[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}

