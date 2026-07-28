using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostEntidade api = new PostEntidade();
                         
            api.Dominio = "https://alvoerp.biovittare.com.br:2083/api/";
            //api.Token = "1mznsT0d1AS+9RPmkVzzZD0dzJhvTpzv41ZBWH1v+tkxb4coWWiWSSOBdb+Mh1+a8MvyUhzoR9QcDZ6kbppNUV49KOxy1q4fqLs2qFVsrEgP/v/Xhol3zzrWzeNXoNK30+KL9fMMNeCxuSl8lWi3gwBh39CT7+6Vy4GmxK+qvyyG3tvuJx3XLE5j1Eby7NKtxddD5KhIcEbiObfptbtrlkrQVyDV+IoFmTIIs9tIpiXXsY9AkZ76kxt59dyRqZrh5/ehgww20KyGLhfWJBy+iFuzZ30gGK9UUTG8lGvvu4XJ1P2fGwlpe9mXFD0CsxtnRKabQPmmG2FRWdGMnhCPZzDPio1E9QFyLp6ovmNP6eR1iVKKRpaUS8VDeD3FjmvxMXEic/sukJtUNX5hA6dFcclCyL/UskMMwN8H94D/lAhg7+ZZ6tE/Wsm88GpfE0mda587DW5Sficmjs/cTWygoY6w+uSI+wSvM/ArIMmoL+fD85MfkHbw6xdIAIqR7gjt";
          //1.01


                api.Token ="otiH56/wGLZgIMb/huQZU78C48UtY+hkO2G/c9md4yK8UAKhQDcaqiupvPSB/jkWjDhZ1aQXNcHOmNLU/xclGLOPe+G+jXW4h/OwFlvZP0mAW1kskzG46C5cpjAzB0GkQcvkZQkLEU6ix96lnjCKn3o1p6wW5saX4MPz+KeXwlV65MFHB4diLjGnlUbk275yoGU3GVFclw+nXrpU1y6Tx7xS9XB9j0cQWLxKuvCZPyfudYicg7QcPiP0vjL4hinHS7SmCgrcxLFouIlpI2Pvig++Etf2Ud0LsAa+4j+A7z4EVYEKUJlVH1Prr8zqQOqeaPsRjOJIp3pSNf48HjWA8cvTr0pfmo+n4Qa3spSHZfoXKt/WPR5oJHamCPLF+CyHYvwbVKyRMCeH4AY7IUKXtuq8pyQvgeqxkoEVgTm2wDleRa6C65k3jjsscP1OA/pdP5ZmxsoW0pDRlbuc98pNSB900NtdAtTNHfeI+tC/9SphJIz5L/ZeQ8O8cRvqnZbi";
            //1.02

            api.Url = "Entidade/InserirAlterarEntidade";
            api.Option = "I";
            api.Base = "Alvo_ERP_Teste";
            api.JsonAdicionais = @"	  {
""CATEGORIA"": ""001"",
  ""VENDEDOR"": ""0000002"",
  ""EMAIL"": ""teste@it4you.inf.br"",
  ""TELEFONE"": ""11984789623"",
  ""CIDADE"": ""00009668"",
  ""CONDICAOPAG"": ""0000003"",
 ""PEDMAGNTO"":""100228417""
}";

            api.Json = @"{  
""NAME"": ""Marcelo Dornelas"",
    ""STREET_NAME"": ""R. dos Agostinianos"",
    ""STREET_NUMBER"": ""216C"",
    ""COMMENT"": ""216"",
    ""NEIGHBORHOOD"": ""Jd. Santa Catarina"",
    ""ZIP_CODE"": ""15080180"",
    ""STATE_NAME"": ""São Paulo"",
    ""DOC_TYPE"": ""Física"",
    ""DOC_NUMBER"": ""46387228816"",
    ""CODIGOCIDADE"": ""00009668"",
    ""ENDFAT"": false
}

";
            api.Execute(null);
    
            //Console.WriteLine(api.Result);

        }

    }
}


