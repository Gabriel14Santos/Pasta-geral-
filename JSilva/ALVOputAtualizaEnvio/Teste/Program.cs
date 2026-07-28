using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using PostPedVenda2;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostAtualizaEnvio api = new PostAtualizaEnvio();        
api.Base = "J_Silva_Teste";
 api.Json = @"{
  ""EMPRESA"": ""1.01"",
  ""NUMERO"": ""0000277"",
  ""TIPO"": ""Gerou_ServAtribuido""
}";
            api.Execute(null);
        }
    }
}


