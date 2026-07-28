using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using PostAtualizaStatus;
using Newtonsoft.Json;
using PostPedVenda2;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Diagnostics.Contracts;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Data;



namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO BuscaOrdensNaoEncerradas")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO BuscaOrdensNaoEncerradas")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO BuscaOrdensNaoEncerradas")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO BuscaOrdensNaoEncerradas")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO BuscaOrdensNaoEncerradas")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO BuscaOrdensNaoEncerradas")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class BuscaOrdensNaoEncerradas : IStepTask
    {
        [Input(PropertyType.String, "Base")]
        [Options("J_Silva", "J_Silva", "J_Silva", "J_Silva")]
        [Options("J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }


        [Input(PropertyType.String, "JsonEntrada")]
        [Translate(Idiom.English, "JsonEntrada")]
        [Translate(Idiom.Portuguese, "JsonEntrada")]
        [Translate(Idiom.Spanish, "JsonEntrada")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string JsonEntrada { get; set; }



        #region Outputs

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; }

        [Output(PropertyType.String, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Result")]
        [Translate(Idiom.Spanish, "Result")]
        public string Result { get; set; }

        [Output(PropertyType.Boolean, "PossuiErro")]
        [Translate(Idiom.English, "PossuiErro")]
        [Translate(Idiom.Portuguese, "PossuiErro")]
        [Translate(Idiom.Spanish, "PossuiErro")]
        public bool PossuiErro { get; set; } = false;

        [Output(PropertyType.Boolean, "DadosSaida")]
        [Translate(Idiom.English, "DadosSaida")]
        [Translate(Idiom.Portuguese, "DadosSaida")]
        [Translate(Idiom.Spanish, "DadosSaida")]
        public bool DadosSaida { get; set; } = false;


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

            try
            {

                JsonEntrada dados = JsonConvert.DeserializeObject<JsonEntrada>(JsonEntrada);

                LogProcesso.AdicionarLog("Inicio de Fluxo",
                           $@"Identifivação de Tipo para Ralizaçãoda buscal");
                LogExec = LogProcesso;


                bool cabecalhoMontado = false;
                string mensagem = "";


                try
                {


                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"

                            SELECT
                                UO.EMPCOD AS EMPRESA,
                                CASE 
                                    WHEN @Mod = 'CT' THEN 'Contrato Doc: ' + @Doc 
                                    WHEN @Mod = 'PV' THEN 'Pedido Doc: ' + @Doc
                                    ELSE 'Documento: ' + @Doc
                                END AS DOC,
                                O.OrdServNum AS NUMERO,
                                ISNULL(E.EntNomeFant, E.EntNome) AS NOMECLIENT,
                                P.ProdCodAlt AS CODALT, 
                                P.ProdNome AS PRODNOME,
                            	UO.USERCampanha  as CAMPANHA
                            FROM ORD_SERV O 
                            INNER JOIN U_ORD_SERV UO 
                                ON O.EmpCod = UO.EMPCOD
                               AND O.OrdServNum = UO.ORDSERVNUM
                            INNER JOIN PRODUTO P 
                                ON O.PRODCODESTR = P.ProdCodEstr
                            INNER JOIN ENTIDADE E 
                                ON E.ENTCOD = O.ENTCOD 
                            WHERE 
                                UO.USERDocOrigemFluxo = @Doc
                                AND UO.USERDocOrigemMod = @Mod
                                AND UO.EMPCOD = @EmpCod 
                                AND O.TipoOrdServCod = '001'
                                AND O.OrdServDataEncer IS NULL 
                                AND (
                                    (@seq = '9999' AND UO.USERDocOrigemSeq IS NOT NULL)
                                    OR 
                                    (@seq <> '9999' AND UO.USERDocOrigemSeq = @seq)
                                )";


                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@EmpCod", dados.EmpresaCod);
                    cmd.Parameters.AddWithValue("@Mod", dados.ModOrig);
                    cmd.Parameters.AddWithValue("@Doc", dados.Doc);
                    cmd.Parameters.AddWithValue("@seq", dados.Seq);

                    List<string> codigos = new List<string>();






                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DadosSaida = true;

                            if (!cabecalhoMontado)
                            {
                                string doc = reader["DOC"]?.ToString();
                                string nomeClient = reader["NOMECLIENT"]?.ToString();
                                string campanha = reader["CAMPANHA"]?.ToString();

                                mensagem += $"Origem {doc} <br> ";
                                mensagem += $"Cliente: {nomeClient} <br> ";
                                mensagem += $"Campanha: {campanha} <br> ";
                                mensagem += "Ordem(s) de Serviço a serem Excluídas: <br> ";

                                cabecalhoMontado = true;
                            }

                            string numero = reader["NUMERO"]?.ToString();
                            string codAlt = reader["CODALT"]?.ToString();
                            string prodNome = reader["PRODNOME"]?.ToString();

                            mensagem += $"{numero} {codAlt} - {prodNome}<br>";
                        }
                    }

                    Result = mensagem;

                    conexao.desconectar();

                    LogProcesso.AdicionarLog("Saida do processo de Busca",
                        $@"Apos a execução de busca de dados ");
                    LogExec = LogProcesso;

                    
                }
                catch (Exception ex)
                {
                    var msgErro = $"Erro na execução do Select: {ex.Message}";
                    LogProcesso.AdicionarLog("Erro na busca de dados de Produtos", msgErro);

                    LogExec = LogProcesso;
                    PossuiErro = true;
                    Success = false;
                    Message = msgErro;

                    // Relança a exceção para ser tratada pelo try principal
                    throw;
                }
                finally
                {
                    conexao.desconectar();
                }
            }

            catch (Exception ex)
            {
                LogProcesso.AdicionarLog("Erro Crítico", $"Erro fatal no processo: {ex.Message}");
                LogExec = LogProcesso;
                PossuiErro = true;
                Success = false;
                Message = $"Erro crítico - Detalhes: {ex.Message}";
            }
            finally
            {
                conexao.desconectar();
            }

            }
    }
    }


