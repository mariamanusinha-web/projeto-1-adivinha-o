using System; 

class Program
{
    static void Main()
    {
       string resposta;
     
       do
       {
              int secreto = 
              Random.Shared.Next(1, 101);
              int palpite;
              int tentativas = 0; 

      Console.WriteLine("=== JOGO DE ADIVINHAÇÃO ===");
      Console.WriteLine("Tente adivinhar o númeor de 1 a 100"); 

      do
      {
        Console.WriteLine("Digite seu palpite:");
        palpite = 
        int.Parse(Console.ReadLine());
       
        tentativas++;
      
        if (palpite > secreto)
        {
                Console.WriteLine("O número secreto é menor!");
        }
        else if (palpite < secreto)
         {
                Console.WriteLine("O número secreto é maior!");
         }
         else
         {
                Console.WriteLine("Parabéns! Você acertou!");
         }
            
     } while (palpite != secreto);
        Console.WriteLine("Total de tentativas: " + tentativas);
        Console.Write("Jogar de novo?  (s/n): ");
        resposta = 
        Console.ReadLine();
       } while (resposta == "s");
       Console.WriteLine("Fim de jogo!");
                                     }
}                                 
                                                                           
                                


