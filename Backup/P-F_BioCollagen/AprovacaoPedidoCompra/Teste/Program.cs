using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            ALVOPedCompra api = new ALVOPedCompra();
            api.Base = "P&F_ERP_Teste";
            api.JsonAdicionais = @"{    
  ""TIPOENVIO"": ""INICIO"",
  ""EMPRESA"": ""1.01"",
  ""PEDIDO"": ""0000079"",
  ""COMPRADOR"": ""0000006"",
  ""USUCOD"": ""RIOSOFT"",

}";
            api.Execute(null);
    
            Console.WriteLine(api.Result);

        }

    }
}


