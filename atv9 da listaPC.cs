using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        Queue<string> fila = new Queue<string>();
        fila.Enqueue("Pessoa1");
        fila.Enqueue("Pessoa2");
        fila.Enqueue("Pessoa3");
        fila.Enqueue("Pessoa4");
        fila.Enqueue("Pessoa5");

        Console.WriteLine("Fila inicial:");
        MostrarFila(fila);

        
        fila.Dequeue();
        fila.Dequeue();

        
        fila.Enqueue("Pessoa6");

        Console.WriteLine("\nFila após remover 2 pessoas e adicionar Pessoa6:");
        MostrarFila(fila);
    }

   
    static void MostrarFila(Queue<string> fila)
    {
        foreach (string pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }
    }
}
