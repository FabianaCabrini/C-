using System;
namespace Password
{
    public class Senha
    {
        string _senha = "";

        public void VerificarSenha()
        {
            while( _senha != "1234senha")
            {
                System.Console.WriteLine("Insira sua senha: ");
                _senha = Console.ReadLine();

                if(_senha == "1234senha")
                {
                    System.Console.WriteLine("Acesso permitido");
                }
                else
                {
                    System.Console.WriteLine("Senha incorreta, tente novamente !");
                }
            }
        }
    }
}