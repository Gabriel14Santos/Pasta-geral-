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
            ALVOgetItem api = new ALVOgetItem();


  //          api.Url = "EmpresaFilial/RetrieveDataSetPage?filter=Codigo%3D'";
//            api.Codigo = "1.02.0014";
//            api.Filtro = "'&order=Codigo&selectProperties=NomeFantasia&pageSize=10&pageIndex=1";

            api.Dominio = "https://teste-jsilva.it4you.inf.br/api/";
            api.Url = "ReportService/FileDownload?";
            api.Filtro1 = "filePath=\\6\\2023-12-12 10-51-56\\P_Ven_Cad_Vended144.pdf";
            api.Codigo = "";
            api.Filtro2 = "";
            api.Token = "r6r41ycaHHANFA2aciHRcyrvcWDdFJgz/JaRq5dP9+ucGqX2jpY5OcbPhQw25/Q5tKwwPgzEkPbrr0KB//2JIJd8NZrBQ8AR7znhWPuwmOiag5qhweNsLa16F+WYiw6qugOGnYoHfp0X6Abk09qLAEEDp+0MYlEruXXzanwTYcUAXjEJadYHk8urc17ligHgHaV3NRn9W1uJWkLQRKTIDugu7Sa4w/y0driX5lhw9c3XXO/aXhPn8TcGEjR+/FhiVF/BSiUTwgN8hTejiFTHTJywkdS/5k40KShC603MEZaZgJX32bpwMofDBxbF20AZp3nRa2ru5jFSANb10gK+V6mOimBQ9nPN+8Pxpm0eWAwzB8KKF9TyFNFHfe7auCPkNMv/1+xmCHQpwS+XIiXgCuE/pCL2Y1m8gggi/Xictlm/Mm73SoDxwBO5QZOHS3e3r4aG1XbfavSgR5NfPP79Uw==";

            //api.Base = "MARCATO_TESTE";
            api.Execute(null);


            string str = JsonConvert.SerializeObject(api.Result);
            dynamic obj = JsonConvert.DeserializeObject(str);

            Console.WriteLine(obj);

            Console.WriteLine(api.Message);


            //            var cars = obj.cars;
            //          var preco = cars[0].price;
            //        Console.WriteLine(cars);
            //  Console.WriteLine(preco);
        }




    }
}


