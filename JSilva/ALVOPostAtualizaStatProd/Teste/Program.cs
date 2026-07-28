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
            PostAtualizaStatProd api = new PostAtualizaStatProd();

            api.Token = "7GERbQV42EusPURLSkm20PgGtm6QBsZ5Z/GRB5X9392egEJOqSa1x62j4ovUmXlW8Jv39uc70WugL1HCYOGgRF3cU04+mL5ZOor9ECHQZv/9HCiRLapwgO0OgbfauWb67rVrxNNOpaYtg9bJQ2QOKS/Ht4o/3fS9K2w8NdSUbrMRY+4nvPQ9T0ERwWdAO5uRjlFgsYyafaTREfUTBKNrJYt+g/AYxZV/wA+i4SJ30ihXRz2C5MtcdnJoCMjNiDKxxeG2+cUVVRuNZ6tdJFjZWekbjf4kLBGeyDVgqezbFmD0KnuqjDHCfMXrk0gLGMd+2wqbeUCaEXY7Bm+vblcmpy1BCqnVAJSgEB3dI1Tz9Xn3kPLqxLPpORZ2a0eYYVZSeQZmABcAPH3SS7siiyt3ChjX0wFC//rim75Laq4xdd6S55tQBppevVSBi6pOl5HMfG1idEhJqAxpmrh7TrNr0InhZNEjwcuNVhYNmjH+eqTyJIC+ORuyCVwq/ZChfbWp";
            api.URL = "https://teste-jsilva.it4you.inf.br/api";

            api.Base = "J_Silva_Teste";
            api.BuscaGrupo = "Sim";
            api.JsonDados = @"{
                  ""Codigo"": ""01.005.00008"",
                  ""Nivel"": ""01.005"",
                 ""Status"": ""Ativado""
                 //   ""Status"": ""Desativado""
               }";

            api.Execute(null);
          
        }
    }
}


