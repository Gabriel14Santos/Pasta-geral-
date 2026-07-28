using beew4y.BPA.Task;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Diagnostics.Contracts;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PushConsultatokenCorreios api = new PushConsultatokenCorreios();
            api.URL = "https://apihom.correios.com.br/token/v1/autentica/cartaopostagem";
            api.Cartao = "0075538849";
            api.Contrato = "9912491701";
            api.DR = 74;
                api.Usuario = "00551478000100"; //usuTotalExpress
                api.Key = "tBW8fcn2zbN4YRFPw6EwyR6kwLDxUWCjrczDyu1V";//Senha TotalExpress
                api.Base = "Alvo_ERP_Teste";



            api.Execute(null);
        }

    }
}








