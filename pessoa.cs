using System;
using System.Collections.Generic;

class Pessoa
{
    public string Nome;
    public int Idade;
}

class Programa
{
    static List<Pessoa> pessoas = new List<Pessoa>();

    static void Main()
    {
        bool executando = true;

        while (executando)
        {
            int opcao = MostrarMenu();

            switch (opcao)
            {
                case 1:
                    AdicionarPessoa();
                    break;

                case 2:
                    ListarPessoas();
                    break;

                case 3:
                    BuscarPessoa();
                    break;

                case 4:
                    Console.WriteLine("Saindo...");
                    executando = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }

    static int MostrarMenu()
    {
        Console.WriteLine("\n--- MENU ---");
        Console.WriteLine("1 - Adicionar pessoa");
        Console.WriteLine("2 - Listar pessoas");
        Console.WriteLine("3 - Buscar pessoa");
        Console.WriteLine("4 - Sair");

        while (true)
        {
            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out int opcao))
                return opcao;

            Console.WriteLine("Digite um número válido!");
        }
    }

    static void AdicionarPessoa()
    {
        Pessoa p = new Pessoa();

        Console.WriteLine("Digite o nome:");
        p.Nome = Console.ReadLine() ?? "";

        Console.WriteLine("Digite a idade:");
        while (!int.TryParse(Console.ReadLine(), out p.Idade))
        {
            Console.WriteLine("Idade inválida!");
        }

        pessoas.Add(p);

        Console.WriteLine("Pessoa cadastrada!");
    }

    static void ListarPessoas()
    {
        if (pessoas.Count == 0)
        {
            Console.WriteLine("Nenhuma pessoa cadastrada.");
            return;
        }

        Console.WriteLine("\nLista de pessoas:");

        foreach (Pessoa p in pessoas)
        {
            Console.WriteLine($"Nome: {p.Nome} | Idade: {p.Idade}");
        }
    }

    static void BuscarPessoa()
    {
        Console.WriteLine("Digite o nome para buscar:");
        string busca = Console.ReadLine() ?? "";

        foreach (Pessoa p in pessoas)
        {
            if (p.Nome.ToLower() == busca.ToLower())
            {
                Console.WriteLine($"Encontrado: {p.Nome} - {p.Idade} anos");
                return;
            }
        }

        Console.WriteLine("Pessoa não encontrada.");
    }
}