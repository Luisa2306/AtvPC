using System;

class Program
{
    static void Main()
    {
        int[] array1 = new int[5];

        for (int i = 0; i < array1.Length; i++)
        {
            Console.Write($"Digite o {i + 1}º número inteiro: ");
            array1[i] = int.Parse(Console.ReadLine());
        }

        int[] array2 = (int[])array1.Clone();
        Array.Reverse(array2);

      
        Console.WriteLine("\nArray original:");
        for (int i = 0; i < array1.Length; i++)
        {
            Console.Write(array1[i] + " ");
        }

       
        Console.WriteLine("\nArray invertido:");
        for (int i = 0; i < array2.Length; i++)
        {
            Console.Write(array2[i] + " ");
        }

        Console.WriteLine(); 
    }
}
