using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostCEP api = new PostCEP();
            api.Dominio = "https://alvoerp.biovittare.com.br:2083/api/";
            api.Token = "1mznsT0d1AS+9RPmkVzzZD0dzJhvTpzv41ZBWH1v+tkxb4coWWiWSSOBdb+Mh1+a8MvyUhzoR9QcDZ6kbppNUV49KOxy1q4fqLs2qFVsrEgP/v/Xhol3zzrWzeNXoNK30+KL9fMMNeCxuSl8lWi3gwBh39CT7+6Vy4GmxK+qvyyG3tvuJx3XLE5j1Eby7NKtxddD5KhIcEbiObfptbtrlkrQVyDV+IoFmTIIs9tIpiXXsY9AkZ76kxt59dyRqZrh5/ehgww20KyGLhfWJBy+iFuzZ30gGK9UUTG8lGvvu4XJ1P2fGwlpe9mXFD0CsxtnRKabQPmmG2FRWdGMnhCPZzDPio1E9QFyLp6ovmNP6eR1iVKKRpaUS8VDeD3FjmvxMXEic/sukJtUNX5hA6dFcclCyL/UskMMwN8H94D/lAhg7+ZZ6tE/Wsm88GpfE0mda587DW5Sficmjs/cTWygoY6w+uSI+wSvM/ArIMmoL+fD85MfkHbw6xdIAIqR7gjt"; 
            api.Url = "Cep/SavePartial?action=Insert";
            api.CodigoCidade = "00003480";
            api.Base = "Alvo_ERP_Teste";
            api.Json = @"{
    ""cep"": ""34007-103"",
    ""logradouro"": ""Rua Monserate"",
    ""complemento"": """",
    ""bairro"": ""Vila Castela"",
    ""localidade"": ""Nova Lima"",
    ""uf"": ""MG"",
    ""ibge"": ""3144805"",
    ""gia"": """",
    ""ddd"": ""31"",
    ""siafi"": ""4895"",
""PedMagento"":""789456123""
}";
            api.Execute(null);
    
            //Console.WriteLine(api.Result);

        }

    }
}


