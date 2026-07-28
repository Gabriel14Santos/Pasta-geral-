using beew4y.BPA.Task;
using Newtonsoft.Json;
//using ReadAPiFake;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            ALVOgetDeletePedVenda api = new ALVOgetDeletePedVenda();

            api.Dominio = "https://teste-jsilva.it4you.inf.br/api/";
            api.Url = "PedVenda/";
            api.Filtro1 = "Delete?codigoEmpresaFilial=1.01&numero=";
            api.NumPedido = "0000022";
            api.Token = "r6r41ycaHHANFA2aciHRcyrvcWDdFJgz/JaRq5dP9+ucGqX2jpY5OcbPhQw25/Q5tKwwPgzEkPbrr0KB//2JIJd8NZrBQ8AR7znhWPuwmOiag5qhweNsLa16F+WYiw6qugOGnYoHfp0X6Abk09qLAEEDp+0MYlEruXXzanwTYcUAXjEJadYHk8urc17ligHgHaV3NRn9W1uJWkLQRKTIDugu7Sa4w/y0driX5lhw9c3XXO/aXhPn8TcGEjR+/FhiVF/BSiUTwgN8hTejiFTHTJywkdS/5k40KShC603MEZaZgJX32bpwMofDBxbF20AZp3nRa2ru5jFSANb10gK+V6mOimBQ9nPN+8Pxpm0eWAwzB8KKF9TyFNFHfe7auCPkNMv/1+xmCHQpwS+XIiXgCuE/pCL2Y1m8gggi/Xictlm/Mm73SoDxwBO5QZOHS3e3r4aG1XbfavSgR5NfPP79Uw==";
            //api.Base = "MARCATO_TESTE";
            api.Execute(null);

        }




    }
}


