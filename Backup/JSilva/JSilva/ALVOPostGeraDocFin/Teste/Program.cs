using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using PostPedVenda2;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostGeraDocFin api = new PostGeraDocFin();
            api.Dominio = "https://teste-jsilva.it4you.inf.br/api/";
            api.Url = "DocFin/InserirAlterarDocFin";
            api.Base = "J_Silva_Teste";
            api.Json = @"{ 
              ""CodigoEmpresaFilial"": ""1.03"",
              ""CodigoClasseRecDesp"": ""4.1.8.01.000001"",
              ""CodigoCentroCtrl"": ""002.001.002"",
              ""Token"": ""yMIvlA4I7vbZIN+Gu0YlLWagtSm1uKe5eTtZY3Y6LaBT8Gfoq8i7VG/rouSEKdDpeH3HekDA/nHoe+7wXjMs2TqbFLW1mAXNnI0NkbvtnUWvxrG6gRIthXpUEG018+pD3QKtRxZ7MlrX87ZpE4euq5FnLJDyNYjcGW2NZTZsgnnrkeI1Se/LynBbLfAyKdtxVSkTYWvnPtJ/PrysLx0LubopFIKHrWhIbPgxlgqkc1vN8EpgfNC7KgWiS/iIU0KnwsOSIqvY93lA9A+Axu5Kn9V9gwY+abBnnlLfvG/5Ib3vk5OZjo6LA4VGOW+V6OOSX/mwgDolA+QsxhWm6AO+39UiYWU3A8dLTMUOpmA25+hMhSTbCbQvVjZBXNeV5LQTUS7BbaU7oA8Zw+3EV6Ww00/QjpwpZqyl1zxIOCXZrtogRs3Ttg7ktZnyBmYw9R7p6C6HI6wI8F9Si+zA+O1wa0jPDF80mD8y7LOGjbik/9eeZ8O/dKIKcGVmAudCgZjm""
      }";
            api.Execute(null);
        }
    }
}
