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
  ""NUMERO"": ""000000056"",
  ""USUARIO"": ""ADM"",
  ""TIPO"": ""001"",
  ""PRODUTO"": ""01.009.00005"",
  ""ORIGEM"": ""CT"",
  ""SEQ"": 3
}";

            api.Execute(null);
            Console.WriteLine(api.Message);
        }
    }
}


