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
              ""DEPARTAMENTOS"": ""DIGITAL,OPERACIONAL,COMERCIAL"",
            ""AGRUPADEPARTAMENTO"": ""True""
            }";

            api.Execute(null);
            Console.WriteLine(api.Message);
        }
    }
}


