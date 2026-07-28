using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            ProcessoCTCancelado api = new ProcessoCTCancelado();

            api.Base = "J_Silva_Teste";
<<<<<<< HEAD
            api.Contrato = "000000185"; 
=======
            api.Contrato = "000000287"; 
>>>>>>> 240f4f1dffd5f380a8792c43c7989eae797d5280
            api.EmpresaCod = "1.01";
            api.Execute(null);
             }
    }
}


