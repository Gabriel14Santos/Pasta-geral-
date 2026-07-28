using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using PostPedVenda2;
using Newtonsoft.Json.Serialization;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Collections;
using System.Globalization;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO postAlterarCTAjusteAgencia")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO postAlterarCTAjusteAgencia")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO postAlterarCTAjusteAgencia")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postAlterarCTAjusteAgencia")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postAlterarCTAjusteAgencia")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postAlterarCTAjusteAgencia")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class postAlterarCTAjusteAgencia : IStepTask
    {

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Token { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Url { get; set; }

        [Input(PropertyType.String, "JsonDados")]
        [Translate(Idiom.English, "JsonDados")]
        [Translate(Idiom.Portuguese, "JsonDados")]
        [Translate(Idiom.Spanish, "JsonDados")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string JsonDados { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("J_Silva", "J_Silva", "J_Silva", "J_Silva")]
        [Options("J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }

        #region Outputs

        [Output(PropertyType.Object, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Resultado")]
        [Translate(Idiom.Spanish, "Resultado")]
        public object Result { get; set; }

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;

        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;
        #endregion

        public void Execute(dynamic bo)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };

            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    client.Timeout = TimeSpan.FromMinutes(5);
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);

                    var Dados = JsonConvert.DeserializeObject<JsonItens>(JsonDados);
                    ClassAlvo classAlvo = new ClassAlvo();
                    double percentualCom = 0;
                  

                    // Conexão com o banco de dados para validar o percentual de comissão
                    Conexao conexao = new Conexao(Base);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = "SELECT PercentualComissao = CASE WHEN COUNT(VO.VendOrcPercPartVenda) > 0 THEN ISNULL(MAX(VO.VendOrcPercPartVenda), 0) ELSE 0 END "
                                    + " FROM CONTRATO C "
                                    + " INNER JOIN ITEM_CONTRATO I ON C.ContratoNum = I.ContratoNum "
                                    + " INNER JOIN VEND_ORC VO ON VO.ORCNUM = I.OrcNum "
                                    + " INNER JOIN U_VEND_ORC UVO ON VO.ORCNUM = UVO.ORCNUM "
                                    + " INNER JOIN VENDEDOR V ON VO.VENDCOD = V.VENDCOD "
                                    + " WHERE I.PEDVENDANUM = @Pedido "
                                    + " AND I.EMPCOD = @EmpCod "
                                    + " AND V.VENDCLASSECOD = '0000006' " // Classe da AGENCIA 
                                    + " AND UVO.USERDESCONTO_VALOR_AGENCIA = 'Sim';"; // Define se abate o valor

                    cmd.Parameters.Add("@Pedido", SqlDbType.VarChar).Value = Dados.Numero;
                    cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar).Value = Dados.CodigoEmpresaFilial.ToString();

                    SqlDataReader retorno = cmd.ExecuteReader();

                    // Caso haja retorno no SELECT
                    if (retorno.Read())
                    {
                        percentualCom = Convert.ToDouble(retorno["PercentualComissao"]);
                     
                    }
                    retorno.Close();
                    conexao.desconectar();

                    if (percentualCom > 0)
                    {
                        // Cria a lista de itens a partir dos dados existentes
                        var listaItens = Dados.Itens.Select(dado => new Itens
                        {
                            Operacao = "A",
                            Sequencia = dado.Sequencia,
                            CodigoProduto = dado.CodigoProduto,
                            CodigoUnidadeMedida = dado.CodigoUnidadeMedida,
                            PosicaoUnidadeMedida = dado.PosicaoUnidadeMedida,
                            Quantidade = dado.Quantidade,
                            ValorUnitario = dado.ValorUnitario * (percentualCom / 100),
                        }).ToList();

                        // Inicia a atribuição a class Alvo
                        classAlvo.CodigoEmpresaFilial = Dados.CodigoEmpresaFilial;
                        classAlvo.Numero = Dados.Numero;
                        classAlvo.CodigoEntidade = Dados.CodigoEntidade;
                        classAlvo.CodigoTipoContrato = Dados.CodigoTipoContrato;
                        classAlvo.Itens = listaItens;

                        
                    }
                    conexao.desconectar();

                    var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        });

                        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                        var result = client.PostAsync(Url, stringContent).Result;
                        var content = result.Content.ReadAsStringAsync().Result;

                        Result = result;
                        dynamic testex = JsonConvert.DeserializeObject(content);
                        Success = false;
                        TemRegistro = true;
                        Message = testex?.FriendlyInnerExceptionMessage ?? testex?.Message;

                        if (string.IsNullOrEmpty(Message))
                        {
                            Success = true;
                            TemRegistro = false;
                        }
                    
                    else
                    {
                        Success = true;
                        TemRegistro = false;
                    }
                }
            }

            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }

    }
}
