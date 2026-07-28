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
            ALVOgetPedVendaFilter api = new ALVOgetPedVendaFilter();
            //0001.0001.0004'%2C'0001.0001.0004')&order=Nome&selectProperties=Nome%2CCodigoCentroCtrl%2CCodigoUsuario&pageSize=100&pageIndex=1
            api.Dominio = "https://teste-jsilva.it4you.inf.br/api/";

            //            api.Url = "PedVenda/RetrieveDataSetPage?pageSize=1000&pageIndex=1&order=Numero&selectProperties=CodigoEmpresaFilial,Numero,NumeroPedidoEntidade,CodigoStatPedVenda,CodigoTipoVenda";
            api.Url = "Produto/";
            //api.Filtro1 = "&filter=DataPedido%3E%3D'";
            api.Filtro1 = "RetrieveDataSetPage?filter=Codigo%20%3D%20'";
//            api.NumPedido = DateTime.Now.Date.AddDays(-3).ToString("yyyy-MM-dd") + "'";
            api.NumPedido = "01.010.00001";
            api.Filtro2 = "'%20&order=Nome&selectProperties=Codigo,Alternativo,Nome&pageSize=5000&pageIndex=1"; 
            api.Token = "hF6PvmX6X9XolasOz19/uPBNFb4x0someDhILV8AVXHQfpBhrB2SUlA6qG/K7A2niMFNWzGNqidnZb1Tb2DigPQkMquLipfI4XxpJzWKjgjLOHZ0kr3n8HdSzMlEHx6eQG7GRVnuwcJEhyiFajmJc7mJOdxoTqrx+7y5I4Pb1EIiR8rilMPoGXyC2qNv0qOif64ZNiHqFYRCV7QxmjDg34fak3Lsx5PWR+8M0wAtqNNwvv0xMio5epWbus3myE4CEN6R+wTt+nyshLYvhDRvAGB6o5oeUZdQ3UAQDb9WuJLe+N26AA0b0tNw8RdyVqIulaCSY3sZAL4gVnvU0HJhWZcAMjR9apvg8t0c1YbwTD2wUGRDEjRyfmXREnpaKhKBg+9A8FDwq5S+Wb9pDmCCjtCDLcjXcIg0j17gfO1RPda7FW9xBDDNZUiwVjKMwAoB39tldyZLlOm9bosZvC78IymJISbHwCkzVIwadeo+nmF2DY8wrd2VrbJigpQwTivWagWoYoK3ItTdQDjk1KLmkvPzUX/uTg7RVfCRoyxqbPYLtn/s6+FGCeuhvutYnq2K";
                //api.Base = "MARCATO_TESTE";
            api.Projeto = "";
            api.Execute(null);

            string str = JsonConvert.SerializeObject(api.Result);
            dynamic obj = JsonConvert.DeserializeObject(str);

            Console.WriteLine(obj);

            Console.WriteLine(api.Message);
        }




    }
}


