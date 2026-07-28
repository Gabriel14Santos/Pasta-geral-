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
            PushPedTotalExpressCorreios api = new PushPedTotalExpressCorreios();
            //Total = T  CORREIO = C 
            string TipoEx = "C";
           
            if (TipoEx == "T")
            {
                api.Dominio = "https://apis-qa.totalexpress.com.br/ics-edi-lv/v1/coleta/smartLabel/registrar";
                api.Usuario = "biovittare-api"; //usuTotalExpress
                api.Key = "n4ReTB=Pw*YW";//Senha TotalExpress
                api.Base = "Alvo_ERP_Teste";
                api.Tipo = "TotalExpress";

                api.JsonInfAdicionais = @"{
                      ""remetenteId"": 17291,
                      ""cnpj"": ""00551478000100"",
                      ""encomendas"": [
                        {
                          ""servicoTipo"": 1,
                          ""entregaTipo"": 0,
                          ""peso"": 0.00,
                          ""volumes"": 1,
                          ""condFrete"": ""CIF"",
                          ""pedido"": ""1.01_0002382"",
                          ""clienteCodigo"": """",
                          ""natureza"": ""abc"",
                          ""volumesTipo"": ""CX"",
                          ""icmsIsencao"": 0,
                          ""coletasInfo"": null,
                          ""destinatario"": {
                            ""nome"": ""Leontil Lucania"",
                            ""cpfCnpj"": ""31614772860"",
                            ""ie"": """",
                            ""endereco"": {
                              ""logradouro"": ""Av. Philadelpho Manoel Gouveia Netto"",
                              ""numero"": ""2505"",
                              ""complemento"": """",
                              ""pontoReferencia"": """",
                              ""bairro"": ""Vila Anchieta"",
                              ""cidade"": ""S JOSÉ R PRETO"",
                              ""estado"": ""SP"",
                              ""pais"": ""Brasil"",
                              ""cep"": 15050006
                            },
                            ""email"": ""Auto-rio@hotmail.com"",
                            ""telefone1"": 17991360898,
                            ""telefone2"": 0,
                            ""telefone3"": 0
                          },
                          ""docFiscal"": {
                            ""nfe"": [
                              {
                                ""nfeNumero"": 999,
                                ""nfeSerie"": 88,
                                ""nfeData"": ""2025-01-07T00:00:00"",
                                ""nfeValTotal"": 140.90,
                                ""nfeValProd"": 140.90,
                                ""nfeCfop"": 5949,
                                ""nfeChave"": ""35250100551478000100550010000000011234567829""
                              }
                            ]
                          }
                        }
                      ]
                    }
                ";
            }
            else
            {
                api.Dominio = "https://apihom.correios.com.br/prepostagem/v1/prepostagens";
                api.Usuario = "Correios"; //usuTotalExpress
                api.Key = "eyJhbGciOiJSUzI1NiJ9.eyJpYXQiOjE3NDExNzU5NjUsImlzcyI6InRva2VuLXNlcnZpY2UiLCJleHAiOjE3NDEyNjIzNjUsImp0aSI6IjY2OGFjM2U3LTg0ODAtNGMyMC1iYmFlLTU2MWY5Y2JlNmExOSIsImFtYmllbnRlIjoiSE9NT0xPR0FDQU8iLCJwZmwiOiJQSiIsImlwIjoiMTg3Ljk0LjM5LjIxMiwgMTkyLjE2OC4xLjgiLCJjYXQiOiJPdTAiLCJjYXJ0YW8tcG9zdGFnZW0iOnsiY29udHJhdG8iOiI5OTEyNDkxNzAxIiwibnVtZXJvIjoiMDA3NTUzODg0OSIsImRyIjo3NCwiYXBpcyI6W3siYXBpIjozNH0seyJhcGkiOjM1fSx7ImFwaSI6MzZ9LHsiYXBpIjozN30seyJhcGkiOjQxfSx7ImFwaSI6NzZ9LHsiYXBpIjo3OH0seyJhcGkiOjgwfSx7ImFwaSI6ODN9LHsiYXBpIjo4NywiZ3J1cG9zIjpbeyJjbyI6IjMiLCJ1cmxzIjpbIio7LioiXX1dfSx7ImFwaSI6OTN9LHsiYXBpIjo1NjZ9LHsiYXBpIjo1ODZ9LHsiYXBpIjo1ODd9LHsiYXBpIjo2MjF9LHsiYXBpIjo2MjN9XX0sImlkIjoiMDA1NTE0NzgwMDAxMDAiLCJjbnBqIjoiMDA1NTE0NzgwMDAxMDAifQ.Wybp8kHwCdZt-Ge43Ia-8U2S_K3S1k-aQnZmG5xfqSWh9og8If3ja2z8XZ2BlqXUMEKYSjk0qq0Uf23PX6wYiBaQquhQls4BR9KlvokIjGSxLwoZ2h8BM_D2wY2Dbjfqyuw5vHb3OxnWXqkANVfeAEa-iYmD2a6oSKSPRNqTBXmZ0x7sAHSaT0gw6lTmmLl51iyH4WE9Fm-9_EyYfTExqNMA5iziXAYZpKuzacTJzytGGZSeRkN71czwztMBj6bEDKtupPYcU7EESEdWn0u3ciPHponXQ8YCbR5LqjzuNxB9tyAvRt-cwfXeh5S3O-hOwcdvYOKqA6ay2HYhYnMUaQ";
                api.Base = "Alvo_ERP_Teste";
                api.Tipo = "Correios";
                api.JsonInfAdicionais = @"{
  ""Modelo"": ""REC"",
  ""EmpresaFil"": ""1.01"",
  ""Serie"": ""101"",
  ""idCorreios"": """",
  ""remetente"": {
    ""nome"": ""P. H. C. RIO PRETO LTDA – BIOVITTARE"",
    ""dddTelefone"": ""17"",
    ""telefone"": ""32334648"",
    ""dddCelular"": """",
    ""celular"": """",
    ""email"": ""marcospaulov@yahoo.com.br"",
    ""cpfCnpj"": ""00551478000100"",
    ""documentoEstrangeiro"": """",
    ""obs"": """",
    ""endereco"": {
      ""cep"": ""15010080"",
      ""logradouro"": ""Delegado Pinto de Toledo"",
      ""numero"": ""3358"",
      ""complemento"": """",
      ""bairro"": ""Centro"",
      ""cidade"": ""S JOSÉ R PRETO"",
      ""uf"": ""SP""
    }
  },
  ""destinatario"": {
    ""nome"": ""Cristina Michels"",
    ""dddTelefone"": """",
    ""ddiTelefone"": """",
    ""telefone"": """",
    ""dddCelular"": ""48"",
    ""ddiCelular"": ""55"",
    ""celular"": ""988420004"",
    ""email"": ""krismichels@gmail.com"",
    ""cpfCnpj"": ""02853030903"",
    ""documentoEstrangeiro"": """",
    ""obs"": ""Observação do destinatário"",
    ""endereco"": {
      ""cep"": ""88117260"",
      ""logradouro"": ""R. Adão Schmidt"",
      ""numero"": ""205"",
      ""complemento"": ""Apto 204"",
      ""bairro"": ""Barreiros"",
      ""cidade"": ""S JOSÉ"",
      ""uf"": ""SC""
    }
  },
  ""codigoServico"": ""03220"",
  ""precoServico"": 0,
  ""precoPrePostagem"": 0,
  ""numeroNotaFiscal"": ""0000000040"",
  ""numeroCartaoPostagem"": ""00075538849"",
  ""chaveNFe"": ""99999999999999999999999999999999999999999999"",
  ""listaServicoAdicional"": [],
  ""itensDeclaracaoConteudo"": [
    {
      ""conteudo"": ""2573"",
      ""quantidade"": ""3"",
      ""valor"": ""371.92""
    }
  ],
  ""pesoInformado"": ""100"",
  ""codigoFormatoObjetoInformado"": ""2"",
  ""alturaInformada"": ""2"",
  ""larguraInformada"": ""11"",
  ""comprimentoInformado"": ""16"",
  ""diametroInformado"": ""0"",
  ""cienteObjetoNaoProibido"": ""1"",
  ""solicitarColeta"": ""S"",
  ""dataPrevistaPostagem"": ""11/03/2025"",
  ""observacao"": null,
  ""modalidadePagamento"": 2,
  ""logisticaReversa"": ""N"",
  ""dataValidadeLogReversa"": null
}";


                api.Execute(null);
            }
        }
    }
}





