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
            api.Url = "Produto/";
            api.Filtro1 = "RetrieveDataSetPage?filter=Codigo%20%3D%20'";
            api.Codigo = "01.010.00001";
            api.Filtro2 = "'%20&order=Nome&selectProperties=Codigo,Alternativo,Nome&pageSize=5000&pageIndex=1";
            api.Token = "hF6PvmX6X9XolasOz19/uPBNFb4x0someDhILV8AVXHQfpBhrB2SUlA6qG/K7A2niMFNWzGNqidnZb1Tb2DigPQkMquLipfI4XxpJzWKjgjLOHZ0kr3n8HdSzMlEHx6eQG7GRVnuwcJEhyiFajmJc7mJOdxoTqrx+7y5I4Pb1EIiR8rilMPoGXyC2qNv0qOif64ZNiHqFYRCV7QxmjDg34fak3Lsx5PWR+8M0wAtqNNwvv0xMio5epWbus3myE4CEN6R+wTt+nyshLYvhDRvAGB6o5oeUZdQ3UAQDb9WuJLe+N26AA0b0tNw8RdyVqIulaCSY3sZAL4gVnvU0HJhWZcAMjR9apvg8t0c1YbwTD2wUGRDEjRyfmXREnpaKhKBg+9A8FDwq5S+Wb9pDmCCjtCDLcjXcIg0j17gfO1RPda7FW9xBDDNZUiwVjKMwAoB39tldyZLlOm9bosZvC78IymJISbHwCkzVIwadeo+nmF2DY8wrd2VrbJigpQwTivWagWoYoK3ItTdQDjk1KLmkvPzUX/uTg7RVfCRoyxqbPYLtn/s6+FGCeuhvutYnq2K";
            //api.Base = "MARCATO_TESTE";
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


