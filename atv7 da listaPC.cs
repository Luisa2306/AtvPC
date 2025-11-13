using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> pilha = new Stack<string>();
        pilha.Push("Prato1");
        pilha.Push("Prato2");
        pilha.Push("Prato3");
        pilha.Push("Prato4");
        pilha.Push("Prato5");

        Console.WriteLine("Pilha inicial:");
        MostrarPilha(pilha);

        pilha.Pop();
        pilha.Pop();


        pilha.Push("Prato6");

        Console.WriteLine("\nPilha após remover 2 pratos e adicionar o Prato6:");
        MostrarPilha(pilha);
    }

    static void MostrarPilha(Stack<string> pilha)
    {
        foreach (string prato in pilha)
        {
            Console.WriteLine(prato);
        }
    }
}
