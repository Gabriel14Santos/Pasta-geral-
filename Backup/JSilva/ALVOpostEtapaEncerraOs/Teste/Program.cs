using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using PostPedVenda2;
using AlterOS;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostEtapaEncerraOs api = new PostEtapaEncerraOs();
            api.Token = "r6r41ycaHHANFA2aciHRcyrvcWDdFJgz/JaRq5dP9+ucGqX2jpY5OcbPhQw25/Q5tKwwPgzEkPbrr0KB//2JIJd8NZrBQ8AR7znhWPuwmOiag5qhweNsLa16F+WYiw6qugOGnYoHfp0X6Abk09qLAEEDp+0MYlEruXXzanwTYcUAXjEJadYHk8urc17ligHgHaV3NRn9W1uJWkLQRKTIDugu7Sa4w/y0driX5lhw9c3XXO/aXhPn8TcGEjR+/FhiVF/BSiUTwgN8hTejiFTHTJywkdS/5k40KShC603MEZaZgJX32bpwMofDBxbF20AZp3nRa2ru5jFSANb10gK+V6mOimBQ9nPN+8Pxpm0eWAwzB8KKF9TyFNFHfe7auCPkNMv/1+xmCHQpwS+XIiXgCuE/pCL2Y1m8gggi/Xictlm/Mm73SoDxwBO5QZOHS3e3r4aG1XbfavSgR5NfPP79Uw==";
            api.Url = "https://teste-jsilva.it4you.inf.br/api/OrdServ/InserirAlterarOrdServ";

            api.Base = "J_Silva_Teste";
            api.JsonDados = @"{""EmpCod"": ""1.01"",
                              ""Numero"": ""0000213"",
                              ""CodigoEntidade"": ""0000011"",
                              ""CodigoLocArmaz"": ""0001"",
                              ""CodigoTipoEtapa"": ""1.05"",
                              ""CodigoTipoEtapaProxima"": ""1.04"",
                              ""DataHoraInicial"": ""2024-03-18T09:41:47"",
                              ""DataHoraFim"": ""2024-03-18T09:41:47"",
                              ""Tempo"": ""22024-03-18T09:41:47"",
                              ""CodigoUsuario"": ""ADM"",
                              ""CodigoFuncionario"": ""0000040""


}";
            api.Processo = "Etapa"; //Etapa ou Encerramento 
            api.Execute(null);
        }
    }
}
