using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> Pa = new Stack<string>();
        Stack<string> Pb = new Stack<string>();
        Stack<string> Pc = new Stack<string>();

        Pa.Push("B3");
        Pa.Push("B2");
        Pa.Push("B1");

        Console.WriteLine("Pilha A inicial:");
        MostrarPilha(Pa);

        while (Pa.Count > 0)
        {
            Pc.Push(Pa.Pop());
        }
        while (Pc.Count > 0)
        {
            Pb.Push(Pc.Pop());
        }

        Console.WriteLine("\nPilha B final (mesma ordem que Pa):");
        MostrarPilha(Pb);
    }

    static void MostrarPilha(Stack<string> pilha)
    {
        foreach (string item in pilha)
        {
            Console.WriteLine(item);
        }
    }
}
