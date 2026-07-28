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
            BuscaDadosOS api = new BuscaDadosOS();
            api.Base = "J_Silva_Teste";
            api.JsonDadosEntrada = @"{
    ""OrdServNum"": ""0000021"",
    ""EmpresaCod"": ""1.01"",
 }";
            api.Execute(null);
             }
    }
}


