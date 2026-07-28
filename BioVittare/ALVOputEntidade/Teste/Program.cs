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
                         
            api.Dominio = "https://alvoerp.biovittare.com.br:2053/api/";
            //api.Token = "1mznsT0d1AS+9RPmkVzzZD0dzJhvTpzv41ZBWH1v+tkxb4coWWiWSSOBdb+Mh1+a8MvyUhzoR9QcDZ6kbppNUV49KOxy1q4fqLs2qFVsrEgP/v/Xhol3zzrWzeNXoNK30+KL9fMMNeCxuSl8lWi3gwBh39CT7+6Vy4GmxK+qvyyG3tvuJx3XLE5j1Eby7NKtxddD5KhIcEbiObfptbtrlkrQVyDV+IoFmTIIs9tIpiXXsY9AkZ76kxt59dyRqZrh5/ehgww20KyGLhfWJBy+iFuzZ30gGK9UUTG8lGvvu4XJ1P2fGwlpe9mXFD0CsxtnRKabQPmmG2FRWdGMnhCPZzDPio1E9QFyLp6ovmNP6eR1iVKKRpaUS8VDeD3FjmvxMXEic/sukJtUNX5hA6dFcclCyL/UskMMwN8H94D/lAhg7+ZZ6tE/Wsm88GpfE0mda587DW5Sficmjs/cTWygoY6w+uSI+wSvM/ArIMmoL+fD85MfkHbw6xdIAIqR7gjt";
            //1.01


            api.Token = "kg3+fU5lRf2j8WvtVBrt9Xq4m3GSi/54A/our8Isq9L4XRp2KV65CpVQVqmlBXxMmliDl6LNic4ol0bu4Ktf1OtOc2mGG8dQLuZ158dDgTf53hoQBc6Av4Uokecgsz4MOUzX/NYYPM1LYw1gXYlInzHUSy8OwZ5DWhxsvc1Io7HTsGBWrsalrJ5SG+Enj8Y1+69qQ5DlMHnMVX+J2vvXDuj7P9hSYtEvACPaXBtVEYe/ws5LStCPxOMigAXT2ZnDZ+/LUYhUJpWog8UFb8mJkqssM2Wm33dQvsm5WBIZxp24ApHjuoQamrDG0ssSePin9DcdX0oOTOvFoyN3pHYw43UO++ruv0Kp5ngsRvx/lRwqVZgNfsTbrmmnIEj+WVJPVRyuUrzgAAI2earEPKTOtgMmW6XNYBPmfIIXC/Z0BPpfvwwlLCudiFMKVkAz+2gnPJgp3hS/Gij/clPuSAZdmg==";//1.02

            api.Url = "Entidade/InserirAlterarEntidade";
            api.Option = "I";
            api.Base = "Alvo_ERP";
            api.JsonAdicionais = @"{
  ""CATEGORIA"": ""001"",
""VENDEDOR"": ""0000002"",
""EMAIL"": ""marcyavitoriaemcristo@gmail.com"",
""TELEFONE"": ""21999958393"",
""CIDADE"": ""00003388"",
""CONDICAOPAG"": ""0000003"",
""PEDMAGNTO"": ""100567031""
}";

            api.Json = @"{
    ""NAME"": ""Marcya Santana Montenegro de Souza"",
""STREET_NAME"": ""Rua Oswaldo Lussac"",
""STREET_NUMBER"": ""160"",
""COMMENT"": ""Bloco 04 A apto 103"",
""NEIGHBORHOOD"": ""Taquara"",
""ZIP_CODE"": ""22770640"",
""STATE_NAME"": ""Rio de Janeiro"",
""DOC_TYPE"": ""Física"",
""DOC_NUMBER"": ""90234995734"",
""CODIGOCIDADE"": ""00003388"",
""ENDFAT"": false
    //""ZIP_CODEFAT"": ""14060190"",
    //""STATE_NAMEFAT"": ""São Paulo"",
    //""CODIGOCIDADEFAT"": ""00001803"",
    //""STREET_NAMEFAT"": ""R. Rio Verde"",
    //""STREET_NUMBERFAT"": ""1064"",
    //""COMMENTFAT"": """",
    //""NEIGHBORHOODFAT"": ""Vila Albertina""
}";

            api.Execute(null);
    
            //Console.WriteLine(api.Result);

        }

    }
}


