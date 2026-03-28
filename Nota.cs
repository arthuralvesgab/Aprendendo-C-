using System;

class Nota
{
    static void Main()
    {
        Console.WriteLine("Digite seu nome:");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite sua nota (0 a 10):");

        if (double.TryParse(Console.ReadLine(), out double nota))
        {
            if (nota < 0 || nota > 10)
            {
                Console.WriteLine("Nota inválida. Por favor, digite um valor entre 0 e 10.");
            }
            else if (nota < 5)
            {
                Console.WriteLine(nome + ", você está reprovado.");
            }
            else if (nota < 7)
            {
                Console.WriteLine(nome + ", você está de recuperação.");
            }
            else
            {
                Console.WriteLine(nome + ", você está aprovado.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida! Digite apenas números.");
        }
    }
}