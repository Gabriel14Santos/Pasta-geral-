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
            CancelaCTPag api = new CancelaCTPag();
            api.Base = "J_Silva_Teste";
            api.JsonContrato = @"
{
<<<<<<< HEAD
    ""Contrato"": ""000000433"",
=======
    ""Contrato"": ""000001201"",
>>>>>>> 240f4f1dffd5f380a8792c43c7989eae797d5280
    ""EmpresaCod"": ""1.01"",
    ""UsuCod"" : ""RIOSOFT"",
    ""DataNotificacao"": ""2025-05-05T00:00:00"",
    ""MotivoCanc"": ""Solicitação do proprietário"",
    ""DiasCarencia"": 45,
    ""BPAId"" : ""ABC123abc456""
}";
            api.Execute(null);
             }
    }
}


