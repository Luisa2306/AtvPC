using System;

class Program
{
    static void Main()
    {
        int[] array1 = new int[10];// cria o array com 10 posições
        int[] array2 = new int[10];// o primeiro guarda os números digitadoes e o segundo vai guardar as multiplicações

        for (int i =  0; i < 10; i++) //o for serve p usuário preencher o array1 e ele vai repetir 10 vezes do 0 ate o 9
        {
            Console.Write("Digite um número: ");
            array1[i] = int.Parse(Console.ReadLine()); //aqui vai ler o número digitado e vai guardar na posição i do array1
        
        }

        for(int i = 0; i< 10; i++) //segundo for para fazer o cálculo do array2
        {
            if (i == 9)
            {
                array2[i] = array1[i] * 1; //se for o número 9 vai ser múltiplicado por 1
            }
            else
            {
                array2[i] = array1[i] * array1[i + 1]; // se não multiplica o número atual pelo proximo array1
            }
        }
        Console.WriteLine("array1: ");
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(array1[i] + " "); //aqui vai mostrar os valores do array1
        }
        Console.WriteLine("\nArray 2: ");
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(array2[i] + " "); //aqui vai mostrar o array2
        }
    
    
    }
}
