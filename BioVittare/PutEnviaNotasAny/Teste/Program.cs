using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PutEnviaNotasAny api = new PutEnviaNotasAny();

            api.Dominio = "https://sandbox-api.anymarket.com.br/v2/";
            api.Url = "orders/";
            api.Filtro1 = "/nfe";
            api.Token = "SB39983035L205000417E1833209756247C173989775624700O891.I";
            api.Base = "Alvo_ERP_Teste";
            api.Operacao = "XML";
            api.Json = @"{
                  ""Empresa"": ""1.01"",
                  ""PedMagento"": """",
                  ""PedAnyMark"": ""475234"",
                  ""Modelo"": ""NF-e"",
                  ""Serie"": ""1"",
                  ""Numero"": ""0000000014"",
                  ""XmlArq"": ""XMLDANOTA"",
                  ""status"": ""INVOICED"",
                  ""invoice"": {
                    ""accessKey"": ""99999999999999999999999999999999999999999999"",
                    ""date"": ""2022-07-08T13:35:39-03:00"",
                    ""cfop"": ""5102""
                  }
                }";


            api.Execute(null);
    
        

        }

    }
}