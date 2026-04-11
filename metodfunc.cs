using System;


class metodFunc
{
    static void Main()
    {
        bool executando = true;
        while (executando)
        {
            int opcao = MostrarMenu();
            switch (opcao)
            {
                case 1:
                somar();
                break;

                case 2:
                Console.WriteLine("Saindo do programa...");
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
        Console.WriteLine("\nEscolha uma opção:");
        Console.WriteLine("1 - Somar");
        Console.WriteLine("2 - Sair");

        while (true)
        {
            String entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int opcao))
            return opcao;
            
            Console.WriteLine("Digite apenas números!");
        }
    }
    static void somar()
    {
        double num1 = LerNumero("Digite o primeiro número:");
        double num2 = LerNumero("Digite o segundo número:");

        double resultado = num1 + num2;
        Console.WriteLine($"Resultado: {resultado}");
    }
    static double LerNumero(string mensagem)
    {
        double numero;
        Console.WriteLine(mensagem);

        while (!double.TryParse(Console.ReadLine(), out numero))
        {
            Console.WriteLine("Valor inválido! Digite novamente:");

        }
        return numero;
    }

}
