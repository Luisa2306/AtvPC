using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Cria e carrega a lista com as cores
        List<string> cores = new List<string> { "Branco", "Vermelho", "Amarelo", "Azul", "Rosa" };

        Console.WriteLine("Lista original:");
        foreach (string cor in cores)
        {
            Console.Write(cor + " ");
        }

        // Remove os 3 primeiros e coloca no final
        for (int i = 0; i < 3; i++)
        {
            string corRemovida = cores[0]; // pega o primeiro item
            cores.RemoveAt(0);             // remove 0 númeroda frente
            cores.Add(corRemovida);        // adiciona o número no final
        }

        // Mostra o resultado
        Console.WriteLine("\n\nLista após mover os 3 primeiros para o final:");
        foreach (string cor in cores)
        {
            Console.Write(cor + " ");
        }

        Console.WriteLine(); 
    }
}

