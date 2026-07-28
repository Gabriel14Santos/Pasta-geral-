using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostRetornaDescricaoOrcamento api = new PostRetornaDescricaoOrcamento();

            api.Base = "J_Silva_Teste";
            api.Json = @"{
  ""EMPRESA"": ""1.03"",
  ""NUMERO"": ""3000085""
}";

            api.Execute(null);
            Console.WriteLine(api.Message);
        }
    }
}


