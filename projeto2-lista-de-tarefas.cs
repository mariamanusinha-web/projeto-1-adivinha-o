using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> tarefas = new List<string>();

        while (true)
        {
            Console.WriteLine("==============================");
            Console.WriteLine("   SUA LISTA DE TAREFAS :)   ");
            Console.WriteLine("==============================");
            Console.WriteLine("   [1] + Adicionar tarefa   ");
            Console.WriteLine("   [2] = Listar tarefas   ");
            Console.WriteLine("   [3] -> Concluir tarefa   ");
            Console.WriteLine("   [4] X Remover tarefa   ");
            Console.WriteLine("   [0] Sair   ");
            Console.WriteLine("==============================");
            Console.WriteLine("Escolha uma opção: "); 

            string escolha = Console.ReadLine().Trim().ToLower();
            Console.WriteLine("Você escolheu " + escolha);

            if (escolha == "1")
            {
                Console.WriteLine("Você escolhe adicionar uma tarefa! :)");
                Console.WriteLine("Digite a tarefa:");

                string tarefa = Console.ReadLine().Trim();
                tarefas.Add(tarefa);
                Console.WriteLine("Tarefa cadastrada: [" + tarefa + "]");
            }
            else if (escolha == "2")
            {
                Console.WriteLine("Sua lista de tarefas:");
                if (tarefas.Count == 0)
                {
                    Console.WriteLine("Sua lista está vazia! :( ");
                }
                else
                {
                    foreach (string tarefa in tarefas)
                    {
                        Console.WriteLine(tarefa);
                    }
                }
            }        
            else if (escolha == "3")
            {
                Console.WriteLine("Qual tarefa você deseja concluir? :) ");
                Console.WriteLine("Digite o nome exato da tarefa: ");

                string tarefaConcluir = Console.ReadLine().Trim();
                Console.WriteLine("Você digitou: [" + tarefaConcluir + "]");
                Console.WriteLine("Quantidade de tarefas na lista: " + tarefas.Count);

                foreach (string tarefa in tarefas)
                {
                    Console.WriteLine("Tarefa armazenada: [" + tarefa + "]");
                }

                if (tarefas.Contains(tarefaConcluir))
                {
                    tarefas.Remove(tarefaConcluir);
                    Console.WriteLine("Muito bem! Mais uma tarefa concluída, mais um passo rumo aos seus objetivos!");

                }
                else
                {
                    Console.WriteLine("Essa tarefa não existe na sua lista! Confira novamente.");
                }
            }
            else if (escolha == "4")
            {
                Console.Write("Hora de abrir espaço na sua lista!");
                Console.WriteLine("Digite o nome exato da tarefa que deseja excluir: ");

                string tarefaExcluir = Console.ReadLine().Trim();

                if (tarefas.Contains(tarefaExcluir))
                {
                    tarefas.Remove (tarefaExcluir);
                    Console.WriteLine("Tarefa removida! Menos uma pendência para ocupar sua cabeça.");
                }
                 else
                {
                    Console.WriteLine("Essa tarefa não apareceu por aqui. Confira e tente novamente!");
                }
            }
            else if (escolha == "0")
            {
                Console.WriteLine("Lista encerrada por hoje! Até a próxima. :) ");
                break;
            }
        }
    }
}