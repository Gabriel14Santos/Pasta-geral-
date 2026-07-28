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
    [Description(Idiom.English, "Inserting api ALVO ListaItensCTTratada")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO ListaItensCTTratada")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO ListaItensCTTratada")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO ListaItensCTTratada")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO ListaItensCTTratada")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO ListaItensCTTratada")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ListaItensCTTratada : IStepTask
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

        [Output(PropertyType.Object, "ListInclusao")]
        [Translate(Idiom.English, "ListInclusao")]
        [Translate(Idiom.Portuguese, "ListInclusao")]
        [Translate(Idiom.Spanish, "ListInclusao")]
        public object ListInclusao { get; set; }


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
                JsonEntrada dados = JsonConvert.DeserializeObject<JsonEntrada>(JsonContrato);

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
                    $@"Início do processo com inclusão de segurança de dados do Contrato na U_ITEM_CONTRATO.");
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
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = $@" SELECT 
                            C.EmpCod AS EMPRESA,
                            C.ContratoNum AS NUMERO,
                            C.TipoContratoCod AS TIPO,
	                        C.ContratoStat AS CODSTATU , 
                            I.ItContratoProd AS PRODUTO,
	                        I.ItContratoSeq AS SEQITEM,
	                        P.ProdCodAlt AS CodAlt,
	                        P.ProdTipoMidia AS MIDIA , 
                            'CT' AS ORIGEM, 
	                        V.DataInicial AS DataIni
                        FROM 
                            CONTRATO C
                        INNER JOIN 
                            ITEM_CONTRATO I ON C.EmpCod = I.EmpCod AND C.ContratoNum = I.ContratoNum
                        INNER JOIN 
                            PRODUTO P ON I.ItContratoProd = P.ProdCodEstr
                        LEFT JOIN 
                        PROD_LOC_ARMAZ_VALID  V  ON  V.Orcnum = I.Orcnum and V.ProdCodEstr = I.ItContratoProd
                        INNER JOIN 
                         U_ITEM_CONTRATO U  ON I.EmpCod = U.EMPCOD  AND I.ContratoNum = U.CONTRATONUM  AND I.ITCONTRATOSEQ = U.ITCONTRATOSEQ AND I.ITCONTRATOVERSAO = U.ITCONTRATOVERSAO  

                        WHERE 
		                        C.ContratoNum = @ContratoNum	 
	                        AND C.EmpCod = @VEmpCod
	                        AND C.ContratoPagRec = @ContratoTipo
	                        AND (
							 ( C.ContratoPagRec = 'REC' AND (U.USERGerouOrdenServ <> 'Sim' OR U.USERGerouOrdenServ IS NULL))
							 OR
							 ( C.ContratoPagRec = 'PAG' AND C.ContratoStat = 'Suspenso' AND (U.USERGerouOrdenServEstrut = 'Não' OR U.USERGerouOrdenServEstrut IS NULL))
							 OR
							 ( C.ContratoPagRec = 'PAG' AND C.ContratoStat = 'Cancelado' AND U.USERGerouOrdenServEstrut = 'Sim'))

                            

                            ";

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@VEmpCod", dados.EmpresaCod);
                    cmd.Parameters.AddWithValue("@ContratoNum", dados.Contrato);
                    cmd.Parameters.AddWithValue("@ContratoTipo", dados.Tipo);
                    List<JsonDado> ListProd = new List<JsonDado>();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var gruposInseridos = new HashSet<string>();

                        while (reader.Read())
                        {
                            string usuario = "RIOSOFT";
                            // Pegando os 6 primeiros dígitos do ProdCodEstr
                            string prodCodEstr = reader["PRODUTO"]?.ToString() ?? "";
                            string primeirosSeisDigitos = prodCodEstr.Length >= 6 ? prodCodEstr.Substring(0, 6) : "";
                            
                            DateTime dataInicial;

                            // Verifica se o campo está nulo ou vazio antes de converter
                            if (reader["DataIni"] != DBNull.Value && !string.IsNullOrWhiteSpace(reader["DataIni"].ToString()))
                            {
                                dataInicial = Convert.ToDateTime(reader["DataIni"]);
                            }
                            else
                            {
                                dataInicial = new DateTime(1999, 1, 1);
                            }

                            // Verifica se os 6 primeiros dígitos são "01.023", e se sim, ignora o item
                            if (primeirosSeisDigitos == "01.023")
                                continue;

                            string midia = reader["MIDIA"]?.ToString()?.ToUpperInvariant() ?? "";
                            string contratoTipo = reader["TIPO"]?.ToString() ?? "";
                            string status = reader["CODSTATU"]?.ToString()?.ToUpperInvariant() ?? "";
                            string codAlt = reader["CodAlt"]?.ToString() ?? "";
                            string tipo = "";
                            string seq = "";
                            seq = reader["SEQITEM"].ToString();

                            bool isMidiaDigital = midia.Contains("DIGITAL");
                            bool isEstrutura = status == "SUSPENSO" && dados.Tipo == "PAG" && contratoTipo == "007";
                            bool isEstruturaCanc = status == "CANCELADO" && dados.Tipo == "PAG" && contratoTipo == "007";
                            bool isInstalacao = (status == "SUSPENSO" || status == "ATIVO") && dados.Tipo == "REC";

                            // Identifica o grupo (parte antes do ponto)
                            string grupo = codAlt.Contains('.') ? codAlt.Split('.')[0] : codAlt;

                            // Regra para tipo
                            if (isMidiaDigital)
                            {
                                if (isEstrutura)
                                {
                                    tipo = "019"; // ESTRUTURA MÍDIA DIGITAL
                                    seq = "9998";
                                    usuario = "PRODUCAO1";
                                }

                                else
                                {
                                    tipo = "015"; // MÍDIA DIGITAL
                                    usuario = "DIGITAL1";
                                }
                               
                            }
                                   
                            else
                            {
                                if (isEstrutura)
                                {
                                    tipo = "004"; // INSTALAÇÃO DE ESTRUTURA
                                    seq = "9998";
                                    usuario = "PRODUCAO1";
                                }
                                else
                                   tipo = reader["EMPRESA"].ToString() == "1.01" ? "001" : "004"; // INSTALAÇÃO padrão

                                if (tipo == "001" && (midia == "Mobiliário Estático" || midia == "Outdoor"))
                                {
                                    usuario = "OPERACIONAL1";
                                }
                                else if (tipo == "001" && (midia != "Mobiliário Estático" || midia != "Outdoor"))
                                {
                                    usuario = "PRODUCAO1";
                                }
                            }

                            if (isEstruturaCanc)
                            {
                                tipo = "005";
                                seq = "9999";
                                usuario = "PRODUCAO1";
                            }


                            // Regras de inclusão
                            if (isMidiaDigital && dados.Tipo == "PAG")
                            {
                                if (gruposInseridos.Contains(grupo))
                                    continue; // Já adicionou um item deste grupo
                                gruposInseridos.Add(grupo);
                            }
                            if (dados.Tipo == "REC" && !(dataInicial >= DateTime.Today.AddDays(-7) && dataInicial <= DateTime.Today.AddDays(21)))
                            {
                                continue; // Ignora o item, pois está fora do intervalo válido para REC
                            }

                            // Criação do objeto JsonDado
                            JsonDado item = new JsonDado
                            {
                                EMPRESA = reader["EMPRESA"].ToString(),
                                NUMERO = reader["NUMERO"].ToString(),
                                USUARIO = usuario,
                                TIPO = tipo,
                                PRODUTO = reader["PRODUTO"].ToString(),
                                SEQ = seq,
                                ORIGEM = "CT"
                            };

                            ListProd.Add(item);
                        }
                        ListInclusao = ListProd;
                    }

                    //Console.WriteLine("==== LISTA DE PRODUTOS PARA ENVIO ====");

                    //foreach (var item in ListProd)
                    //{
                    //    Console.WriteLine("-------------");
                    //    Console.WriteLine($"EMPRESA : {item.EMPRESA}");
                    //    Console.WriteLine($"NUMERO  : {item.NUMERO}");
                    //    Console.WriteLine($"USUÁRIO : {item.USUARIO}");
                    //    Console.WriteLine($"TIPO    : {item.TIPO}");
                    //    Console.WriteLine($"PRODUTO : {item.PRODUTO}");

                    //    Console.WriteLine($"SEQ     : {item.SEQ}");
                    //    Console.WriteLine($"ORIGEM  : {item.ORIGEM}");
                    //}
                    //Console.WriteLine("======================================");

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

