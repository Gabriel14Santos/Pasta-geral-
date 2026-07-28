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
    public class CancelaCTRec : IStepTask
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

        [Output(PropertyType.Boolean, "NotificaDig")]
        [Translate(Idiom.English, "NotificaDig")]
        [Translate(Idiom.Portuguese, "NotificaDig")]
        [Translate(Idiom.Spanish, "NotificaDig")]
        public bool NotificaDig { get; set; } = false;

        [Output(PropertyType.Boolean, "NotificaOper")]
        [Translate(Idiom.English, "NotificaOper")]
        [Translate(Idiom.Portuguese, "NotificaOper")]
        [Translate(Idiom.Spanish, "NotificaOper")]
        public bool NotificaOper { get; set; } = false;

        [Output(PropertyType.Boolean, "NotificaMark")]
        [Translate(Idiom.English, "NotificaMark")]
        [Translate(Idiom.Portuguese, "NotificaMark")]
        [Translate(Idiom.Spanish, "NotificaMark")]
        public bool NotificaMark { get; set; } = false;


        [Output(PropertyType.String, "DadosDig")]
        [Translate(Idiom.English, "DadosDig")]
        [Translate(Idiom.Portuguese, "DadosDig")]
        [Translate(Idiom.Spanish, "DadosDig")]
        public string DadosDig { get; set; } = "";

        [Output(PropertyType.String, "DadosMark")]
        [Translate(Idiom.English, "DadosMark")]
        [Translate(Idiom.Portuguese, "DadosMark")]
        [Translate(Idiom.Spanish, "DadosMark")]
        public string DadosMark { get; set; } = "";


        [Output(PropertyType.String, "DadosOper")]
        [Translate(Idiom.English, "DadosOper")]
        [Translate(Idiom.Portuguese, "DadosOper")]
        [Translate(Idiom.Spanish, "DadosOper")]
        public string DadosOper { get; set; }



        [Output(PropertyType.String, "DadosOperOS")]
        [Translate(Idiom.English, "DadosOperOS")]
        [Translate(Idiom.Portuguese, "DadosOperOS")]
        [Translate(Idiom.Spanish, "DadosOperOS")]
        public string DadosOperOS { get; set; }



        [Output(PropertyType.Object, "ListSaida")]
        [Translate(Idiom.English, "ListSaida")]
        [Translate(Idiom.Portuguese, "ListSaida")]
        [Translate(Idiom.Spanish, "ListSaida")]
        public object ListSaida { get; set; }



        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }

        #endregion




        public void Execute(dynamic bo)
        {
            bool ValidaCancCTcompleto = false;  
            List<ContratoItensAgrupado> listaContratos = new List<ContratoItensAgrupado>();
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

                try
                {

                    LogProcesso.AdicionarLog("Execução de insert",
                    $@" inclusão de segurança de dados do Contrato na U_ITEM_CONTRATO.");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"
                                    INSERT INTO U_ITEM_CONTRATO (EMPCOD, CONTRATONUM,ITCONTRATOSEQ,ITCONTRATOVERSAO)  
                                    SELECT I.EMPCOD, I.CONTRATONUM , I.ITCONTRATOSEQ , I.ITCONTRATOVERSAO  
                                    FROM ITEM_CONTRATO I 
                                    LEFT JOIN U_ITEM_CONTRATO U  
                                        ON I.EmpCod = U.EMPCOD  
                                        AND I.ContratoNum = U.CONTRATONUM 
										AND I.ITCONTRATOSEQ = U.ITCONTRATOSEQ
										AND I.ITCONTRATOVERSAO = U.ITCONTRATOVERSAO  

                                    WHERE U.CONTRATONUM IS NULL";

                    cmd.ExecuteNonQuery();
                }

                catch (Exception ex) // Captura erros na configuração da conexão/comando
                {
                    string mensagemErro = "Erro na execução do insert de Contrato em U_ITEM_CONTRATO.";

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

                if (contratoModel.DataNotificacao != null)
                {

                    ValidaCancCTcompleto = true;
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
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = $@"
                             
                                                   SELECT 
                              TAB1.EmpCod AS EMPRESA,
                              TAB1.PedVendaNum AS NUMERO,
                              T1.ProdCodEstr AS PRODUTO,
                              TAB1.ItPedVendaSeq AS SEQ,
                              ISNULL(T2.OrcDescr, 'Sem Descrição') AS DESCORC,
                              T7.ProdCodAlt AS CodAlt,
                              T7.ProdTipoMidia AS MIDIA,
                              T7.ProdNome AS NOMEPROD,
                              TAB1.Tipo, 
                              T10.ORDSERVNUM AS OSGERADA,
                              T10.USERBiSemana AS BISEMANA,
                              T1.DataInicial AS DTINI,
                              T1.DataFinal AS DTFIM,
                              T2.OrcNum as NUMORC
                              FROM (
                          --- CONSULTA DO CONTRATO 
                          SELECT T8.EmpCod, T3.ItContratoProd as ProdCodEstr, T3.OrcNum as OrcNum, T8.ContratoNum as PedVendaNum , T3.itcontratoseq as SeqItemOrig, T3.itcontratoseq ItPedVendaSeq, 
                          'CT' as Tipo 
                          FROM CONTRATO T8
                          INNER JOIN ITEM_CONTRATO T3 ON T8.ContratoNum = T3.ContratoNum AND T8.EmpCod = T3.EmpCod 	
                          INNER JOIN U_ITEM_CONTRATO T4 
                              ON T4.EmpCod = T3.EmpCod 
                             AND T4.ContratoNum = T3.ContratoNum 
                             AND T4.ItContratoSeq = T3.ItContratoSeq 
                             AND T4.ItContratoVersao = T3.ItContratoVersao
                             AND ISNULL(T4.USERGerouCancelamento, 'Não') <> 'Sim'
  
                          WHERE 	
                              T8.ContratoStat = 'Cancelado' 
                              AND T8.ContratoPagRec = 'REC'
	
                          ) TAB1

                          INNER JOIN PRODUTO T7 on T7.ProdCodEstr = TAB1.ProdCodEstr AND T7.ProdCodEstrNiv <> '01.014'

                          INNER JOIN PROD_LOC_ARMAZ_VALID T1 ON T1.ORCNUM = TAB1.OrcNum AND T1.ProdCodEstr = TAB1.ProdCodEstr and T1.EmpCod = TAB1.EmpCod

                          INNER JOIN ITEM_ORC T5 ON T5.EmpCod = TAB1.EmpCod AND T5.OrcNum = TAB1.OrcNum AND T5.ProdCodEstr = TAB1.ProdCodEstr and TAB1.SeqItemOrig = T5.ItOrcSeq

                          INNER JOIN LOC_ARMAZ_ITEM_ORC T9 ON T9.EmpCod = TAB1.EmpCod AND T9.OrcNum = TAB1.OrcNum AND TAB1.SeqItemOrig = T9.ItOrcSeq AND T9.LocArmazCodEstr = T1.LocArmazCodEstr

                          INNER JOIN ORCAMENTO T2 ON T2.EmpCod = T5.EmpCod AND T2.OrcNum = T5.OrcNum

                          LEFT  JOIN U_ORD_SERV T10 ON T10.USERDocOrigemFluxo = TAB1.PedVendaNum  AND T10.USERDocOrigemSeq = TAB1.SeqItemOrig AND T10.USERDocOrigemMod = 'CT'
                          WHERE
                            TAB1.PedVendaNum = @ContratoNum
                            AND TAB1.EmpCod = @VEmpCod
                            ";

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@VEmpCod", contratoModel.EmpresaCod);
                    cmd.Parameters.AddWithValue("@ContratoNum", contratoModel.Contrato);
                   

                    try
                    {



                        // Trata DiasCarencia como nullable
                        int diasCarencia = contratoModel.DiasCarencia.HasValue && contratoModel.DiasCarencia.Value > 0
                            ? contratoModel.DiasCarencia.Value
                            : 1;

                        // Trata DataNotificacao como nullable
                        DateTime dataNotificacao = contratoModel.DataNotificacao ?? DateTime.Now;

                        // Soma os dias de carência e define CancEfetivo
                        DateTime CancEfetivo = dataNotificacao.AddDays(diasCarencia);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            var dataExecucao = DateTime.Now;
                            int count = 0;

                            while (reader.Read())
                            {
                                count++;
                                string numero = reader["NUMERO"]?.ToString();

                                //Console.WriteLine($"Registro {count} - NUMERO: {numero}");

                                var contratoExistente = listaContratos.FirstOrDefault(x => x.NUMERO == numero);
                                if (contratoExistente == null)
                                {
                                    contratoExistente = new ContratoItensAgrupado
                                    {
                                        NUMERO = numero,
                                        ITENS = new List<ItemContrato>(),
                                        OSRETI = new List<ItemOSGerada>()
                                    };
                                    listaContratos.Add(contratoExistente);
                                }

                                var item = new ItemContrato
                                {
                                    NUMORC = reader["NUMORC"]?.ToString(),
                                    DESCORC = reader["DESCORC"]?.ToString(),
                                    PRODUTO = reader["PRODUTO"]?.ToString(),
                                    MIDIA = reader["MIDIA"]?.ToString(),
                                    SEQ = Convert.ToInt32(reader["SEQ"]),
                                    CodAlt = reader["CodAlt"]?.ToString(),
                                    NOMEPROD = reader["NOMEPROD"]?.ToString(),
                                    Tipo = reader["Tipo"]?.ToString(),
                                    OSGERADA = reader["OSGERADA"]?.ToString(),
                                    BISEMANA = reader["BISEMANA"]?.ToString(),
                                    DTINI = reader["DTINI"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["DTINI"]) : null,
                                    DTFIM = reader["DTFIM"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["DTFIM"]) : null
                                };

                                contratoExistente.ITENS.Add(item);

                                if (!string.IsNullOrEmpty(item.OSGERADA) && item.DTFIM.HasValue && item.DTFIM.Value.Date <= CancEfetivo)
                                {
                                    var osGerada = new ItemOSGerada
                                    {
                                        EMPRESA = "1.01",
                                        NUMERO = numero,
                                        USUARIO = "RIOSOFT",
                                        TIPO = "003",
                                        PRODUTO = item.PRODUTO,
                                        SEQ = item.SEQ,
                                        ORIGEM = "CT"
                                    };

                                    contratoExistente.OSRETI.Add(osGerada);
                                }
                            }

                            //Console.WriteLine($"Total registros lidos: {count}");
                        }

                        conexao.desconectar();

                        ListSaida = listaContratos;

                        //string json = JsonConvert.SerializeObject(listaContratos, Formatting.Indented);
                        //Console.WriteLine(json);
                    

                        foreach (var contrato in listaContratos)
                        {
                            foreach (var item in contrato.ITENS)
                            {
                   

                                // Verifica se DTINI é menor que agora
                                if (item.DTINI < CancEfetivo)
                                {
                                    try
                                    {
                                        

                                        LogProcesso.AdicionarLog("Execução de UPDATE para Tratamento de Agendas",
                                            "Iniciando execução | Tabela: PROD_LOC_ARMAZ_VALID | Operação: UPDATE");

                                        LogExec = LogProcesso;
                                        cmd.Connection = conexao.conectar();

                                        cmd.CommandText = @"
                                            UPDATE PROD_LOC_ARMAZ_VALID
                                            SET DataFinal = @NovaDataFinal
                                            WHERE ProdCodEstr = @ProdCodEstr
                                            AND DataInicial = @DataInicial 
                                            AND DataFinal = @DataFinal 
                                            AND OrcNum = @OrcNum
                                            AND EmpCod = @EmpCod";

                                        cmd.Parameters.Clear();
                                        cmd.Parameters.AddWithValue("@NovaDataFinal",CancEfetivo);
                                        cmd.Parameters.AddWithValue("@ProdCodEstr", item.PRODUTO);
                                        cmd.Parameters.AddWithValue("@DataInicial", item.DTINI);
                                        cmd.Parameters.AddWithValue("@DataFinal", item.DTFIM);


                                        cmd.Parameters.AddWithValue("@OrcNum", item.NUMORC);
                                        cmd.Parameters.AddWithValue("@EmpCod", "1.01");

                                        LogProcesso.AdicionarLog("Parâmetros atribuídos ao UPDATE",
                                            $@"@NovaDataFinal: {CancEfetivo:yyyy-MM-dd HH:mm:ss} | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                        cmd.ExecuteNonQuery();

                                        LogProcesso.AdicionarLog("UPDATE executado com sucesso",
                                            $@"Registro atualizado | Tabela: PROD_LOC_ARMAZ_VALID | @NovaDataFinal: {CancEfetivo:yyyy-MM-dd HH:mm:ss} | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");
                                    }
                                    catch (Exception ex)
                                    {
                                        PossuiErro = true;

                                        LogProcesso.AdicionarLog("Erro ao executar UPDATE",
                                            $@"Falha na execução | Erro: {ex.Message} | Tabela: PROD_LOC_ARMAZ_VALID | @NovaDataFinal: {DateTime.Now:yyyy-MM-dd HH:mm:ss} | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                    }
                                    finally
                                    {
                                        conexao.desconectar();
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        LogProcesso.AdicionarLog("Execução de DELETE para Tratamento de Agendas",
                                            "Iniciando execução | Tabela: PROD_LOC_ARMAZ_VALID | Operação: DELETE");

                                        LogExec = LogProcesso;
                                        cmd.Connection = conexao.conectar();

                                        cmd.CommandText = @"
                                                DELETE FROM PROD_LOC_ARMAZ_VALID
                                                WHERE ProdCodEstr = @ProdCodEstr
                                                AND DataInicial = @DataInicial 
                                                AND DataFinal = @DataFinal 
                                                AND OrcNum = @OrcNum
                                                AND EmpCod = @EmpCod";

                                        cmd.Parameters.Clear();
                                        cmd.Parameters.AddWithValue("@ProdCodEstr", item.PRODUTO);
                                        cmd.Parameters.AddWithValue("@DataInicial", item.DTINI);
                                        cmd.Parameters.AddWithValue("@DataFinal", item.DTFIM);
                                        cmd.Parameters.AddWithValue("@OrcNum", item.NUMORC);
                                        cmd.Parameters.AddWithValue("@EmpCod", "1.01");

                                        LogProcesso.AdicionarLog("Parâmetros atribuídos ao DELETE",
                                            $@"@ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                        cmd.ExecuteNonQuery();

                                        LogProcesso.AdicionarLog("DELETE executado com sucesso",
                                            $@"Registro removido | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");
                                    }
                                    catch (Exception ex)
                                    {
                                        PossuiErro = true;

                                        LogProcesso.AdicionarLog("Erro ao executar DELETE",
                                            $@"Falha na execução | Erro: {ex.Message} | Tabela: PROD_LOC_ARMAZ_VALID | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                    }
                                    finally
                                    {
                                        conexao.desconectar();
                                    }


                                    try
                                    {
                                        DateTime dataExecucao = DateTime.Now;

                                        LogProcesso.AdicionarLog("Execução de UPDATE para cancelamento de item",
                                            "Iniciando execução | Tabela: U_ITEM_CONTRATO | Operação: UPDATE");

                                        LogExec = LogProcesso;
                                        cmd.Connection = conexao.conectar();

                                        cmd.CommandText = @"
                                            UPDATE U_ITEM_CONTRATO
                                               SET USERGerouCancelamento = 'Sim',
                                                   USERBPAIdCancItem = @ID
                                             WHERE EmpCod = @EmpCod
                                               AND CONTRATONUM = @NUMERO
                                               AND ITCONTRATOSEQ = @Seq";

                                        cmd.Parameters.Clear();
                                        cmd.Parameters.AddWithValue("@ID", contratoModel.BPAId);
                                        cmd.Parameters.AddWithValue("@EmpCod", contratoModel.EmpresaCod);
                                        cmd.Parameters.AddWithValue("@NUMERO", contratoModel.Contrato);
                                        cmd.Parameters.AddWithValue("@Seq", item.SEQ);

                                        LogProcesso.AdicionarLog("Parâmetros atribuídos ao UPDATE",
                                            $@"@ID: {contratoModel.BPAId} | @EmpCod: {contratoModel.EmpresaCod} | @NUMERO: {contratoModel.Contrato} | @Seq: {item.SEQ}");

                                        LogExec = LogProcesso;
                                        cmd.ExecuteNonQuery();

                                        LogProcesso.AdicionarLog("UPDATE executado com sucesso",
                                            $@"Registro atualizado com sucesso | Tabela: U_ITEM_CONTRATO | Contrato: {contratoModel.Contrato} | Seq: {item.SEQ} | Produto: {item.PRODUTO} | Execução: {dataExecucao:yyyy-MM-dd HH:mm:ss}");
                                    }
                                    catch (Exception ex)
                                    {
                                        PossuiErro = true;

                                        LogProcesso.AdicionarLog("Erro ao executar UPDATE",
                                            $@"Falha na execução do UPDATE | Erro: {ex.Message} | Tabela: U_ITEM_CONTRATO | Contrato: {contratoModel.Contrato} | Seq: {item.SEQ} | Produto: {item.PRODUTO} | Execução: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                                        LogExec = LogProcesso;
                                    }
                                    finally
                                    {
                                        conexao.desconectar();
                                    }


                                }
                            }
                        }

                    }

                    catch (Exception ex)
                    {
                        var msgErro = $"Erro na execução do Select: {ex.Message}";
                        LogProcesso.AdicionarLog("Erro na busca de itens para exclusão da Agenda.", msgErro);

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
                else
                {
                    var resultado = new ResultadoConsulta();
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = $@"
                             
                            SELECT 
	                            TAB1.EmpCod AS EMPRESA,
	                            TAB1.PedVendaNum AS NUMERO,
	                            T1.ProdCodEstr AS PRODUTO,
	                            TAB1.ItPedVendaSeq AS SEQ,
	                            ISNULL(T2.OrcDescr, 'Sem Descrição') AS DESCORC,
	                            T7.ProdCodAlt AS CodAlt,
	                            T7.ProdTipoMidia AS MIDIA,
	                            T7.ProdNome AS NOMEPROD,
	                            TAB1.Tipo, 
	                            T10.ORDSERVNUM AS OSGERADA,
	                            T10.USERBiSemana AS BISEMANA,
	                            T1.DataInicial AS DTINI,
	                            T1.DataFinal AS DTFIM,
	                            T2.OrcNum as NUMORC
	                            FROM (
                            --- CONSULTA DO CONTRATO 
                            SELECT T8.EmpCod, T3.ItContratoProd as ProdCodEstr, T3.OrcNum as OrcNum, T8.ContratoNum as PedVendaNum , T3.itcontratoseq as SeqItemOrig, T3.itcontratoseq ItPedVendaSeq, 
                            'CT' as Tipo 
                            FROM CONTRATO T8
                            INNER JOIN ITEM_CONTRATO T3 ON T8.ContratoNum = T3.ContratoNum AND T8.EmpCod = T3.EmpCod 	AND T3.ItContratoStat = 'Cancelado'
                            INNER JOIN U_ITEM_CONTRATO T4 
                                ON T4.EmpCod = T3.EmpCod 
                               AND T4.ContratoNum = T3.ContratoNum 
                               AND T4.ItContratoSeq = T3.ItContratoSeq 
                               AND T4.ItContratoVersao = T3.ItContratoVersao
                               AND ISNULL(T4.USERGerouCancelamento, 'Não') <> 'Sim'
  
                            WHERE 	
	                            T8.ContratoStat = 'Ativo' 
	                            AND T8.ContratoPagRec = 'REC'
	
                            ) TAB1

                            INNER JOIN PRODUTO T7 on T7.ProdCodEstr = TAB1.ProdCodEstr

                            INNER JOIN PROD_LOC_ARMAZ_VALID T1 ON T1.ORCNUM = TAB1.OrcNum AND T1.ProdCodEstr = TAB1.ProdCodEstr and T1.EmpCod = TAB1.EmpCod

                            INNER JOIN ITEM_ORC T5 ON T5.EmpCod = TAB1.EmpCod AND T5.OrcNum = TAB1.OrcNum AND T5.ProdCodEstr = TAB1.ProdCodEstr and TAB1.SeqItemOrig = T5.ItOrcSeq

                            INNER JOIN LOC_ARMAZ_ITEM_ORC T9 ON T9.EmpCod = TAB1.EmpCod AND T9.OrcNum = TAB1.OrcNum AND TAB1.SeqItemOrig = T9.ItOrcSeq AND T9.LocArmazCodEstr = T1.LocArmazCodEstr

                            INNER JOIN ORCAMENTO T2 ON T2.EmpCod = T5.EmpCod AND T2.OrcNum = T5.OrcNum

                            LEFT  JOIN U_ORD_SERV T10 ON T10.USERDocOrigemFluxo = TAB1.PedVendaNum  AND T10.USERDocOrigemSeq = TAB1.SeqItemOrig AND T10.USERDocOrigemMod = 'CT'
                            WHERE
                            TAB1.PedVendaNum = @ContratoNum
                            AND TAB1.EmpCod = @VEmpCod
                            ";

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@VEmpCod", contratoModel.EmpresaCod);
                    cmd.Parameters.AddWithValue("@ContratoNum", contratoModel.Contrato);

                    
                    try
                    {




                        // Trata DiasCarencia como nullable
                        int diasCarencia = contratoModel.DiasCarencia.HasValue && contratoModel.DiasCarencia.Value > 0
                            ? contratoModel.DiasCarencia.Value
                            : 1;

                        // Trata DataNotificacao como nullable
                        DateTime dataNotificacao = contratoModel.DataCancIT ?? DateTime.Now;

                        // Soma os dias de carência e define CancEfetivo
                        DateTime CancEfetivo = dataNotificacao.AddDays(diasCarencia);



                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {

                            var dataExecucao = DateTime.Now;

                            while (reader.Read())
                            {
                                string numero = reader["NUMERO"].ToString();

                                var contratoExistente = listaContratos.FirstOrDefault(x => x.NUMERO == numero);
                                if (contratoExistente == null)
                                {
                                    contratoExistente = new ContratoItensAgrupado
                                    {
                                        NUMERO = numero,
                                        ITENS = new List<ItemContrato>(),
                                        OSRETI = new List<ItemOSGerada>() // nova lista
                                    };
                                    listaContratos.Add(contratoExistente);
                                }

                                var item = new ItemContrato
                                {
                                    NUMORC = reader["NUMORC"]?.ToString(),
                                    DESCORC = reader["DESCORC"]?.ToString(),
                                    PRODUTO = reader["PRODUTO"]?.ToString(),
                                    MIDIA = reader["MIDIA"]?.ToString(),
                                    SEQ = Convert.ToInt32(reader["SEQ"]),
                                    CodAlt = reader["CodAlt"]?.ToString(),
                                    NOMEPROD = reader["NOMEPROD"]?.ToString(),
                                    Tipo = reader["Tipo"]?.ToString(),
                                    OSGERADA = reader["OSGERADA"]?.ToString(),
                                    BISEMANA = reader["BISEMANA"]?.ToString(),
                                    DTINI = reader["DTINI"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["DTINI"]) : null,
                                    DTFIM = reader["DTFIM"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["DTFIM"]) : null
                                };

                                contratoExistente.ITENS.Add(item);

                                // Regra para adicionar na OSRETI
                                if (!string.IsNullOrEmpty(item.OSGERADA) && item.DTFIM.HasValue && item.DTFIM.Value.Date <= CancEfetivo.Date)
                                {
                                    var osGerada = new ItemOSGerada
                                    {
                                        EMPRESA = "1.01",
                                        NUMERO = numero,
                                        USUARIO = "RIOSOFT",
                                        TIPO = "003",
                                        PRODUTO = item.PRODUTO,
                                        SEQ = item.SEQ,
                                        ORIGEM = "CT"
                                    };


                                    contratoExistente.OSRETI.Add(osGerada);
                                }
                            }

                            // string json = JsonConvert.SerializeObject(listaContratos, Formatting.Indented);

                        }

                        conexao.desconectar();



                        ListSaida = listaContratos;

                        foreach (var contrato in listaContratos)
                        {
                            foreach (var item in contrato.ITENS)
                            {
                                // Verifica se DTINI é menor que agora
                                if (item.DTINI < DateTime.Now)
                                {
                                    try
                                    {
                                        DateTime dataExecucao = DateTime.Now;

                                        LogProcesso.AdicionarLog("Execução de UPDATE para Tratamento de Agendas",
                                            "Iniciando execução | Tabela: PROD_LOC_ARMAZ_VALID | Operação: UPDATE");

                                        LogExec = LogProcesso;
                                        cmd.Connection = conexao.conectar();

                                        cmd.CommandText = @"
                                            UPDATE PROD_LOC_ARMAZ_VALID
                                            SET DataFinal = @NovaDataFinal
                                            WHERE ProdCodEstr = @ProdCodEstr
                                            AND DataInicial = @DataInicial 
                                            AND DataFinal = @DataFinal 
                                            AND OrcNum = @OrcNum
                                            AND EmpCod = @EmpCod";


                                        cmd.Parameters.Clear();
                                        cmd.Parameters.AddWithValue("@NovaDataFinal", CancEfetivo);
                                        cmd.Parameters.AddWithValue("@ProdCodEstr", item.PRODUTO);
                                        cmd.Parameters.AddWithValue("@DataInicial", item.DTINI);
                                        cmd.Parameters.AddWithValue("@DataFinal", item.DTFIM);


                                        cmd.Parameters.AddWithValue("@OrcNum", item.NUMORC);
                                        cmd.Parameters.AddWithValue("@EmpCod", "1.01");

                                        LogProcesso.AdicionarLog("Parâmetros atribuídos ao UPDATE",
                                            $@"@NovaDataFinal: {CancEfetivo:yyyy-MM-dd HH:mm:ss} | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                        cmd.ExecuteNonQuery();

                                        LogProcesso.AdicionarLog("UPDATE executado com sucesso",
                                            $@"Registro atualizado | Tabela: PROD_LOC_ARMAZ_VALID | @NovaDataFinal: {CancEfetivo:yyyy-MM-dd HH:mm:ss} | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");
                                    }
                                    catch (Exception ex)
                                    {
                                        PossuiErro = true;

                                        LogProcesso.AdicionarLog("Erro ao executar UPDATE",
                                            $@"Falha na execução | Erro: {ex.Message} | Tabela: PROD_LOC_ARMAZ_VALID | @NovaDataFinal: {DateTime.Now:yyyy-MM-dd HH:mm:ss} | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                    }
                                    finally
                                    {
                                        conexao.desconectar();
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        LogProcesso.AdicionarLog("Execução de DELETE para Tratamento de Agendas",
                                            "Iniciando execução | Tabela: PROD_LOC_ARMAZ_VALID | Operação: DELETE");

                                        LogExec = LogProcesso;
                                        cmd.Connection = conexao.conectar();

                                        cmd.CommandText = @"
                                                DELETE FROM PROD_LOC_ARMAZ_VALID
                                                WHERE ProdCodEstr = @ProdCodEstr
                                                AND DataInicial = @DataInicial 
                                                AND DataFinal = @DataFinal 
                                                AND OrcNum = @OrcNum
                                                AND EmpCod = @EmpCod";

                                        cmd.Parameters.Clear();
                                        cmd.Parameters.AddWithValue("@ProdCodEstr", item.PRODUTO);
                                        cmd.Parameters.AddWithValue("@DataInicial", item.DTINI);
                                        cmd.Parameters.AddWithValue("@DataFinal", item.DTFIM);
                                        cmd.Parameters.AddWithValue("@OrcNum", item.NUMORC);
                                        cmd.Parameters.AddWithValue("@EmpCod", "1.01");

                                        LogProcesso.AdicionarLog("Parâmetros atribuídos ao DELETE",
                                            $@"@ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                        cmd.ExecuteNonQuery();

                                        LogProcesso.AdicionarLog("DELETE executado com sucesso",
                                            $@"Registro removido | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");
                                    }
                                    catch (Exception ex)
                                    {
                                        PossuiErro = true;

                                        LogProcesso.AdicionarLog("Erro ao executar DELETE",
                                            $@"Falha na execução | Erro: {ex.Message} | Tabela: PROD_LOC_ARMAZ_VALID | @ProdCodEstr: {item.PRODUTO} | @DataInicial: {item.DTINI:yyyy-MM-dd} | @DataFinal: {item.DTFIM:yyyy-MM-dd} | @OrcNum: {item.NUMORC} | @EmpCod: 1.01");

                                        LogExec = LogProcesso;
                                    }
                                    finally
                                    {
                                        conexao.desconectar();
                                    }
                                }






                                    try
                                    {
                                        DateTime dataExecucao = DateTime.Now;

                                        LogProcesso.AdicionarLog("Execução de UPDATE para cancelamento de item",
                                            "Iniciando execução | Tabela: U_ITEM_CONTRATO | Operação: UPDATE");

                                        LogExec = LogProcesso;
                                        cmd.Connection = conexao.conectar();

                                        cmd.CommandText = @"
                                            UPDATE U_ITEM_CONTRATO
                                               SET USERGerouCancelamento = 'Sim',
                                                   USERBPAIdCancItem = @ID
                                             WHERE EmpCod = @EmpCod
                                               AND CONTRATONUM = @NUMERO
                                               AND ITCONTRATOSEQ = @Seq";

                                        cmd.Parameters.Clear();
                                        cmd.Parameters.AddWithValue("@ID", contratoModel.BPAId);
                                        cmd.Parameters.AddWithValue("@EmpCod", contratoModel.EmpresaCod);
                                        cmd.Parameters.AddWithValue("@NUMERO", contratoModel.Contrato);
                                        cmd.Parameters.AddWithValue("@Seq", item.SEQ);

                                        LogProcesso.AdicionarLog("Parâmetros atribuídos ao UPDATE",
                                            $@"@ID: {contratoModel.BPAId} | @EmpCod: {contratoModel.EmpresaCod} | @NUMERO: {contratoModel.Contrato} | @Seq: {item.SEQ}");

                                        LogExec = LogProcesso;
                                        cmd.ExecuteNonQuery();

                                        LogProcesso.AdicionarLog("UPDATE executado com sucesso",
                                            $@"Registro atualizado com sucesso | Tabela: U_ITEM_CONTRATO | Contrato: {contratoModel.Contrato} | Seq: {item.SEQ} | Produto: {item.PRODUTO} | Execução: {dataExecucao:yyyy-MM-dd HH:mm:ss}");
                                    }
                                    catch (Exception ex)
                                    {
                                        PossuiErro = true;

                                        LogProcesso.AdicionarLog("Erro ao executar UPDATE",
                                            $@"Falha na execução do UPDATE | Erro: {ex.Message} | Tabela: U_ITEM_CONTRATO | Contrato: {contratoModel.Contrato} | Seq: {item.SEQ} | Produto: {item.PRODUTO} | Execução: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                                        LogExec = LogProcesso;
                                    }
                                    finally
                                    {
                                        conexao.desconectar();
                                    }

                                
                            }

                        }

                    }

                    catch (Exception ex)
                    {
                        var msgErro = $"Erro na execução do Select: {ex.Message}";
                        LogProcesso.AdicionarLog("Erro na busca de itens para exclusão da Agenda.", msgErro);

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


                bool NotificaOperacional = false;
                bool NotificaMarketing = false;
                bool NotificaDigital = false;

                string strNotificacao = "";
                string strLocaisRetirada = "";
                string strMarketing = "";
                string strDigital = "";

                foreach (var geral in listaContratos)
                {
                    // Variável para o bloco Digital
                    bool temDigital = false;
                    string blocoDigital = $"{geral.NUMERO} - {geral.ITENS.FirstOrDefault()?.DESCORC} ({geral.ITENS.FirstOrDefault()?.NUMORC})<br>";

                    // Variável para evitar repetir cabeçalho Marketing
                    bool marketingCabecalhoAdicionado = false;

                    // Percorre os itens para validações Operacional, Digital e Marketing
                    foreach (var item in geral.ITENS)
                    {
                        // Validação Operacional: OSGERADA ou BISEMANA preenchidos
                        if (!string.IsNullOrWhiteSpace(item.OSGERADA))
                        {
                            NotificaOperacional = true;
                            strNotificacao += $"OS: {item.OSGERADA} - {item.BISEMANA} - Local: {item.CodAlt} - {item.NOMEPROD} <br>";
                        }

                        // Validação Digital: MIDIA contém "DIGITAL" e DTFIM > data execução
                        if (!string.IsNullOrEmpty(item.MIDIA) &&
                            item.MIDIA.ToUpper().Contains("DIGITAL") &&
                            item.DTFIM.HasValue &&
                            item.DTFIM.Value.Date > DateTime.Now.Date)
                        {
                            temDigital = true;
                            string dtIni = item.DTINI.HasValue ? item.DTINI.Value.ToString("dd/MM/yyyy") : "";
                            string dtFim = item.DTFIM.HasValue ? item.DTFIM.Value.ToString("dd/MM/yyyy") : "";
                            blocoDigital += $"{item.CodAlt} - {item.NOMEPROD} - Data Inicial: {dtIni} - Data Final: {dtFim}<br>";
                        }

                        // Validação Marketing: MIDIA igual a "Painel Rodoviário" ou "Front Rodoviário" e ValidaCancCTcompleto = true
                        if (ValidaCancCTcompleto && !string.IsNullOrEmpty(item.MIDIA))
                        {
                            string midiaUpper = item.MIDIA.ToUpper();
                            if (midiaUpper == "PAINEL RODOVIÁRIO" || midiaUpper == "FRONT RODOVIÁRIO")
                            {
                                if (!marketingCabecalhoAdicionado)
                                {
                                   
                                    strMarketing += "Itens (Painel Rodoviário e Front Rodoviário):<br>";
                                    marketingCabecalhoAdicionado = true;
                                }

                                NotificaMarketing = true;
                                strMarketing += $"{item.MIDIA} - {item.CodAlt} - {item.NOMEPROD} <br>";
                            }
                        }
                    }

                    // Se houver Digital, acrescenta o bloco à string geral
                    if (temDigital)
                    {
                        NotificaDigital = true;
                        strDigital += blocoDigital + "<br>";
                    }

                    if (geral.OSRETI != null && geral.OSRETI.Count > 0)
                    {
                        NotificaOperacional = true;

                        foreach (var os in geral.OSRETI)
                        {
                            // Busca manual do item relacionado
                            var itemRelacionado = (dynamic)null;

                            foreach (var i in geral.ITENS)
                            {
                                if (i.PRODUTO == os.PRODUTO)
                                {
                                    itemRelacionado = i;
                                    break;
                                }
                            }

                            if (itemRelacionado != null)
                            {
                                strLocaisRetirada += $"{itemRelacionado.CodAlt} - {itemRelacionado.NOMEPROD} <br>";
                            }
                        }
                    }
                }



                NotificaDig = NotificaDigital; // Bool
                NotificaOper = NotificaOperacional; // Bool
                NotificaMark = NotificaMarketing;// Bool
                DadosDig = strDigital ; //String 
                DadosMark = strMarketing; //String 
                DadosOper = strNotificacao; //String 
                DadosOperOS = strLocaisRetirada;  //String 

                //Console.WriteLine("NotificaDig: " + NotificaDigital);
                //Console.WriteLine("NotificaOper: " + NotificaOperacional);
                //Console.WriteLine("NotificaMark: " + NotificaMarketing);
                //Console.WriteLine("DadosDig: " + strDigital);
                //Console.WriteLine("DadosMark: " + strMarketing);
                //Console.WriteLine("DadosOper: " + strNotificacao);
                //Console.WriteLine("DadosOperOS: " + strLocaisRetirada);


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

