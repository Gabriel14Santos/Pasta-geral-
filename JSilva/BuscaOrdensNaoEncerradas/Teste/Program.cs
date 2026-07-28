using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            BuscaOrdensNaoEncerradas api = new BuscaOrdensNaoEncerradas();
            api.Base = "J_Silva_Teste";
                       
            api.JsonEntrada = @"
                    {
                        ""EmpresaCod"": ""1.01"",
                        ""Doc"": ""000001210"",
                        ""ModOrig"": ""CT"",
                        ""Seq"": ""9999""
                        
                     }";

            api.Execute(null);


             }
    }
}


