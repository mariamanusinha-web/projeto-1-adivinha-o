using System; 
using System.Collections.Generic;

class Aluno
{
    public string nome;
     public double nota;
}

class Program
{
    static void Main()
    {
        List<Aluno> alunos = new List<Aluno>();

        int escolha = 0;
       
        while (escolha != 3)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Encerrar programa");
            Console.WriteLine("Escolha uma opção:");

           escolha = int.Parse(Console.ReadLine().Trim());

            if (escolha == 1)
            {
                Console.WriteLine("Digite o nome do aluno:");
                string nome = Console.ReadLine();

                Console.WriteLine("Digite a nota do aluno:");
                double nota = double.Parse(Console.ReadLine());

                Aluno novoAluno = new Aluno();
                novoAluno.nome = nome;
                novoAluno.nota = nota;

                alunos.Add(novoAluno);

                Console.WriteLine("Aluno cadastrado com sucesso!");
            }
            else if (escolha == 2)
            {
                foreach (Aluno aluno in alunos)
                {
                    Console.WriteLine($"Nome: {aluno.nome}");
                    Console.WriteLine($"Nota: {aluno.nota}");
                }
            }
            else if (escolha == 3)
            {
                Console.WriteLine("Encerrando programa...");
            }
        
        }
    }
}