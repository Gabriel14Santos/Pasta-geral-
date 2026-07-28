using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;

namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PutTokenMagento api = new PutTokenMagento();
            api.Dominio = "https://biovittare2.cammino.digital/";
            api.Url = "/rest/V1/integration/admin/token";
            api.Json = @"{""username"":""alvox"",""password"":""YOMVdr897QQfMOrY64Eo""}";
            api.Execute(null);
            Console.WriteLine(api.LogExec);
        }

    }
}


