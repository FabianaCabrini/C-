using System;
using System.Reflection.Emit;
namespace PostoCombustivel
{
    public class Contador
    {
        public void Iniciar()
        {
            int alccol = 0;
            int gasolina = 0;
            int diesel = 0;

        int opc = 0;

        while (opc != 4)
        {
             Console.WriteLine("Escolha o tipo de combustível:");
                Console.WriteLine("[1] Álcool");
                Console.WriteLine("[2] Gasolina");
                Console.WriteLine("[3] Diesel");
                Console.WriteLine("[4] Encerrar");  

                System.Console.WriteLine("\nOpção:");

                opc = int.Parse(Console.ReadLine());

                switch(opc){
                    case 1:
                        alccol++;
                        break;
                     case 2:
                        gasolina++;
                        break;
                    case 3:
                        diesel++;
                        break;
                    case 4:
                        Console.WriteLine("Encerrando...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida, tente novamente.");
                        break;     
                }           
             }
            
            Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine($"Álcool: {alccol}");
            Console.WriteLine($"Gasolina: {gasolina}");
            Console.WriteLine($"Diesel: {diesel}");
        }
    }

}