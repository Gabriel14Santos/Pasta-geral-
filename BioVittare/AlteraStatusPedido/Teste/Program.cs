using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            AlteraStatusPedido api = new AlteraStatusPedido();
            api.Base = "Alvo_ERP_Teste";
            api.DadosEntrada = @"100577372\n100577368\n100577366";
            api.SerieDestino = @"02InclusaoFCerta";

            api.Execute(null);

           
           
          // Console.WriteLine(obj);
           // Console.WriteLine(api.Message);
           // Console.WriteLine(api.QTDRegistro);
        }
    }
}


