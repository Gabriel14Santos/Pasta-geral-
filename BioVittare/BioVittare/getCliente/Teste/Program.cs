using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            GetCliente api = new GetCliente();
            api.Base = "Alvo_ERP_Teste";
            api.JsonInfAdicionais = @"{
                             ""consumerKey"" : ""544f68a7d2b638a7b3f4e0a96d128e06"",
                               ""consumerSecret"" : ""dbcbb12941dd479fd27b5870842c6215"",
                               ""accessToken"" : ""63e4259e8c9f550909fe1baead75e56a"",
                                ""tokenSecret"" : ""2a114d57531a0401b6a6628d45c08244"",
                                ""dominio"" : ""https://admec.biovittare.com.br/api/"",
                                ""url"" : ""rest/customers/"",
                                ""clienteID"" : ""84710"",
                                   ""PEDMAGNTO"" : ""6666666""

}";

            api.Execute(null);

            string str = JsonConvert.SerializeObject(api.Result);
            dynamic obj = JsonConvert.DeserializeObject(str);
           
           // Console.WriteLine(obj);
           // Console.WriteLine(api.Message);
           // Console.WriteLine(api.QTDRegistro);
        }
    }
}


//"JsonInfCliente": {
//    "consumerKey": "f0f09af7d35942797b91addc00cdc9bb",
//    "consumerSecret": "18eb9055e8c2e0ae43036337b428fad0",
//    "accessToken": "c577f336e7ddbcd0ebfb3834b14ec9ee",
//    "tokenSecret": "bd32d3b96eeba03cae748ced56fc5971",
//    "dominio": "https://www.biovittare.com.br/api/",
//    "url": "rest/customers/",
//    "clienteID": "143012"
//  }