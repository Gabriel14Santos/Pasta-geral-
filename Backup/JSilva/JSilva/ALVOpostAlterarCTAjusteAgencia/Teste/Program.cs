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
            postAlterarCTAjusteAgencia api = new postAlterarCTAjusteAgencia();

            //Base Oficinal Emproesw 
            //api.Token = "wxM7OCax7jReO3YkH4n7U8byz6wozwWRG/IF38SpAMZUzrIJPgwaxvEzyBtU35v0XswfngxoPja+Ac34MuRn3XjFm0Iamvh9WxkDuUsrdn7k5GI0Nw1EUlxm8eIB4lhtbsd1QuH9FfI52MIkayZX5sgWEyxD77aGMS+OpzMWLwn7Hr1WpkFsE4zbKdb7cAMGeONwbRt41Wr6HjAsQy0Fu2nECwuOg2gi+4MO+WvnuoQq3jm7etii+UUgt63PrBPT9Pf3grL8weQZEFtmlgiOw4HYNWRjctr8IZDnNJlsi1VZXK7mwvLV8qiP65jOloiMzG/8byQoVqGcpZyLYzZGsSZ1bTn7A6xS9eLXcVe+DchryT1Cbu5Rc27Tpe/j3BTej2AvtHBPEWAlNs6eapC+0aQlAjvJuwkTrNA5Ds8+negsldlL5KIVTOcUFs+I4MEw7pvgPYXfAG6We6/gaLjlaA==";
            //Base Emproex Teste
            api.Token = "7GERbQV42EusPURLSkm20PgGtm6QBsZ5Z/GRB5X9392egEJOqSa1x62j4ovUmXlW8Jv39uc70WugL1HCYOGgRF3cU04+mL5ZOor9ECHQZv/9HCiRLapwgO0OgbfauWb67rVrxNNOpaYtg9bJQ2QOKS/Ht4o/3fS9K2w8NdSUbrMRY+4nvPQ9T0ERwWdAO5uRjlFgsYyafaTREfUTBKNrJYt+g/AYxZV/wA+i4SJ30ihXRz2C5MtcdnJoCMjNiDKxxeG2+cUVVRuNZ6tdJFjZWekbjf4kLBGeyDVgqezbFmD0KnuqjDHCfMXrk0gLGMd+2wqbeUCaEXY7Bm+vblcmpy1BCqnVAJSgEB3dI1Tz9Xn3kPLqxLPpORZ2a0eYYVZSeQZmABcAPH3SS7siiyt3ChjX0wFC//rim75Laq4xdd6S55tQBppevVSBi6pOl5HMfG1idEhJqAxpmrh7TrNr0InhZNEjwcuNVhYNmjH+eqTyJIC+ORuyCVwq/ZChfbWp";
            //api.Token = "r6r41ycaHHANFA2aciHRcyrvcWDdFJgz/JaRq5dP9+ucGqX2jpY5OcbPhQw25/Q5tKwwPgzEkPbrr0KB//2JIJd8NZrBQ8AR7znhWPuwmOiag5qhweNsLa16F+WYiw6qugOGnYoHfp0X6Abk09qLAEEDp+0MYlEruXXzanwTYcUAXjEJadYHk8urc17ligHgHaV3NRn9W1uJWkLQRKTIDugu7Sa4w/y0driX5lhw9c3XXO/aXhPn8TcGEjR+/FhiVF/BSiUTwgN8hTejiFTHTJywkdS/5k40KShC603MEZaZgJX32bpwMofDBxbF20AZp3nRa2ru5jFSANb10gK+V6mOimBQ9nPN+8Pxpm0eWAwzB8KKF9TyFNFHfe7auCPkNMv/1+xmCHQpwS+XIiXgCuE/pCL2Y1m8gggi/Xictlm/Mm73SoDxwBO5QZOHS3e3r4aG1XbfavSgR5NfPP79Uw==";
            //api.Token = "J8UxLN17pUyAPF8QEuafeaMY7zG8CgpBP8qPaaqzJM04RCv5RfmwoKuIoQHuHTOiEQBQtt0HFDWZ3akxpRgkRM5yPDftMC3blcFbdP9BbCPihG11wvY3dV1Ud5RWpU4AL+zm4eBjelyCrHTGFJIjrkRQOmE9oSKx9NCrcu/Gnq7LvxpgikLYb84FX1Aca653WHLClXGhbDz2iVlOgjpPRSfz1dSOtP+Wi99yJJh9ED9hsEHNIMffq9rgDMgZTt3u7bG/cN2Ot28ZXHTzoD+Wt4BJRAkgKNSiijQOlTydAu4DFHAGpRv94H+iygBYmbQNlbqUXqY9cyLc4dopHhLryll0ta4QQLHgf+vA1/31bo7z5DBMEC251/zYCMdm2jnxkJin/x3A4o9+k37EQ1vi7xPpvNtFSi6TExTgUal7jlC/XPvi2Gs0gT4tDvydC1eRphYARlpf44ITVDi0Lngf/a/+/stPx74V1MXiGvvs944=";
            // Base test]
            api.Url = "https://teste-jsilva.it4you.inf.br/api/Contrato/InserirAlterarContrato";
            //api.Url = "https://jsilva.it4you.inf.br/api/PedVenda/InserirAlterarPedido";
            //api.Base = "J_Silva";
            api.Base = "J_Silva_Teste";
            api.JsonDados = @"{

   ""CodigoEmpresaFilial"": ""1.01"",
  ""Numero"": ""000000146"",
  ""CodigoEntidade"": ""0000023"",
  ""CodigoTipoContrato"": ""001"",
  ""Itens"": [
    {
      ""Sequencia"": 1,
      ""CodigoProduto"": ""01.009.00002"",
      ""CodigoUnidadeMedida"": ""UNID"",
      ""PosicaoUnidadeMedida"": 1,
      ""Quantidade"": 1.0,
      ""ValorUnitario"": 2500.0
    },
    {
      ""Sequencia"": 2,
      ""CodigoProduto"": ""01.009.00003"",
      ""CodigoUnidadeMedida"": ""UNID"",
      ""PosicaoUnidadeMedida"": 1,
      ""Quantidade"": 1.0,
      ""ValorUnitario"": 2500.0
    },
    {
      ""Sequencia"": 3,
      ""CodigoProduto"": ""01.011.00001"",
      ""CodigoUnidadeMedida"": ""Mes"",
      ""PosicaoUnidadeMedida"": 2,
      ""Quantidade"": 1.0,
      ""ValorUnitario"": 3000.0
    }
  ]
}";

            api.Execute(null);
        }
    }
}


