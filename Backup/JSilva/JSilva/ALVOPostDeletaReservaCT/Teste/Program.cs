using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostDeletaReservaCT api = new PostDeletaReservaCT();

            api.Base = "J_Silva_Teste";
            api.Json = @"{
  ""EMPRESA"": ""1.01"",
  ""NUMERO"": ""000000143"",
  ""DATASTAT"": ""2024-08-08T00:00:00"",
}";

            api.Execute(null);
             }
    }
}


