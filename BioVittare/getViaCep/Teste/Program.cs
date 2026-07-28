using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using System.Globalization;

namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            getViaCEP api = new getViaCEP();

            api.Dominio = "https://viacep.com.br/ws/";
             api.Codigo = "14905164";
            api.Filtro1 = "/json/";
            api.PedidoMagento = "123456789";
            api.Base = "Alvo_ERP_Teste";
           // api.Dominio = "https://ws1.soc.com.br/WebSoc/exportadados?parametro={%27empresa%27:%27536539%27,%27codigo%27:%27140862%27,%27chave%27:%277a337775d0fb61adc0b8%27,%27tipoSaida%27:%27json%27,%27datainicio%27:%2722/08/2023%27,%27datafim%27:%2722/08/2023%27}";
            api.Execute(null);

            string str = JsonConvert.SerializeObject(api.Result);
            dynamic obj = JsonConvert.DeserializeObject(str);

            //Console.WriteLine(obj);
            // Console.WriteLine(api.Message);



        }

    
    }
}