using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostRetornaEmailFunc api = new PostRetornaEmailFunc();

            api.Base = "J_Silva_Teste";
            api.Json = @"{
  ""EMPRESA"": ""1.01"",
  ""DEPARTAMENTOS"": ""0000002,AGENDAMENTO"",
}";

            api.Execute(null);
            Console.WriteLine(api.Message);
        }
    }
}


