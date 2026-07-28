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
                              ""dominio"": ""https://biovittare2.cammino.digital/"",
                              ""url"": ""/rest/V1/customers/"",
                                ""token"" : ""eyJraWQiOiIzIiwiYWxnIjoiSFMyNTYifQ.eyJ1aWQiOjE2LCJ1dHlwaWQiOjIsImlhdCI6MTc2MDEyNDUxMiwiZXhwIjoxNzYwMTI4MTEyfQ.iEV-4rwSE0Ucz-zhsknVQrEI0mh47AHZ6-u487GXg4Y"",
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