using System;

class Program
{
    static void Main()
    {
        // Criamos o sorteio do computador.
        Random random = new Random();

        // Variáveis para controlar a partida.
        int vitorias = 0;
        int derrotas = 0;
        int empates = 0;
        int rodada = 0;

        // Melhor de 5 rodadas.
        while (rodada < 5)
        {
            rodada++;

            Console.WriteLine("\n=== RODADA " + rodada + " ===");

            Console.WriteLine("=== JOKENPÔ ===");
            Console.WriteLine("1 - Pedra");
            Console.WriteLine("2 - Papel");
            Console.WriteLine("3 - Tesoura");

            string escolhaJogador;

            // Verifica se a escolha do jogador é válida.
            while (true)
            {
                Console.Write("Digite sua escolha: ");
                escolhaJogador = Console.ReadLine().Trim().ToLower();

                if (escolhaJogador == "pedra" ||
                    escolhaJogador == "papel" ||
                    escolhaJogador == "tesoura")
                {
                    break;
                }

                Console.WriteLine("Opção inválida! Tente novamente.");
            }

            // O computador sorteia uma opção.
            int sorteio = random.Next(1, 4);

            string escolhaComputador;

            if (sorteio == 1)
            {
                escolhaComputador = "pedra";
            }
            else if (sorteio == 2)
            {
                escolhaComputador = "papel";
            }
            else
            {
                escolhaComputador = "tesoura";
            }

            // Mostra as escolhas.
            Console.WriteLine("\nSua escolha: " + escolhaJogador);
            Console.WriteLine("Computador: " + escolhaComputador);

            // Verifica quem venceu a rodada.
            string resultado;

            if (escolhaJogador == escolhaComputador)
            {
                resultado = "Empate";
            }
            else if (
                (escolhaJogador == "pedra" && escolhaComputador == "tesoura") ||
                (escolhaJogador == "papel" && escolhaComputador == "pedra") ||
                (escolhaJogador == "tesoura" && escolhaComputador == "papel"))
            {
                resultado = "Jogador";
            }
            else
            {
                resultado = "Computador";
            }

            Console.WriteLine("Resultado da rodada: " + resultado);

            // Contabiliza os resultados.
            if (resultado == "Jogador")
            {
                vitorias++;
            }
            else if (resultado == "Computador")
            {
                derrotas++;
            }
            else
            {
                empates++;
            }

            // Mostra o placar parcial.
            Console.WriteLine("\n--- PLACAR ATUAL ---");
            Console.WriteLine("Vitórias: " + vitorias);
            Console.WriteLine("Derrotas: " + derrotas);
            Console.WriteLine("Empates: " + empates);
        }

        // Estatísticas finais.
        Console.WriteLine("\n===== RESULTADO FINAL =====");

        Console.WriteLine("Total de rodadas: " + rodada);
        Console.WriteLine("Vitórias: " + vitorias);
        Console.WriteLine("Derrotas: " + derrotas);
        Console.WriteLine("Empates: " + empates);

        Console.WriteLine("\n===== PLACAR FINAL =====");

        Console.WriteLine("Jogador: " + vitorias);
        Console.WriteLine("Computador: " + derrotas);

        // Verifica o vencedor da partida.
        if (vitorias > derrotas)
        {
            Console.WriteLine("\nPARABÉNS! VOCÊ VENCEU!");
        }
        else if (derrotas > vitorias)
        {
            Console.WriteLine("\nO COMPUTADOR VENCEU!");
        }
        else
        {
            Console.WriteLine("\nA PARTIDA TERMINOU EMPATADA!");
        }

        Console.WriteLine("\nObrigado por jogar JOKENPÔ!");
    }
}