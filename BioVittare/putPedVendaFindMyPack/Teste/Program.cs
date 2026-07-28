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
            putPedVendaFindMyPack api = new putPedVendaFindMyPack();

            api.Dominio = "https://publica.apifmp.com.br/";
            api.Url = "objetos";
            api.Token = "5fc743aa48957b0e7efda5646bb338ef";
            api.Key = "5fc743aa48957b0e7efda5646bb338ef";
            api.Base = "Alvo_ERP_Teste";

            api.JsonInfAdicionais = @"{
                ""ob_integracao"": ""IT4You Alvo ERP"",
  ""ob_transportadora_tag"": ""TOTAL_EXPRESS"",
  ""ob_codigo_rastreio"": ""TOTAL_00003"",
  ""ob_cep"": ""15010080"",
  ""ob_cep_destino"": ""15133300"",
  ""ob_destinatario"": ""Alessandra Vieira"",
  ""ob_destinatario_endereco"": ""Etore Zanin"",
  ""ob_destinatario_numero"": ""2762"",
  ""ob_destinatario_complemento"": """",
  ""ob_destinatario_bairro"": ""Portal da Cidade Amiga"",
  ""ob_destinatario_cidade"": ""MIRASSOL"",
  ""ob_destinatario_estado"": ""SP"",
  ""ob_destinatario_email"": ""Alessacristal@gmail.com"",
  ""ob_destinatario_telefone"": ""11985771148"",
  ""ob_notafiscal_numero"": ""0000000002"",
  ""ob_notafiscal_serie"": ""101"",
  ""ob_notafiscal_id"": ""99999999999999999999999999""
}";



            api.Execute(null);
            ///Console.WriteLine(api.Result);
           // Console.WriteLine(api.Message);
        }

    }
}








