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
            CancelaCTRec api = new CancelaCTRec();
            api.Base = "J_Silva_Teste";
            api.JsonContrato = @"
{
    ""Contrato"": ""000001246"",
    ""EmpresaCod"": ""1.01"",
    ""UsuCod"" : ""RIOSOFT"",
    ""DataNotificacao"": null,
   ""DataCancIT"": ""2025-06-02T00:00:00"",
    ""MotivoCanc"": null ,
    ""DiasCarencia"": 10 , 
    ""BPAId"" : ""ABC123abc456""
}";
            api.Execute(null);
             }
    }
}


