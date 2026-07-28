using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            FCIteste api = new FCIteste();

            api.Base = "Alvo_ERP";
            api.DateExecucao = "2099-01-09 11:00:00";
            api.Execute(null);
          
        }
    }
}


