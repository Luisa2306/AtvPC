using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> usuarios = new List<string>();
        int opcao;

        do
        {
            Console.WriteLine("\n=== MENU DE USUÁRIOS ===");
            Console.WriteLine("1 - Adicionar usuário");
            Console.WriteLine("2 - Remover usuário");
            Console.WriteLine("3 - Substituir usuário");
            Console.WriteLine("4 - Limpar lista");
            Console.WriteLine("5 - Listar usuários");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite o nome do usuário que deseja adicionar: ");
                    string novoUsuario = Console.ReadLine();
                    usuarios.Add(novoUsuario);
                    Console.WriteLine("Usuário adicionado com sucesso!");
                    break;

                case 2:
                    Console.Write("Digite o nome do usuário que deseja remover: ");
                    string usuarioRemover = Console.ReadLine();
                    if (usuarios.Remove(usuarioRemover))
                        Console.WriteLine("Usuário removido com sucesso!");
                    else
                        Console.WriteLine("Usuário não encontrado!");
                    break;

                case 3:
                    Console.Write("Digite o nome do usuário que deseja substituir: ");
                    string antigo = Console.ReadLine();
                    int indice = usuarios.IndexOf(antigo);

                    if (indice != -1)
                    {
                        Console.Write("Digite o novo nome: ");
                        string novo = Console.ReadLine();
                        usuarios[indice] = novo;
                        Console.WriteLine("Usuário substituído com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Usuário não encontrado!");
                    }
                    break;

                case 4:
                    usuarios.Clear();
                    Console.WriteLine("Lista de usuários limpa!");
                    break;

                case 5:
                    Console.WriteLine("Usuários cadastrados:");
                    if (usuarios.Count == 0)
                        Console.WriteLine("(Nenhum usuário na lista)");
                    else
                        foreach (string u in usuarios)
                            Console.WriteLine("- " + u);
                    break;

                case 0:
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida! Tente novamente.");
                    break;
            }

        } while (opcao != 0);
    }
}

