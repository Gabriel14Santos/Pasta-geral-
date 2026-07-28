using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;




namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            AlteraTextoLivreForm api = new AlteraTextoLivreForm();
            api.Base = "J_Silva_Teste";
            api.JsonContrato = @"
{
    ""Contrato"": ""000001182"",
    ""DataInicial"": ""00/08/2024"",
    ""DataFinal"": ""00/09/2024"",
	""FuncTexto"": ""Substituir"",
	""TextoLivre"": ""SIM"",
	""NameUsu"": ""Gabriel Santos"",
	""BPAId"": ""ad23509b - d4b1 - 4123 - 92c3 - 53a4ce4db941""
 }";
            api.Execute(null);
             }
    }
}


