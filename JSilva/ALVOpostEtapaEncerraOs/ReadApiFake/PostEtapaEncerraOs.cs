using beew4y.BPA.Essential;
using Newtonsoft.Json;
using AlterOS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using PostPedVenda2;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PostEtapaEncerraOs")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostEtapaEncerraOs")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostEtapaEncerraOs")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostEtapaEncerraOs")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostEtapaEncerraOs")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostEtapaEncerraOs")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostEtapaEncerraOs : IStepTask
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

        [Input(PropertyType.String, "Processo")]
        [Options("Etapa", "Etapa", "Etapa", "Etapa")]
        [Options("Encerramento ", "Encerramento", "Encerramento", "Encerramento")]
        [Translate(Idiom.English, "Processo")]
        [Translate(Idiom.Portuguese, "Processo")]
        [Translate(Idiom.Spanish, "Processo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Processo { get; set; }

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
            string dataRetiradaStr = ""; // Variável para armazenar a data formatada ou string vazia

            LogProcesso.AdicionarLog("Inico de Fluxo",
                    $@"Inicio do preocesso de Etapa tipo - {Processo}");
            LogExec = LogProcesso;


            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };
            try
            {

                using (var client = new HttpClient(httpClientHandler))
                {
                    

                    var Dados = JsonConvert.DeserializeObject<Jsoninfo>(JsonDados);
                    ClassAlvo classAlvo = new ClassAlvo();
                   

                    if (Processo == "Etapa" && Dados.CodigoTipoEtapaProxima == "1.04")

                    {

                        LogProcesso.AdicionarLog("Entrou na Busca para Data Retirada ",
                            $@"Prepara Select para Busca da Data Incial e Final para definição de Data Retirada ");
                        LogExec = LogProcesso;

                        dataRetiradaStr = ""; // Variável para armazenar a data formatada ou string vazia

                        try
                        {
                            DateTime dataAtual = DateTime.Now;
                            DateTime? dataInicial = null;
                            DateTime? dataFinal = null;
                            string midia = string.Empty;
                            string renovacao = string.Empty;
                            DateTime? dataRetirada = null;

                            // Data da colagem que você informou
                            DateTime dataColagem = Convert.ToDateTime(Dados.DataHoraFim);

                            cmd.Connection = conexao.conectar();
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
	                                    TAB1.Tipo, 
	                                    T1.DataInicial AS DataIn,
	                                    T1.DataFinal As DataFim, 
	                                    TAB1.Renovacao
	
                                    FROM (
                                    SELECT T8.EmpCod, T3.ProdCodEstr, T3.ItPedVendaProcNum as OrcNum, T8.PedVendaNum, T3.ItPedVendaProcSeqIt as SeqItemOrig, T3.ItPedVendaSeq, 'PV' as Tipo , 'Não se Aplica'  as Renovacao
                                    FROM PED_VENDA T8
                                    INNER JOIN ITEM_PED_VENDA T3 
                                        ON T3.EmpCod = T8.EmpCod 
	                                    AND T3.PedVendaNum = T8.PedVendaNum
                                       AND T3.ItPedVendaProcMod = 'ORC'

                                    INNER JOIN U_ITEM_PED_VENDA T4 
                                        ON T4.EmpCod = T3.EmpCod 
                                       AND T4.PEDVENDANUM = T3.PEDVENDANUM 
                                       AND T4.ITPEDVENDASEQ = T3.ITPEDVENDASEQ 

                                    union all

                                    --- CONSULTA DO CONTRATO 
                                    SELECT T8.EmpCod, T3.ItContratoProd as ProdCodEstr, T3.OrcNum as OrcNum, T8.ContratoNum, T3.itcontratoseq as SeqItemOrig, T3.itcontratoseq ItPedVendaSeq, 
                                    'CT' as Tipo , T8.CONTRATOTIPOVIGENCIA as Renovacao
                                    FROM CONTRATO T8
                                    INNER JOIN ITEM_CONTRATO T3 ON T8.ContratoNum = T3.ContratoNum AND T8.EmpCod = T3.EmpCod 
                                    INNER JOIN U_ITEM_CONTRATO T4 
                                        ON T4.EmpCod = T3.EmpCod 
                                       AND T4.ContratoNum = T3.ContratoNum 
                                       AND T4.ItContratoSeq = T3.ItContratoSeq 
                                       AND T4.ItContratoVersao = T3.ItContratoVersao
                                       Where 
                                        T8.ContratoPagRec = 'REC'

                                    ) TAB1
                                    INNER JOIN PRODUTO T7 on T7.ProdCodEstr = TAB1.ProdCodEstr
                                    INNER JOIN PROD_LOC_ARMAZ_VALID T1 ON T1.ORCNUM = TAB1.OrcNum AND T1.ProdCodEstr = TAB1.ProdCodEstr and T1.EmpCod = TAB1.EmpCod
                                    INNER JOIN ITEM_ORC T5 ON T5.EmpCod = TAB1.EmpCod AND T5.OrcNum = TAB1.OrcNum AND T5.ProdCodEstr = TAB1.ProdCodEstr and TAB1.SeqItemOrig = T5.ItOrcSeq
                                    INNER JOIN ORCAMENTO T2 ON T2.EmpCod = T5.EmpCod AND T2.OrcNum = T5.OrcNum
                                    WHERE 
                                        TAB1.PedVendaNum = (
                                            SELECT USERDocOrigemFluxo 
                                            FROM U_ORD_SERV 
                                            WHERE EMPCOD = @EmpCod AND ORDSERVNUM = @OrdServNum
                                        )
                                        AND TAB1.ItPedVendaSeq = (
                                            SELECT CAST(USERDocOrigemSeq AS VARCHAR)
                                            FROM U_ORD_SERV 
                                            WHERE EMPCOD = @EmpCod AND ORDSERVNUM = @OrdServNum
                                        )
                                        AND TAB1.EmpCod = @EmpCod

                                            ";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@EmpCod", Dados.EmpCod);
                            cmd.Parameters.AddWithValue("@OrdServNum", Dados.Numero);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {



                                LogProcesso.AdicionarLog("Dentro do Using do Select",
                                    $@"Entrou na Exeução do Select com os dados : EmpCod {Dados.EmpCod }   e  OrdServNum {Dados.Numero}  ");
                                LogExec = LogProcesso;


                                while (reader.Read())
                                {
                                    if (!reader.IsDBNull(reader.GetOrdinal("DataIn")))
                                        dataInicial = reader.GetDateTime(reader.GetOrdinal("DataIn"));

                                    if (!reader.IsDBNull(reader.GetOrdinal("DataFim")))
                                        dataFinal = reader.GetDateTime(reader.GetOrdinal("DataFim"));

                                    if (!reader.IsDBNull(reader.GetOrdinal("MIDIA")))
                                        midia = reader.GetString(reader.GetOrdinal("MIDIA")).ToUpper().Trim();

                                    if (!reader.IsDBNull(reader.GetOrdinal("Renovacao")))
                                        renovacao = reader.GetString(reader.GetOrdinal("Renovacao")).ToUpper().Trim();

                                    if (renovacao == "DETERMINADA")
                                    {
                                        if (midia == "OUTDOOR" && dataInicial.HasValue)
                                        {
                                            int diaColagem = dataColagem.Day;

                                            if (diaColagem <= 3)
                                            {
                                                if (diaColagem == 1)
                                                {
                                                    dataRetirada = new DateTime(dataColagem.Year, dataColagem.Month, 14);
                                                }
                                                else
                                                {
                                                    dataRetirada = new DateTime(dataColagem.Year, dataColagem.Month, 14).AddDays(3);
                                                }
                                            }
                                            else
                                            {
                                                dataRetirada = new DateTime(dataColagem.Year, dataColagem.Month, 14).AddDays(3);
                                            }
                                        }
                                        else if (dataFinal.HasValue)
                                        {
                                            dataRetirada = dataFinal.Value.AddDays(1);
                                        }
                                        else
                                        {
                                            // Caso não tenha dataFinal, definir como null para garantir o tratamento abaixo
                                            dataRetirada = null;
                                        }

                                        // Formata a data no padrão ISO 8601 se não for nulo, senão string vazia
                                        dataRetiradaStr = dataRetirada.HasValue
                                            ? dataRetirada.Value.ToString("yyyy-MM-ddTHH:mm:ss")
                                            : "";
                                    }
                                    else
                                    {
                                        // Para renovação indeterminada, define string vazia
                                        dataRetiradaStr = "";
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            dataRetiradaStr = ""; // Em caso de erro, string vazia

                            string mensagemErro = "Erro na execução busca de dados Select ";

                            LogProcesso.AdicionarLog(mensagemErro, ex.Message);
                            LogExec = LogProcesso;

                        }
                        finally
                        {
                            conexao.desconectar();
                        }

                    }

                    client.Timeout = TimeSpan.FromMinutes(5);
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);

                    

                    classAlvo.EtapaOrdServChildList = new List<LiEtapaOrdServChildList>();
                    var etapa = new LiEtapaOrdServChildList
                    {
                        CodigoEmpresaFilial = Dados.EmpCod,
                        NumeroOrdServ = Dados.Numero,
                        CodigoUsuario = Dados.CodigoUsuario,
                        CodigoTipoEtapa = Dados.CodigoTipoEtapa,
                        CodigoTipoEtapaProxima = Dados.CodigoTipoEtapaProxima,
                        DataHoraInicial = Dados.DataHoraInicial,
                        DataHoraFim = Dados.DataHoraFim,
                        Tempo = Dados.DataHoraFim,
                        CodigoLocArmaz = Dados.CodigoLocArmaz
                    };
                    classAlvo.EtapaOrdServChildList.Add(etapa);

                    classAlvo.CodigoEmpresaFilial = Dados.EmpCod;
                    classAlvo.Numero = Dados.Numero;
                    classAlvo.CodigoEntidade = Dados.CodigoEntidade;
                    classAlvo.CodigoFuncionario = Dados.CodigoFuncionario;
                    classAlvo.DataRetirada = !string.IsNullOrWhiteSpace(dataRetiradaStr) ? dataRetiradaStr : null;

                    var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });

                    LogProcesso.AdicionarLog("Execução do API",
                                   $@"Json utilizado na API {json}  ");
                    LogExec = LogProcesso;


                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                    var result = client.PostAsync(Url, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;
                    Result = result;
                    TemRegistro = true;
                    Success = false;
                    dynamic testex = JsonConvert.DeserializeObject(content);
                    Message = testex.FriendlyInnerExceptionMessage;

                    string RetornoUpdate = "";
                    
                    if (Processo == "Encerramento")
                    {


                        LogProcesso.AdicionarLog("Execução do Processo == \"Encerramento\" ",
                                       $@"Entou no processo de Encerramento da Ordem");
                        LogExec = LogProcesso;


                        cmd.Connection = conexao.conectar();
                        cmd.CommandText = "update ORD_SERV "
                            + "set OrdServDataEncer = @DataEncerramento"
                        + " where OrdServNum = @OrdNum"
                        + " And EmpCod = @EmpCod";
                        cmd.Parameters.Add("@DataEncerramento", SqlDbType.VarChar);
                        cmd.Parameters["@DataEncerramento"].Value = Dados.DataHoraFim;
                        cmd.Parameters.Add("@OrdNum", SqlDbType.VarChar);
                        cmd.Parameters["@OrdNum"].Value = Dados.Numero;
                        cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                        cmd.Parameters["@EmpCod"].Value = Dados.EmpCod;
                        SqlDataReader retorno = cmd.ExecuteReader();

                        RetornoUpdate = retorno.ToString();
                        conexao.desconectar();
                    }
                    if (Message != null)
                    {


                        LogProcesso.AdicionarLog("Erro no processo  ",
                                       $@"Erro na execução  - {Message} ");
                        LogExec = LogProcesso;


                        Message = testex.Message;
                        if (Processo == "Encerramento")
                        {
                            Message = Message + RetornoUpdate;


                            LogProcesso.AdicionarLog("Erro no processo  ",
                                           $@"Erro na execução  - {Message} ");
                            LogExec = LogProcesso;


                        }
                    }
                    else
                    {
                        Success = true;
                        TemRegistro = false;
                        if (Processo == "Encerramento")
                        {
                            Message = RetornoUpdate;
                        }

                        LogProcesso.AdicionarLog("Sucesso  no processo  ",
                                       $@"Fim de fluxo ");
                        LogExec = LogProcesso;



                    }
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;


                LogProcesso.AdicionarLog("Erro Critico   no processo  Success = false;  ",
                               $@"Mensagem de Erro  : {Message} ");
                LogExec = LogProcesso;

            }
        }
    }
}