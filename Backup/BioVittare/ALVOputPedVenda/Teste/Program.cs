using beew4y.BPA.Task;
using Newtonsoft.Json;
using PatchProduto;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostPedVenda api = new PostPedVenda();

            api.Dominio = "https://alvoerp.biovittare.com.br:2083/api/";
            api.Url = "PedVenda/InserirAlterarPedido";
            api.Token = "1mznsT0d1AS+9RPmkVzzZD0dzJhvTpzv41ZBWH1v+tkxb4coWWiWSSOBdb+Mh1+a8MvyUhzoR9QcDZ6kbppNUV49KOxy1q4fqLs2qFVsrEgP/v/Xhol3zzrWzeNXoNK30+KL9fMMNeCxuSl8lWi3gwBh39CT7+6Vy4GmxK+qvyyG3tvuJx3XLE5j1Eby7NKtxddD5KhIcEbiObfptbtrlkrQVyDV+IoFmTIIs9tIpiXXsY9AkZ76kxt59dyRqZrh5/ehgww20KyGLhfWJBy+iFuzZ30gGK9UUTG8lGvvu4XJ1P2fGwlpe9mXFD0CsxtnRKabQPmmG2FRWdGMnhCPZzDPio1E9QFyLp6ovmNP6eR1iVKKRpaUS8VDeD3FjmvxMXEic/sukJtUNX5hA6dFcclCyL/UskMMwN8H94D/lAhg7+ZZ6tE/Wsm88GpfE0mda587DW5Sficmjs/cTWygoY6w+uSI+wSvM/ArIMmoL+fD85MfkHbw6xdIAIqR7gjt";
            api.Base = "Alvo_ERP_Teste";

            api.JsonInfAdicionais = @"{
              

""CODIGOENTIDADE"": ""0000074"",
  ""CODIGO_GERAL"": ""7788552211"",
  ""TIPOPJPF"": ""Física"",
  ""EMPRESAPROCESSO"": ""JB"",
  ""ENDFAT"":""False"", 
  ""DATA"":""2024-11-13 07:00:00"",
""DESCENTREGA"":""Descrição entrega"",
""METPAGAMENTO"":""Forma de pagamento "",
""FRETE"":""0.0000"",
""NOMESHOP"":""Nome para Entrega"",
""VALOR_TOTAL  "":""360.2200"",
""TOTAL_DESCONTO"":""-19.2000"",
""CUPOM"":""-4.6200"",
 ""DOMINIO"": ""https://admec.biovittare.com.br/api/"",
 ""CONSUMERKEY"": ""544f68a7d2b638a7b3f4e0a96d128e06"",
 ""CONSUMERSECRET"": ""dbcbb12941dd479fd27b5870842c6215"",
 ""ACCESSTOKEN"": ""63e4259e8c9f550909fe1baead75e56a"",
 ""TOKENSECRET"": ""2a114d57531a0401b6a6628d45c08244"",

  ""order_items"": [
    {
        ""item_id"": ""503284"",
        ""sku"": ""1853"",
        ""name"": ""Okralin 600mg 30 Doses"",
        ""qty_ordered"": ""2.0000"",
        ""price"": ""109.0700"",
        ""base_price"": ""109.0700"",
        ""original_price"": ""109.0740"",
        ""base_original_price"": ""109.0740"",
        ""tax_percent"": ""0.0000"",
        ""discount_amount"": ""10.9100"",
        ""base_discount_amount"": ""0.0000"",
        ""row_total"": ""218.1400"",
        ""base_price_incl_tax"": ""109.0700"",
        ""row_total_incl_tax"": ""218.1400"",
        ""base_row_total_incl_tax"": ""218.1400""
    },
    {
        ""item_id"": ""503285"",
        ""sku"": ""1854"",
        ""name"": ""Okralin Turbinado 120 Cápsulas"",
        ""qty_ordered"": ""1.0000"",
        ""price"": ""165.9000"",
        ""base_price"": ""165.9000"",
        ""original_price"": ""165.9000"",
        ""base_original_price"": ""165.9000"",
        ""tax_percent"": ""0.0000"",
        ""discount_amount"": ""8.2900"",
        ""base_discount_amount"": ""0.0000"",
        ""row_total"": ""165.9000"",
        ""base_price_incl_tax"": ""165.9000"",
        ""row_total_incl_tax"": ""165.9000"",
        ""base_row_total_incl_tax"": ""165.9000""
    }
]
}";




//            api.JsonInfAdicionais = @"{
//  ""DOMINIOSOC"": ""https://ws1.soc.com.br/WebSoc/exportadados?parametro="",
//  ""URLEMPRESA"": ""{%27empresa%27:%27"",
//  ""CODEMPRESA"": ""536539"",
//  ""URLCODIGO"": ""%27,%27codigo%27:%27"",
//  ""CODIGOREL"": ""140862"",
//  ""URLCHAVE"": ""%27,%27chave%27:%27"",
//  ""CODIGOCHAVE"": ""7a337775d0fb61adc0b8"",
//  ""SAIDA"": ""%27,%27tipoSaida%27:%27json%27,%27"",
//  ""FILTRO"": ""datainicio%27:%2726/10/2023%27,%27datafim%27:%2726/10/2023%27}"",
//  ""TIPOEXAME"": ""CONTRATO"",
//  ""CODIGOENTIDADE"": ""0000003"",
//  ""CODCAEPF"": """"
//}";
//            api.Json = @"{
//  ""CODIGO_GERAL"": ""742518_1_26102023"",
//  ""CODIGO_EMPRESA"": ""742518"",
//  ""EMPRESA"": ""CASA DOS BATENTES DE MARILIA EIRELI"",
//  ""CODIGO_UNIDADE"": ""1"",
//  ""UNIDADE"": ""CASA DOS BATENTES DE MARILIA EIRELI"",
//  ""EXAMES"": [
//    {
//      ""CODIGO_FUNCIONARIO"": ""41"",
//      ""FUNCIONARIO"": ""ELIAS INACIO"",
//      ""TIPOEXAME"": ""per"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""51.01.004-6"",
//      ""EXAME"": ""Audiometria tonal ocupacional"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""41"",
//      ""FUNCIONARIO"": ""ELIAS INACIO"",
//      ""TIPOEXAME"": ""per"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""CLINICO"",
//      ""EXAME"": ""Avaliação Clínica Ocupacional (Anamnese e Exame físico)"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""41"",
//      ""FUNCIONARIO"": ""ELIAS INACIO"",
//      ""TIPOEXAME"": ""per"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""50.01.001-8"",
//      ""EXAME"": ""Avaliação da acuidade visual"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""30"",
//      ""FUNCIONARIO"": ""JAILSON FABRICIO DE LIMA"",
//      ""TIPOEXAME"": ""mud"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""51.01.004-6"",
//      ""EXAME"": ""Audiometria tonal ocupacional"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""30"",
//      ""FUNCIONARIO"": ""JAILSON FABRICIO DE LIMA"",
//      ""TIPOEXAME"": ""mud"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""CLINICO"",
//      ""EXAME"": ""Avaliação Clínica Ocupacional (Anamnese e Exame físico)"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""30"",
//      ""FUNCIONARIO"": ""JAILSON FABRICIO DE LIMA"",
//      ""TIPOEXAME"": ""mud"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""50.01.001-8"",
//      ""EXAME"": ""Avaliação da acuidade visual"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""5"",
//      ""FUNCIONARIO"": ""EMANUEL DIOGO NASCIMENTO"",
//      ""TIPOEXAME"": ""per"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""51.01.004-6"",
//      ""EXAME"": ""Audiometria tonal ocupacional"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""5"",
//      ""FUNCIONARIO"": ""EMANUEL DIOGO NASCIMENTO"",
//      ""TIPOEXAME"": ""per"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""CLINICO"",
//      ""EXAME"": ""Avaliação Clínica Ocupacional (Anamnese e Exame físico)"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    },
//    {
//      ""CODIGO_FUNCIONARIO"": ""5"",
//      ""FUNCIONARIO"": ""EMANUEL DIOGO NASCIMENTO"",
//      ""TIPOEXAME"": ""per"",
//      ""DATA_FICHA"": ""26/10/2023"",
//      ""CODIGO_EXAME"": ""50.01.001-8"",
//      ""EXAME"": ""Avaliação da acuidade visual"",
//      ""DATA_RESULTADO"": ""26/10/2023"",
//      ""CODIGO_PRESTADOR"": ""1"",
//      ""PRESTADOR"": ""VÉRTICE"",
//      ""VALOR_PAGAR"": null,
//      ""VALOR_COBRAR"": ""0.00"",
//      ""DATA_CONTAGEM"": ""25/10/2023"",
//      ""ORIGEM_VALOR"": ""(EUP) Tabela Preço Exame - CASA DOS BATENTES DE MARILIA EIRELI (Valor a Cobrar e Pagar)""
//    }
//  ]
//}";
            api.Execute(null);
            ///Console.WriteLine(api.Result);
           // Console.WriteLine(api.Message);
        }

    }
}








