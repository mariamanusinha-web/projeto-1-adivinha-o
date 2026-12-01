using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> itens = new List<string>();
       
        while (true)
        {
        Console.WriteLine("Bem-vinda à sua lista de compras!");
        Console.WriteLine("==============================");
        Console.WriteLine("Menu de opções:");
        Console.WriteLine("==============================");
        Console.WriteLine("1 - Adicionar item.");
        Console.WriteLine("2 - Ver lista.");
        Console.WriteLine("3 - Finalizar compras.");
        Console.WriteLine("==============================");
        Console.WriteLine("Digite o número da opção desejada:");

        string escolha = Console.ReadLine();
        Console.WriteLine("Opção digitada " + escolha);
        if (escolha == "1")
        {
            Console.WriteLine("Você escolheu adicionar um item!");
            Console.WriteLine("Digite o nome do item:");
           
            string item = Console.ReadLine();
            itens.Add(item);
          }
          else if (escolha == "2")
            {
                Console.WriteLine("Sua lista de compras:");
                if (itens.Count == 0)
                {
                    Console.WriteLine("Sua lista está vazia.");
                }
                else
                {
                    foreach (string item in itens)
                    {
                        Console.WriteLine(item);
                    }
                }
            } 
            else if (escolha == "3")
            {
                Console.WriteLine("Compras finalizadas, até a próxima!");

                break; 
            }
        }
    }
}