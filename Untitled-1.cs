using System;
class pessoa
{
    static void Main()
    {
        Console.WriteLine("Digite seu nome:"); // pergunta no console write é a volta escrita
        string nome = Console.ReadLine(); // Read armazena a informação
        
        Console.WriteLine("Qual é a sua cidade?"); // pergunta no console
        string cidade = Console.ReadLine(); // String armazena texto

        Console.WriteLine("Qual a sua idade?"); // pergunta no console
// int é o valor numerico só armazena numero inteiro posit e negativo
//Parse tem perigo de dar erro se o usuario escrever o numero por extenso e valor decimal

        Console.WriteLine("Olá, " + nome + "!");
        Console.WriteLine("Você mora em " + cidade + ".");
        
        if(int.TryParse(Console.ReadLine(), out idade))
        {
            if (idade < 0)
            {
                Console.WriteLine("Idade inválida.");
            }
            else if (idade < 18)
            {
                Console.WriteLine(nome + ", você é menor de idade.");
            }
            else if (idade < 60)
            {
                Console.WriteLine(nome + ", você é adulto.");
            }
            else
            {
                Console.WriteLine(nome + ", você é idoso.");
            }


        } else
        {
            Console.WriteLine("Idade inválida. Por favor adicione um número inteiro.");
        }

        

    }
}