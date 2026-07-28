using beew4y.BPA.Task;

using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PushPedSmartEnvios api = new PushPedSmartEnvios();


            api.Dominio = "https://api.smartenvios.com/v1";
            api.TokenSmart = "988jPbDh3DajLnCr1631ypu9zhmc4pdkqb";
            api.Base = "Alvo_ERP_Teste";
            api.Fluxo = "Envio";

            api.JsonEntrada = @"{   
              ""EMPRESA"": ""1.01"",
              ""CODIGO_PEDIDO"": ""0020950""
                    }
                    ";

                        api.Execute(null);
            //Console.WriteLine(api.Message);
        }
    }
}


