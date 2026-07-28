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

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO postAtualizaStatProd")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostAtualizaStatProd")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostAtualizaStatProd")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostAtualizaStatProd")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostAtualizaStatProd")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostAtualizaStatProd")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostAtualizaStatProd : IStepTask
    {

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Token { get; set; }

        [Input(PropertyType.String, "URL")]
        [Translate(Idiom.English, "URL")]
        [Translate(Idiom.Portuguese, "URL")]
        [Translate(Idiom.Spanish, "URL")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string URL { get; set; }

        [Input(PropertyType.String, "JsonDados")]
        [Translate(Idiom.English, "JsonDados")]
        [Translate(Idiom.Portuguese, "JsonDados")]
        [Translate(Idiom.Spanish, "JsonDados")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string JsonDados { get; set; }


        [Input(PropertyType.String, "Base")]
        [Options("J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste")]
        [Options("J_Silva", "J_Silva", "J_Silva", "J_Silva")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Base { get; set; }

        [Input(PropertyType.String, "BuscaGrupo")]
        [Options("Sim", "Sim", "Sim", "Sim")]
        [Options("Não", "Não", "Não", "Não")]
        [Translate(Idiom.English, "BuscaGrupo")]
        [Translate(Idiom.Portuguese, "BuscaGrupo")]
        [Translate(Idiom.Spanish, "BuscaGrupo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string BuscaGrupo { get; set; } = "Não";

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


        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }

        #endregion

        public void Execute(dynamic bo)
        {
            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();


            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };
            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {

                    LogProcesso.AdicionarLog("Inicio de processo  -  Geração do httpClientHandler ",
                           $@" Inicio de operação");
                    LogExec = LogProcesso;

                    client.Timeout = TimeSpan.FromMinutes(5);
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);

                    ClassAlvo classAlvo = JsonConvert.DeserializeObject<ClassAlvo>(JsonDados);

                    try
                    {
                        if (BuscaGrupo == "Sim")
                        {
                            cmd.Connection = conexao.conectar();
                            cmd.CommandText = $@"WITH ProdutoSelecionado AS (
                                                                        SELECT 
                                                                            P.ProdCodEstr,
                                                                            P.ProdCodAlt,
                                                                P.ProdTipoMidia,
                                                                CASE 
                                                                    WHEN CHARINDEX('.', P.ProdCodAlt) > 0 
                                                                        THEN LEFT(P.ProdCodAlt, CHARINDEX('.', P.ProdCodAlt) - 1)
                                                                    ELSE P.ProdCodAlt
                                                                END AS Grupo
                                                            FROM PRODUTO P
                                                            WHERE P.ProdCodEstr = @ProdCodEstr
                                                        ),
                                                        MidiaDigitalGrupo AS (
                                                            SELECT 
                                                                Grupo
                                                            FROM ProdutoSelecionado
                                                            WHERE ProdTipoMidia LIKE '%Digital%'
                                                        )
                                                        SELECT 
                                                            P.ProdCodEstr,
                                                            P.ProdCodAlt
                                                        FROM PRODUTO P
                                                        JOIN MidiaDigitalGrupo G 
                                                            ON CASE 
                                                                   WHEN CHARINDEX('.', P.ProdCodAlt) > 0 
                                                                       THEN LEFT(P.ProdCodAlt, CHARINDEX('.', P.ProdCodAlt) - 1)
                                                                   ELSE P.ProdCodAlt
                                                               END = G.Grupo
                                                        WHERE P.ProdTipoMidia LIKE '%Digital%'

                                                        UNION

                                                        -- Caso não seja digital, retorna somente o produto informado
                                                        SELECT 
                                                            PS.ProdCodEstr,
                                                            PS.ProdCodAlt
                                                        FROM ProdutoSelecionado PS
                                                        WHERE NOT EXISTS (SELECT 1 FROM MidiaDigitalGrupo);

                                                            ";

                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@ProdCodEstr", classAlvo.Codigo);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    try
                                    {
                                        // Processamento do item
                                        classAlvo.Codigo = reader["ProdCodEstr"].ToString().Trim();

                                        var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                                        {
                                            NullValueHandling = NullValueHandling.Ignore
                                        });

                                        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                                        var result = client.PostAsync(URL + "/Produto/InserirAlterarProduto", stringContent).Result;

                                        var content = result.Content.ReadAsStringAsync().Result;
                                        Result = result;

                                        dynamic testex = JsonConvert.DeserializeObject(content);
                                        string Message = testex.FriendlyInnerExceptionMessage;

                                        // Verificação de erro
                                        if (Message != null)
                                        {
                                            Message = testex.Message;
                                            Success = false;  // Alguma falha ocorreu
                                            TemRegistro = true;  // Pelo menos um registro teve erro
                                        }
                                        else
                                        {
                                            Success = true;  // Sucesso

                                        }
                                        string CodRet = "";
                                        CodRet = result.StatusCode.ToString();
                                        // Log do resultado final da execução
                                        LogProcesso.AdicionarLog("Resultado da execução",
                                            $"Resultado: {CodRet}, Mensagem: {Message ?? "Sucesso"}, Execução do Item {classAlvo.Codigo}");
                                        LogExec = LogProcesso;

                                    }

                                    catch (Exception ex)
                                    {
                                        // Se ocorrer uma exceção, logar o erro
                                        LogProcesso.AdicionarLog("Erro durante o processo", ex.Message);
                                        Success = false;
                                        TemRegistro = true;
                                        Result = null;  // Não tem resultado válido
                                    }
                                }
                            }
                        }


                        else {

                            var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                            {
                                NullValueHandling = NullValueHandling.Ignore
                            });

                            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                            var result = client.PostAsync(URL + "/Produto/InserirAlterarProduto", stringContent).Result;

                            var content = result.Content.ReadAsStringAsync().Result;
                            Result = result;

                            dynamic testex = JsonConvert.DeserializeObject(content);
                            string Message = testex.FriendlyInnerExceptionMessage;

                            // Verificação de erro
                            if (Message != null)
                            {
                                Message = testex.Message;
                                Success = false;  // Alguma falha ocorreu
                                TemRegistro = true;  // Pelo menos um registro teve erro
                            }
                            else
                            {
                                Success = true;  // Sucesso

                            }
                            string CodRet = "";
                            CodRet = result.StatusCode.ToString();
                            // Log do resultado final da execução
                            LogProcesso.AdicionarLog("Resultado da execução",
                                $"Resultado: {CodRet}, Mensagem: {Message ?? "Sucesso"}, Execução do Item {classAlvo.Codigo}");
                            LogExec = LogProcesso;

                        }

                        // Se tudo deu errado, logar a falha geral
                        if (!Success)
                        {
                            LogProcesso.AdicionarLog("Processo finalizado com falhas", "Houve falhas durante o processo de execução.");
                            LogExec = LogProcesso;
                        }





                    }
                    catch (Exception ex)
                    {
                        // Captura a exceção e loga o erro
                        string mensagemErro = "Erro na execução do Busca de Itens.";
                        LogProcesso.AdicionarLog(mensagemErro, ex.Message);
                        LogExec = LogProcesso;

                        // Lança uma nova exceção para ser tratada em níveis superiores, se necessário
                        throw new Exception("Erro na Busca de Itens.", ex);
                    }
                    finally { conexao.desconectar(); }

                }
            }

            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
            //foreach (var item in LogProcesso.ItensLog)  /// VER LOG EM CONSOLE 
            //{
            //    Console.WriteLine("ID: " + item.Id);
            //    Console.WriteLine("Processo: " + item.Processo);
            //    Console.WriteLine("Descrição: " + item.Descrição);
            //    Console.WriteLine("---------------------------------------");
            //}
        }
        internal class JsonString
        {
        }
    }
}
