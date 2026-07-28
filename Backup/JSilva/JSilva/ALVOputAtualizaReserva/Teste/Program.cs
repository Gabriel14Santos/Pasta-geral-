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
            ALVOputAtualizaReserva api = new ALVOputAtualizaReserva();
                
            api.Base = "J_Silva_Teste";
            api.Json = @"{
  ""EMPRESA"": ""1.01"",
  ""NUMERO"": ""000000013"",
  ""TIPO"": ""Novo_Contrato""
}";

            api.Execute(null);
            Console.WriteLine(api.Message);
        }
    }
}


