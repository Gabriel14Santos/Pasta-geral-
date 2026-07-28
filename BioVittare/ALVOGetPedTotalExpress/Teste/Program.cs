using beew4y.BPA.Task;

using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            GetPedidosEnvTotalExpre api = new GetPedidosEnvTotalExpre();

            api.Base = "Alvo_ERP_Teste";
            api.CodCorreio = "0008005";

            api.Execute(null);
            //Console.WriteLine(api.Message);
        }
    }
}


