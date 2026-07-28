using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            GetProdutoMagento api = new GetProdutoMagento();

            api.JsonInfAdicionais = @"{
                             ""consumerKey"" : ""f0f09af7d35942797b91addc00cdc9bb"",
                               ""consumerSecret"" : ""18eb9055e8c2e0ae43036337b428fad0"",
                               ""accessToken"" : ""c577f336e7ddbcd0ebfb3834b14ec9ee"",
                                ""tokenSecret"" : ""bd32d3b96eeba03cae748ced56fc5971"",
                                ""dominio"" : ""https://www.biovittare.com.br/api/"",
                                ""url"" : ""rest/orders?"",
                                ""filtro1"" : ""updated_at"",
                                ""Filtro1Inf"" : ""2024-10-15 21:40"",
                            ""filtro2"" : ""total_paid"",
                            ""filtro2Inf"" : ""0""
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


