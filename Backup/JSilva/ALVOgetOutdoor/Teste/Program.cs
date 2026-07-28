using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using PostPedVenda2;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            getOutdoor api = new getOutdoor();
                
            api.Base = "J_SILVA_TESTE";

            api.Execute(null);
            Console.WriteLine(api.Message);
        }
    }
}


