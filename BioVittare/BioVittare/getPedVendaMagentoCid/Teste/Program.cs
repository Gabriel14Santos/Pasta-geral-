using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            GetPedVendaMagento api = new GetPedVendaMagento();

            api.JsonInfAdicionais = @"{
    ""consumerKey"" : ""544f68a7d2b638a7b3f4e0a96d128e06"",
    ""consumerSecret"" : ""dbcbb12941dd479fd27b5870842c6215"",
    ""accessToken"" : ""63e4259e8c9f550909fe1baead75e56a"",
    ""tokenSecret"" : ""2a114d57531a0401b6a6628d45c08244"",
    ""dominio"" : ""https://admec.biovittare.com.br/api/"",
    ""url"" : ""rest/orders?"",
    ""filtro1"" : ""updated_at"",
    ""Filtro1Inf"" : ""2024-11-08 07:00"",
    ""filtro2"" : ""total_paid"",
    ""filtro2Inf"" : ""0"",
    ""filtro3"" : ""produzir_em"",
    ""filtro3Inf"" : ""null=true""
}";

            api.Execute(null);

            string str = JsonConvert.SerializeObject(api.Result);
            dynamic obj = JsonConvert.DeserializeObject(str);
           
         //  Console.WriteLine(obj);
           // Console.WriteLine(api.Message);
           // Console.WriteLine(api.QTDRegistro);
        }
    }
}





