using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostAtualizaReservaCT api = new PostAtualizaReservaCT();

            api.Base = "J_Silva_Teste";
            api.Execute(null);
             }
    }
}


