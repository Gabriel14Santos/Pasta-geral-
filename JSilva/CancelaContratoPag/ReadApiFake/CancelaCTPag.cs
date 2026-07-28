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
    [Description(Idiom.English, "Inserting api ALVO CancelaCTRec")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO CancelaCTRec")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO CancelaCTRec")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO CancelaCTRec")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO CancelaCTRec")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO CancelaCTRec")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class CancelaCTPag : IStepTask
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


        [Input(PropertyType.String, "JsonContrato")]
        [Translate(Idiom.English, "JsonContrato")]
        [Translate(Idiom.Portuguese, "JsonContrato")]
        [Translate(Idiom.Spanish, "JsonContrato")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string JsonContrato { get; set; }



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

<<<<<<< HEAD
        [Output(PropertyType.Object, "ListDFA")]
        [Translate(Idiom.English, "ListDFA")]
        [Translate(Idiom.Portuguese, "ListDFA")]
        [Translate(Idiom.Spanish, "ListDFA")]
        public object ListDFA { get; set; }

=======
>>>>>>> 240f4f1dffd5f380a8792c43c7989eae797d5280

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
                try
                {

                    LogProcesso.AdicionarLog("Execução de insert",
                    $@"Início do processo com inclusão de segurança de dados do Contrato na U_Contrato.");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"INSERT INTO U_CONTRATO (EMPCOD, CONTRATONUM)  
                                    SELECT C.EMPCOD, C.CONTRATONUM  
                                    FROM CONTRATO C  
                                    LEFT JOIN U_CONTRATO U  
                                        ON C.EmpCod = U.EMPCOD  
                                        AND C.ContratoNum = U.CONTRATONUM  
                                    WHERE U.CONTRATONUM IS NULL;";

                    cmd.ExecuteNonQuery();
                }
                


                catch (Exception ex) // Captura erros na configuração da conexão/comando
                {
                    string mensagemErro = "Erro na execução do insert de Contrato em U_Contrato.";

                    LogProcesso.AdicionarLog(mensagemErro, ex.Message);
                    LogExec = LogProcesso;

                    throw new Exception("Erro no processo de inserção de contrato.", ex); // Mantém a rastreabilidade da exceção original
                }
                finally
                {
                    conexao.desconectar();
                }

                LogProcesso.AdicionarLog("Início de processo", "Execução da Procedure de Cancelamento e atualização de parcelas do Contrato");

                // Desserializa o JSON recebido para um objeto
                JsonContratoModel contratoModel = JsonConvert.DeserializeObject<JsonContratoModel>(JsonContrato);

                LogExec = LogProcesso;
                PossuiErro = false;
                cmd.Connection = conexao.conectar();

                // Configura a procedure
                cmd.CommandText = "USER_CANCELA_DOC_CONTRATO";
                cmd.CommandType = CommandType.StoredProcedure;

                // Adicionando parâmetros de entrada
                cmd.Parameters.AddWithValue("@VEmpCod", contratoModel.EmpresaCod);
                cmd.Parameters.AddWithValue("@ContratoNum", contratoModel.Contrato);
                cmd.Parameters.AddWithValue("@DataCancelamento", contratoModel.DataNotificacao);
                cmd.Parameters.AddWithValue("@UsuCod", contratoModel.UsuCod);
                cmd.Parameters.AddWithValue("@BPAIdBEE", contratoModel.BPAId);

                                // Parâmetro de saída
                                SqlParameter outputParam = new SqlParameter("@StatusRetorno", SqlDbType.VarChar, 10)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                try
                {
                    cmd.ExecuteNonQuery();

                    string statusRetorno = outputParam.Value.ToString();

                    // Registra no log e define o status
                    if (statusRetorno == "Sucesso")
                    {
                        LogProcesso.AdicionarLog("Processo concluído", "Cancelamento realizado com sucesso.");
                        PossuiErro = false;
                        Success = true;
                    }
                    else if (statusRetorno == "Abortado")
                    {
                        LogProcesso.AdicionarLog("Processo interrompido", "Cancelamento abortado: já estava cancelado.");
                        throw new Exception("Erro ao cancelar o contrato já cancelado.");
                    }
                    else
                    {
                        throw new Exception("Erro ao cancelar o contrato.");
                    }

                    LogExec = LogProcesso;
                }
                catch (Exception ex)
                {
                    LogProcesso.AdicionarLog("Erro na execução da Procedure", $"Erro ao cancelar contrato: {ex.Message}");
                    LogExec = LogProcesso;
                    PossuiErro = true;
                    Success = false;
                    Message = $"Erro ao cancelar contrato - Detalhes: {ex.Message}";


                   // Console.WriteLine(Message);
                    conexao.desconectar();

                    // Relança a exceção para ser tratada pelo try principal
                    throw;
                }
                finally
                {
                    conexao.desconectar();
                }
                var resultado = new ResultadoConsulta();
                try
                {
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = $@"
                                WITH ParcelasRankeadas AS (
                                    SELECT 
                                        E.EntCod,
                                        ISNULL(E.EntNomeFant, E.EntNome) AS NomeFat,
                                        P.ParcDocFinDupNum AS NumParc,
                                        P.ParcDocFinDataPag,
                                        P.ParcDocFinDataVenc,
                                        (
                                            SELECT STRING_AGG(
                                                ISNULL(EF.EntFoneTipo, '') + ' - (' + ISNULL(EF.EntFoneDDD, '') + ') ' + ISNULL(EF.EntFoneNum, ''),
                                                '| '
                                            )
                                            FROM ENT_FONE EF
                                            WHERE EF.EntCod = E.EntCod
                                        ) AS Telefones,
                                        ROW_NUMBER() OVER (
                                            PARTITION BY E.EntCod
                                            ORDER BY P.ParcDocFinDataVenc DESC
                                        ) AS ParcelaRanking
                                    FROM Contrato C
                                    INNER JOIN Doc_Fin F ON C.ContratoNum = F.ContratoNum AND C.EmpCod = F.EmpCod
                                    INNER JOIN Parc_Doc_Fin P ON F.DocFinChv = P.DocFinChv AND C.EmpCod = P.EmpCod
                                    INNER JOIN ENTIDADE E ON F.EntCod = E.EntCod
                                    WHERE 
                                        C.ContratoNum = @ContratoNum
                                        AND C.ContratoPagRec = 'PAG'
                                        AND C.EmpCod = @VEmpCod
                                        AND P.SitCodEstr <> '03.004'
                                )

                                SELECT 
                                    EntCod,
                                    NomeFat,
                                    NumParc,
                                    IIF(
                                        ParcDocFinDataPag IS NULL,
                                        'Parcela em Aberto',
                                        'Parcela Paga - ' + FORMAT(ParcDocFinDataPag, 'dd/MM/yyyy')
                                    ) AS PagParc,
                                    FORMAT(ParcDocFinDataVenc, 'dd/MM/yyyy') AS VencParc,
                                    Telefones
                                FROM ParcelasRankeadas
                                WHERE ParcelaRanking <= 3
                                ORDER BY EntCod, ParcDocFinDataVenc DESC
                            ";

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@VEmpCod", contratoModel.EmpresaCod);
                    cmd.Parameters.AddWithValue("@ContratoNum", contratoModel.Contrato);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string entCod = reader["EntCod"].ToString();
                            var entidade = resultado.Dados.FirstOrDefault(e => e.CodEntida == entCod);

                            if (entidade == null)
                            {
                                entidade = new DadoEntidade
                                {
                                    CodEntida = entCod,
                                    NomeEnt = reader["NomeFat"].ToString(),
                                    TelefoneEnt = reader["Telefones"] != DBNull.Value ? reader["Telefones"].ToString() : "Não cadastrado"
                                };
                                resultado.Dados.Add(entidade);
                            }

                            entidade.ListDFA.Add(new DFAItem
                            {
                                NumParc = reader["NumParc"].ToString(),
                                PagParc = reader["PagParc"].ToString(),
                                VencParc = reader["VencParc"].ToString()
                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    var msgErro = $"Erro na execução do Select: {ex.Message}";
                    LogProcesso.AdicionarLog("Erro na busca de dados de DFA", msgErro);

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

                ListDFA = resultado;
                //Console.WriteLine(ListDFA);
                //// Supondo que `resultado` é o seu objeto preenchido
                //string jsonResult = JsonConvert.SerializeObject(resultado);

                //// Exibe o JSON no console
                //Console.WriteLine(jsonResult);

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

