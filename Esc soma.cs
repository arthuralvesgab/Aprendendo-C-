using System;

class Escolha
{
    static void Main()
    {
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\nEscolha uma opção:");
            Console.WriteLine("1 - Somar");
            Console.WriteLine("2 - Sair");

            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int opcao))
            {
                if (opcao == 1)
                {
                    Console.WriteLine("Digite o primeiro número:");
                    double num1;
                    while (!double.TryParse(Console.ReadLine(), out num1))
                    {
                        Console.WriteLine("Valor inválido! Digite novamente:");
                    }

                    Console.WriteLine("Digite o segundo número:");
                    double num2;
                    while (!double.TryParse(Console.ReadLine(), out num2))
                    {
                        Console.WriteLine("Valor inválido! Digite novamente:");
                    }

                    double resultado = num1 + num2;
                    Console.WriteLine("Resultado: " + resultado);
                }
                else if (opcao == 2)
                {
                    Console.WriteLine("Saindo do programa...");
                    executando = false;
                }
                else
                {
                    Console.WriteLine("Opção inválida!");
                }
            }
            else
            {
                Console.WriteLine("Digite apenas números!");
            }
        }
    }
}