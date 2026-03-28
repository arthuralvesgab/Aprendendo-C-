using System;
using System.Security;

class Loop
{
    static void Main()
    {
    Console.WriteLine("Digite seu nome: ");
    string nome = Console.ReadLine();

    double nota;
    bool valido = false;

    while (!valido)
        {
            Console.WriteLine("Digete sua nota (0 a 10):");

            if (double.TryParse(Console.ReadLine(), out nota))
            {
                if(nota >= 0 && nota <= 10)
                {
                    valido = true;
                    if(nota < 5)
                    Console.WriteLine(nome + ", você foi reprovado.");
                    else if(nota < 7)
                    Console.WriteLine(nome + ", você está de recuperação.");
                    else
                    Console.WriteLine(nome + ", vocÇe está aprovado.");
                }
                else
                {
                    Console.WriteLine("Nota fora do intervalo!");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida!");
            }
        }
    }
    
}

    
