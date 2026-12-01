using System; // Permite usar comandos básicos do C#, como console e random. MyProperty { get; set; }
class Program // cria a classe principal do programa.
{
     static void Main() // É o metódo onde o programa começa a ser execultado.
    {
        string jogarNovamente = "Sim!";
        do // Cria um laço que permite jogar mais uma partida.
        {
            Console.WriteLine("\n=============================="); // Exibe uma linha decorativa.
            Console.WriteLine("Quem sou eu Bíblico");
            Console.WriteLine("==============================");

            Console.WriteLine("\nEscolha a dificuldade:");
            Console.WriteLine("1 - Fácil");
           
            Console.WriteLine("2 - Médio");

            Console.WriteLine("3 - Difícil");

            Console.Write("\nDigite o número do nível: ");
            int nível =
            int.Parse(Console.ReadLine()); // Lê a resposta e transforma o texto em número inteiro.

            string[] personagens =   
            new string [10]; // Cria um array para guardar os 10 personagens.
            string[] dica1 = 
            new string [10]; // Cria um array pra guardar a dica do personagem.
            string[] dica2 =
            new string[10];
            string[] dica3 =
            new string[10];

            if (nível == 1) // verifica se o jogador escolheu o nível fácil.
            {
                Console.WriteLine("\nVocê escolheu o nível FÁCIL!: ");
                personagens = new string[] // Preenche o array com os personagens fáceis.
                {
                    "Noé", "Abraão", "Sara", "Isaque", "Jacó", "José", "Moisés", "Josué", "Sansão", "Davi"
                };
                dica1 = new string[] // Guarda a primeira dica de cada personagem na mesma ordem dos nomes.
                {
                    "Minha história envolve uma grande chuva.", 
                    "Deus me chamou para sair da minha terra.",
                    "Recebi uma promessa quando já era idosa.",
                    "Meu nascimento foi anunciado como parte de uma promessa.", 
                    "Tive um sonho com uma escada que chegava aos céus.",
                    "Fui vendido pelos meus irmãos.",
                    "Fui colocado num cesto quando era bebê.",
                    "Fui escolhido para liderar Israel depois de Moisés.",
                    "Fui conhecido pela minha grande força.",
                    "Enfrentei um gigante quando ainda era jovem."
                };
                
                dica2 = new string[]
                {
                    "Construí uma grande embarcação.",
                    "Fiz uma aliança com Deus.",
                    "Dei a luz a um filho na velhice.",
                    "Sou filho de Abraão e Sara.",
                    "Meu nome foi mudado após uma luta durante a noite.",
                    "Interpretei sonhos enquanto estava no Egito.",
                    "Deus me chamou para libertar Israel do Egito.", 
                    "Atravessei o rio Jordão com o povo de Israel.",
                    "Meu cabelo foi cortado por Dalila.", 
                    "Derrotei um gigante com uma funda e uma pedra."
                };
                dica3 = new string[]
                {
                    "Minha família entrou na arca comigo.",
                    "Sou conhecido como pai de muitas nações.",
                    "Meu filho se chama Isaque.",
                    "Fui levado para ser oferecido como sacrifico, mas Deus providenciou carneiro.",
                    "Tive doze filhos que deram origem as tribos de Israel.",
                    "Tornei-me governador do Egito.",
                    "Recebi os dez mandamentos no monte sinai.",
                    "Conduzi o povo na conquista de Jericó.",
                    "Fui Juíz de Israel.",
                    "Tornei-me rei de Israel e escrevi muitos salmos."
                     };
               }
               else if (nível == 2)
               {
                    Console.WriteLine("\nVocê escolheu o nível MÉDIO!");
                    personagens = new string[]
                    {
                        "Rute", "Ester", "Gideão", "Débora", "Samuel", "Jonatas", "Elias", "Eliseu", "Daniel", "Neemias"
                    };
                    dica1 = new string[]
                    {
                        "Minha história envolve uma mudança para Belém.",
                        "Vivi durante o domínio persa.",
                        "Deus me chamou quando eu estava trabalhando no campo.",
                        "Fui uma líder em Israel.",
                        "Fui dedicado ao Senhor ainda quando era criança.",
                        "Minha história envolve uma amizade muito conhecida.",
                        "Enfrentei os profetas de Baal.",
                        "Fui discipulo de um grande profeta.",
                        "Fui levado para viver na Babilônia.",
                        "Minha história envolve a resconstrução de uma cidade."
                    };
                    dica2 = new string[]
                    {
                        "Sou uma mulher moabita que acompanhou a sogra.",
                        "Tornei-me rainha e precisei tomar uma decisão arriscada.",
                        "Meu exército foi reduzido para apenas 300 homens.",
                        "Julguei Israel mas também era profetisa.",
                        "Ouvi Deus me chamar enquanto estava deitado.",
                        "Sou filho do Rei Saul e amigo de Davi.",
                        "Avisei que não haveria chuva por um tempo.",
                        "Recebi a capa de Elias.",
                        "Sobrevivi a uma cova de leões.",
                        "Recebi notícas sobre os muros de Jerusalém."
                    };
                    dica3 = new string[]
                    {
                        "Casei-me com Boaz.",
                        "Arrisquei minha vida para interceder pelo meu povo.",
                        "Venci os medianitas com uma estratégias inesperada.",
                        "Convoquei Baraqe para lutar contra Sisera.",
                        "Unji Saul e depois Davi como reis.",
                        "Ajudei Davi a escapar da perseguição de Saul.",
                        "Fui levado ao céu em um redemoinho.", 
                        "Realizei um milagre envolvendo um machado que flutuou.",
                        "Meus amigos foram lançados em uma fornalha ardente.",
                        "Liderei a reconstrução dos muros de Jerusalém."
                    };

                }
               else if (nível == 3)
            {
                Console.WriteLine("\nVocê escolheu o nível DÍFICIL! Boa sorte!");
                personagens = new string[]
                {
                    "Eúde", "Jael", "Hulda", "Micaías", "Mefibosete", "Onésimo", "Epafras", "Priscila", "Ebed-Meleque", "Barzilai"
                };
                dica1 = new string[]
                 
                 {  
                    "Minha história aparece no livro de Juízes.",
                    "Minha história está relacionada a uma guerra contra Sisera.",
                    "Fui consultada durante o reinado de Josias.",
                    "Fui um profeta que não concordou com outros profetas.",
                    "Minha história envolve a família de Saul.",
                    "Minha história aparece no Novo Testamento.",
                    "Fui um servo de Cristo mencionado por Paulo.",
                    "Trabalhei ao lado de um homem chamado Áquila.",
                    "Minha história envolve o profeta Jeremias.",
                    "Ajudei Davi em um momento difícil."
                };
                dica2 = new string[]
                {
                    "Eu era canhoto e fui escolhido para libertar Israel.",
                    "Usei uma estaca de tenda contra um comandante inimigo.",
                    "Eu era uma profetisa que vivia em Jerusalém.",
                    "Meu nome aparece em um relato sobre o rei Acabe.",
                    "Eu era filho de Jonatas e tinha deficiência nos pés.",
                    "Fui escravo de Filemon.",
                    "Orei com dedicação pelos cristãos de Colossos.",
                    "Ensinei Apolo com mais precisão sobre o caminho de Deus.",
                    "Resgatei Jeremias de uma cisterna.",
                    "Era um homem idoso de Gileade."
                };
                dica3 = new string[]
                {
                    "Matei o rei Eglom de Moabe.",
                    "Derrotei Sisera enquanto ele estava dormindo.",
                    "Confirmei a mensagem de juízo depois que o livro da lei foi encontrado.",
                    "Fui filho de Inla e anunciei a derrota de acabe.",
                    "Davi me recebeu a mesa por causa da aliança que fez com meu pai.",
                    "Paulo pediu que Filemon me recebesse como um irmão amado.",
                    "Paulo mencionou meu trabalho e minhas orações pela igreja de Colossos.",
                    "Meu nome aparece junto ao de Áquila em Atos e nas carta de Paulo.",
                    "Fui um funcionário etiópe do palácio do rei Zedequias.",
                    "Ofereci provisões a Davi quando ele fugia de Absalão."
                };
            }
            else // executa quando o jogador digita uma opção diferente de 1, 2 e 3.
            {
                Console.WriteLine("\nOpção inválida");
            }
            if (nível >= 1 && nível <= 3) //Verifica se o nível escolhido está entre as 3 opções válidas.
            {
                int sorteio = Random.Shared.Next(0, personagens.Length); // sorteia uma opção entre 0 e 9 do array.
                string personagem = personagens[sorteio]; // Guarda o personagem sorteado.
                string[] dicas = new string[] //Cria um novo array reunindo as três dicas do personagem sorteado.
                {
                    dica1[sorteio], // pega a primeira dica da posição sorteada.
                    dica2[sorteio],
                    dica3[sorteio]
                };
                string palpite = ""; // cria uma variável para guardar a resposta do jogador.
                int númeroDica = 0; // Começa contando as dicas a partir da posição 0.
                Console.WriteLine("\nO personagem foi sorteado!");
                Console.WriteLine("Você terá 3 tentativas! Pronto ou não, começaremos hahahaha!");

                while (númeroDica < 3 && palpite.Trim().ToLower() != personagem.ToLower())
                {
                    Console.WriteLine("\nDica " + (númeroDica + 1) + ":");
                    Console.WriteLine(dicas[númeroDica]);
                    Console.Write("\nQUEM SOU EU? ");
                    palpite = Console.ReadLine();

                    if (palpite.Trim().ToLower() == personagem.ToLower())
                    {
                        Console.WriteLine("\nParabéns! Você acertou!");
                    }
                    else
                    {
                        Console.WriteLine("\nErrou! Muito ruim hahahaa!");
                        númeroDica++;
                    }
                }

                if (palpite.Trim().ToLower() != personagem.ToLower())
                {
                    Console.WriteLine("\nSuas tentativas acabaram!");
                    Console.WriteLine("O personagem era: " + personagem);
                }
            }

            Console.Write("\nDeseja jogar novamente? (s/n): ");
            jogarNovamente = Console.ReadLine().Trim().ToLower();

        } while (jogarNovamente == "s");

        Console.WriteLine("\nObrigado por jogar!");

    }
}