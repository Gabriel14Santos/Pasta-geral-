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
    [Description(Idiom.English, "Inserting api ALVO postInserirAlterarContrato")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO postInserirAlterarContrato")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO postInserirAlterarContrato")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postInserirAlterarContrato")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postInserirAlterarContrato")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postInserirAlterarContrato")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class postInserirAlterarContrato : IStepTask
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
                 var produtosMap = new Dictionary<string, (string codigoProduto, double valor)>
                 {
    { "01.001", ("01.014.001", 0) }, // ATICO
    { "01.002", ("01.014.002", 0) }, // EMPENA
    { "01.003", ("01.014.003", 0) }, // FRONT RODOVIARIO
    { "01.004", ("01.014.004", 0) }, // FRONT URBANO
    { "01.005", ("01.014.005", 0) }, // INDOOR DIGITAL
    { "01.006", ("01.014.006", 0) }, // INDOOR ESTÁTICO
    { "01.007", ("01.014.007", 0) }, // MOBILIÁRIO DIGITAL
    { "01.008", ("01.014.008", 0) }, // MOBILIÁRIO ESTÁTICO
    { "01.009", ("01.014.009", 0) }, // OUTDOOR
    { "01.010", ("01.014.010", 0) }, // PAINEL DIGITAL
    { "01.011", ("01.014.011", 0) }, // PAINEL RODOVIARIO
                };
                      
                    int Sequencia = 0;  
                     
                    // Itera sobre os itens para calcular os valores
                    foreach (var item in Dados.Itens)
                    {
                        string prefix = item.CodigoProduto.Substring(0, 6);
                        if (produtosMap.ContainsKey(prefix))
                        {
                            produtosMap[prefix] = (produtosMap[prefix].codigoProduto, produtosMap[prefix].valor + item.ValorUnitario * item.Quantidade);
                        }

                        Sequencia = item.Sequencia;
                    }

                    // Cria a lista de itens a partir dos dados existentes
                    var listaItens = Dados.Itens.Select(dado => new Itens
                    {
                        Operacao = "A",
                        Sequencia = dado.Sequencia,
                        CodigoProduto = dado.CodigoProduto,
                        CodigoUnidadeMedida = dado.CodigoUnidadeMedida,
                        PosicaoUnidadeMedida = dado.PosicaoUnidadeMedida,
                        Quantidade = 0,
                        ValorUnitario = dado.ValorUnitario * dado.Quantidade,
                    }).ToList();

                    // Adiciona novos itens na lista para os produtos que possuem valor acumulado
                   
                    foreach (var kvp in produtosMap)
                    {
                        if (kvp.Value.valor > 0)
                        {
                            Sequencia++;
                            listaItens.Add(new Itens
                            {
                                Operacao = "I",
                                Sequencia = Sequencia,
                                CodigoProduto = kvp.Value.codigoProduto,
                                CodigoUnidadeMedida = "UNID",
                                PosicaoUnidadeMedida = 1,
                                Quantidade = 1,
                                ValorUnitario = kvp.Value.valor
                            });
                        }
                    }

                    //// Inicia a atibuição a class Alvo 
                    classAlvo.CodigoEmpresaFilial = Dados.CodigoEmpresaFilial;
                    classAlvo.Numero = Dados.Numero;
                    classAlvo.CodigoEntidade = Dados.CodigoEntidade;
                    classAlvo.CodigoTipoContrato = Dados.CodigoTipoContrato;
                    classAlvo.Itens = new List<Itens>();


                    classAlvo.Itens = listaItens;
                  var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });

                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                    var result = client.PostAsync(Url, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;
                    Result = result;
                    TemRegistro = true;
                    Success = false;
                    dynamic testex = JsonConvert.DeserializeObject(content);
                    Message = testex.FriendlyInnerExceptionMessage;
                    if (Message != null)
                    {
                        Message = testex.Message;
                    }
                    else
                    {
                        Success = true;
                        TemRegistro = false;
                    }
                    if (Success)
                    {
                        Conexao conexao = new Conexao(Base);
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText = "EXEC User_AtualizaContrato " +
                     "@Numero, " +
                     "@Empresa, " +
                     "@sucesso OUTPUT, " +
                     "@Mensagem OUTPUT";

                        // Adiciona os parâmetros necessários para a stored procedure
                        cmd.Parameters.Add("@Numero", SqlDbType.VarChar);
                        cmd.Parameters["@Numero"].Value = Dados.Numero; // Valor de @Numero

                        cmd.Parameters.Add("@Empresa", SqlDbType.VarChar);
                        cmd.Parameters["@Empresa"].Value = Dados.CodigoEmpresaFilial; // Valor de @Empresa

                        // Parâmetro de saída para @sucesso
                        SqlParameter sucesso = new SqlParameter("@sucesso", SqlDbType.VarChar, 99);
                        sucesso.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(sucesso);

                        // Parâmetro de saída para @Mensagem
                        SqlParameter Mensagem = new SqlParameter("@Mensagem", SqlDbType.VarChar, 999);
                        Mensagem.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(Mensagem);

                        // Executa o comando
                        cmd.ExecuteNonQuery();
                        conexao.desconectar();

                        string sucessoProc = cmd.Parameters["@sucesso"].Value.ToString();
                        string MensagemProc = cmd.Parameters["@Mensagem"].Value.ToString();

                        if (sucessoProc == "False")
                        {
                            Success = false;
                            Message = MensagemProc;
                        }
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
