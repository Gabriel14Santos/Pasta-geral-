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
            api.Base = "Alvo_ERP_Teste";
            api.JsonInfAdicionais = @"{
          ""dominio"": ""https://biovittare2.cammino.digital/"",
          ""url"": ""/rest/V1/orders?"",
          ""filtro1"": ""updated_at"",
          ""Filtro1Inf"": ""2026-05-30 09:00:17"",
          ""filtro2"": ""status"",
          ""filtro2Inf"": ""total_paid"",
          ""token"": ""eyJraWQiOiIxIiwiYWxnIjoiSFMyNTYifQ.eyJ1aWQiOjE2LCJ1dHlwaWQiOjIsImlhdCI6MTc4MDQyNTMyMCwiZXhwIjoxNzgwNDI4OTIwfQ.VDmX952351XhpEF9IXBPf0E2Df5d3xQQUanviyLUuHQ""}";

            api.Execute(null);
            
            //string str = JsonConvert.SerializeObject(api.Result);
            //dynamic obj = JsonConvert.DeserializeObject(str);
           
            //Console.WriteLine(obj);
            //Console.WriteLine(api.Message);
            //Console.WriteLine(api.QTDRegistro);
        }
    }
}


