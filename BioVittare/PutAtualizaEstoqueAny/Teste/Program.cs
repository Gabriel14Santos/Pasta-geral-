using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using PutAtualizaEstoqueSite;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
       {
            PutAtualizaEstAny api = new PutAtualizaEstAny();

            api.Dominio = "https://sandbox-api.anymarket.com.br/v2/";
            api.Url = "stocks";
            api.Token = "SB39983035L205000417E1833209756247C173989775624700O891.I";
            api.Banco = "Alvo_ERP_Teste";
            api.Execute(null);
    
            Console.WriteLine(api.Result);

        }

    }
}


