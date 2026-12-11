using System;

class Personagem
{
    public string nome;
    public int vida;
    public int forca;
    public int pocoes;
}

class Program
{
    static Random aleatorio = new Random();

    static void Main()
    {
        int vitoriasValente = 0;
        int vitoriasLeon = 0;
        string jogarNovamente;

        Console.WriteLine("====================================");
        Console.WriteLine("          BEM-VINDO AO JOGO!");
        Console.WriteLine("====================================");
        Console.WriteLine("Voce controla VALENTE!");
        Console.WriteLine("LEON e o vilao, controlado pela maquina.");
        Console.WriteLine("====================================");

        do
        {
            Personagem heroi = new Personagem();
            heroi.nome = "Valente";
            heroi.vida = 100;
            heroi.forca = 50;
            heroi.pocoes = 3;

            Personagem monstro = new Personagem();
            monstro.nome = "Leon";
            monstro.vida = 100;
            monstro.forca = 45;

            Console.WriteLine("\n========== NOVA PARTIDA ==========");

            while (heroi.vida > 0 && monstro.vida > 0)
            {
                Console.WriteLine("\n----------- STATUS -----------");
                Console.WriteLine($"{heroi.nome}: {heroi.vida} de vida");
                if (heroi.pocoes > 0)
                {
                    Console.WriteLine($"Voce ainda tem {heroi.pocoes} pocoes");
                }
                else
                {
                    Console.WriteLine("Voce nao tem mais pocoes");
                }
                Console.WriteLine($"{monstro.nome}: {monstro.vida} de vida");
                Console.WriteLine("------------------------------");

                Console.WriteLine("\n>>> SUA VEZ, GUERREIRO! <<<");
                Console.WriteLine("1 - Atacar Leon");
                Console.WriteLine("2 - Usar pocao");
                Console.Write("Escolha sua acao: ");

                string escolha = Console.ReadLine();

                if (escolha == "1")
                {
                    Atacar(heroi, monstro);
                }
                else if (escolha == "2")
                {
                    bool usouPocao = UsarPocao(heroi);
                    if (!usouPocao)
                    {
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Opcao invalida! Tente novamente.");
                    continue;
                }

                if (monstro.vida <= 0)
                {
                    break;
                }

                Console.WriteLine("\n>>> VEZ DE LEON! <<<");
                Atacar(monstro, heroi);

                if (heroi.vida <= 0)
                {
                    break;
                }
            }

            Console.WriteLine("\n================================");
            Console.WriteLine("          FIM DE PARTIDA!");
            Console.WriteLine("================================");

            if (heroi.vida <= 0)
            {
                Console.WriteLine("Desta vez, Leon levou a melhor.");
                vitoriasLeon++;
            }
            else if (monstro.vida <= 0)
            {
                Console.WriteLine("Voce conseguiu! Leon foi derrotado.");
                vitoriasValente++;
            }

            Console.WriteLine("\n========== PLACAR GERAL ==========");
            Console.WriteLine($"Vitorias de Valente: {vitoriasValente}");
            Console.WriteLine($"Vitorias de Leon: {vitoriasLeon}");
            Console.WriteLine("==================================");

            do
            {
                Console.WriteLine("\nDeseja jogar novamente? (S/N)");
                jogarNovamente = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (jogarNovamente != "S" && jogarNovamente != "N")
                {
                    Console.WriteLine("Opcao invalida! Digite S ou N.");
                }
            } while (jogarNovamente != "S" && jogarNovamente != "N");

        } while (jogarNovamente == "S");

        Console.WriteLine("\n================================");
        Console.WriteLine("          PLACAR FINAL");
        Console.WriteLine("================================");
        Console.WriteLine($"Vitorias de Valente: {vitoriasValente}");
        Console.WriteLine($"Vitorias de Leon: {vitoriasLeon}");
        Console.WriteLine("Obrigado por jogar!");
    }

    static void Atacar(Personagem atacante, Personagem alvo)
    {
        int dano = aleatorio.Next(10, atacante.forca + 1);
        alvo.vida -= dano;

        if (alvo.vida < 0)
        {
            alvo.vida = 0;
        }

        Console.WriteLine($"{atacante.nome} atacou {alvo.nome}!");
        Console.WriteLine($"Dano causado: {dano}");
        Console.WriteLine($"Vida de {alvo.nome}: {alvo.vida}");
    }

    static bool UsarPocao(Personagem heroi)
    {
        if (heroi.pocoes <= 0)
        {
            Console.WriteLine("Voce nao tem mais pocoes!");
            return false;
        }

        if (heroi.vida >= 100)
        {
            Console.WriteLine("Sua vida ja esta cheia!");
            return false;
        }

        heroi.vida += 30;
        if (heroi.vida > 100)
        {
            heroi.vida = 100;
        }

        heroi.pocoes--;

        Console.WriteLine("\nValente usou uma pocao de cura!");
        Console.WriteLine($"Vida atual: {heroi.vida}");
        if (heroi.pocoes > 0)
        {
            Console.WriteLine($"Voce ainda tem {heroi.pocoes} pocoes!");
        }
        else
        {
            Console.WriteLine("Voce nao tem mais pocoes!");
        }
        return true;
    }
}