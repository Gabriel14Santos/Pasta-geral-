using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostPedGeraOrdServ api = new PostPedGeraOrdServ();

            api.Base = "J_Silva_Teste";
            api.Json = @"{
  ""EMPRESA"": ""1.01"",
  ""NUMERO"": ""000000894"",
  ""USUARIO"": ""RIOSOFT"",
  ""TIPO"": ""019"",
  ""PRODUTO"": ""01.005.00001"",
  ""SEQ"": 1,
  ""ORIGEM"": ""CT""
}";

            api.Execute(null);
            Console.WriteLine(api.Message);
        }
    }
}


