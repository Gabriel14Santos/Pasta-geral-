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
            ListaItensCTTratada api = new ListaItensCTTratada();
            api.Base = "J_Silva_Teste";
            api.JsonContrato = @"
{
    ""Contrato"": ""000000894"",
    ""EmpresaCod"": ""1.01"",
    ""Tipo"":""PAG""
 }";
            api.Execute(null);
             }
    }
}


