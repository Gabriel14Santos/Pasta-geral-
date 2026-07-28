using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            GeraListaNotificao api = new GeraListaNotificao();
            api.Empresa = "1.01";
            api.Base = "P&F_ERP_Teste";
            api.Execute(null);

        }

    }
}


