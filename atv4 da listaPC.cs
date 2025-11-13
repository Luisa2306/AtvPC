using System;

class Program
{
    static void Main()
    {
        double[,] vendas = new double[12, 4]; 

        Console.WriteLine("Digite os valores das vendas (12 meses x 4 semanas):");
        for (int i = 0; i < 12; i++)
        {
            Console.WriteLine($"\nMês {i + 1}:");
            for (int j = 0; j < 4; j++)
            {
                Console.Write($"  Semana {j + 1}: ");
                vendas[i, j] = double.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\n=== Total vendido em cada mês ===");
        double totalAno = 0;
        for (int i = 0; i < 12; i++)
        {
            double totalMes = 0;
            for (int j = 0; j < 4; j++)
            {
                totalMes += vendas[i, j];
            }
            Console.WriteLine($"Mês {i + 1}: R$ {totalMes:F2}");
            totalAno += totalMes;
        }

        Console.WriteLine("\n=== Total vendido em cada semana (somando os 12 meses) ===");
        for (int j = 0; j < 4; j++)
        {
            double totalSemana = 0;
            for (int i = 0; i < 12; i++)
            {
                totalSemana += vendas[i, j];
            }
            Console.WriteLine($"Semana {j + 1}: R$ {totalSemana:F2}");
        }

        Console.WriteLine($"\n=== Total vendido no ano ===");
        Console.WriteLine($"R$ {totalAno:F2}");
    }
}

