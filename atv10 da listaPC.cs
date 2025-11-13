using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<int> fila1 = new Queue<int>();
        Queue<int> fila2 = new Queue<int>();

        // Leitura da fila 1
        Console.WriteLine("Digite 4 números inteiros para a Fila 1:");
        for (int i = 0; i < 4; i++)
        {
            Console.Write($"Número {i + 1}: ");
            fila1.Enqueue(int.Parse(Console.ReadLine()));
        }

        Console.WriteLine("\nDigite 4 números inteiros para a Fila 2:");
        for (int i = 0; i < 4; i++)
        {
            Console.Write($"Número {i + 1}: ");
            fila2.Enqueue(int.Parse(Console.ReadLine()));
        }

        Console.WriteLine("\n--- FILAS ORIGINAIS ---");
        MostrarFilas(fila1, fila2);

        Queue<int> temp = new Queue<int>(fila1);
        fila1.Clear();

        foreach (int n in fila2)
        {
            fila1.Enqueue(n);
        }

        fila2.Clear();
        foreach (int n in temp)
        {
            fila2.Enqueue(n);
        }

        Console.WriteLine("\n--- FILAS APÓS TROCA ---");
        MostrarFilas(fila1, fila2);
    }

    static void MostrarFilas(Queue<int> f1, Queue<int> f2)
    {
        Console.WriteLine("Fila 1: " + string.Join(", ", f1));
        Console.WriteLine("Fila 2: " + string.Join(", ", f2));
    }
}
