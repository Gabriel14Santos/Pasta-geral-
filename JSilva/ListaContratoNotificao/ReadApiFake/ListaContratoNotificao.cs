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
using System.Reflection.Metadata;
using System.Text.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO ListaContratoNotificao")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO ListaContratoNotificao")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO ListaContratoNotificao")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO ListaContratoNotificao")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO ListaContratoNotificao")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO ListaContratoNotificao")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ListaContratoNotificao : IStepTask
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


        //[Input(PropertyType.String, "JsonContrato")]
        //[Translate(Idiom.English, "JsonContrato")]
        //[Translate(Idiom.Portuguese, "JsonContrato")]
        //[Translate(Idiom.Spanish, "JsonContrato")]
        //[beew4y.BPA.Essential.Required]
        //[beew4y.BPA.Essential.Order(1)]
        //public string JsonContrato { get; set; }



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

        [Output(PropertyType.Object, "ListNotificao")]
        [Translate(Idiom.English, "ListNotificao")]
        [Translate(Idiom.Portuguese, "ListNotificao")]
        [Translate(Idiom.Spanish, "ListNotificao")]
        public object ListNotificao { get; set; }


        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }

        #endregion




        public void Execute(dynamic bo)
        {

            string FormatarCpfCnpj(string valor)
            {
                if(string.IsNullOrWhiteSpace(valor))
        return "Doc. não informado";

                string numeros = new string(valor.Where(char.IsDigit).ToArray());

                if (numeros.Length == 11) // CPF
                    return Convert.ToUInt64(numeros).ToString(@"000\.000\.000\-00");

                if (numeros.Length == 14) // CNPJ
                    return Convert.ToUInt64(numeros).ToString(@"00\.000\.000\/0000\-00");

                return valor; // Se não for CPF nem CNPJ, retorna original
            }

            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();

            ListaContratos ListaSaida = new ListaContratos();

            ListNotificao = ListaSaida;
            try
            {
                LogProcesso.AdicionarLog("Execução de insert",
                     $@"Início do processo com inclusão de segurança de dados com INSERT.");
                LogExec = LogProcesso;

                try
                {

                    LogProcesso.AdicionarLog("Execução de insert",
                    $@"inclusão de segurança de dados do Contrato na U_Contrato.");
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
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                   
                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                     cmd.CommandText = $@" SELECT 
                                C.ContratoNum,
                                C.ContratoTipoVigencia,
                                ISNULL(CC.CONTRATONOME, 'Sem Descrição') AS ContratoNome,
                                ISNULL(O.OrcDescr, 'Orçamento Não localizado') AS OrcamentoDescricao, 
                               CASE 
                                WHEN LTRIM(RTRIM(ISNULL(E.EntNomeFant, ''))) <> '' THEN E.EntNomeFant
                                ELSE E.EntNome
                                 END AS NomeEntidade,
                               E.EntCpfCgc,

                                PPC.ParcPagContratoDataVenc AS DataUltParc,
                                PPC.ParcPagContratoVal AS ValorUltParc,

                                C.ContratoValorAtual
                            FROM CONTRATO C
                            INNER JOIN U_CONTRATO UC ON C.EmpCod = UC.EmpCod AND C.ContratoNum = UC.ContratoNum
                            INNER JOIN CONTRATO1 CC ON CC.EmpCod = C.EmpCod AND CC.ContratoNum = C.ContratoNum
                            INNER JOIN ITEM_CONTRATO IC ON C.EmpCod = IC.EmpCod AND IC.ContratoNum = C.ContratoNum AND IC.ItContratoSeq = 1
                            INNER JOIN ENTIDADE E ON C.EntCod = E.EntCod
                            LEFT JOIN ORCAMENTO O ON C.EmpCod = O.EmpCod AND IC.OrcNum = O.OrcNum

                            OUTER APPLY (
                                SELECT TOP 1 ParcPagContratoDataVenc, ParcPagContratoVal
                                FROM PARC_PAG_CONTRATO 
                                WHERE ContratoNum = C.ContratoNum AND EmpCod = C.EmpCod
                                ORDER BY ParcPagContratoSeq DESC
                            ) PPC

                            WHERE C.ContratoStat = 'Ativo'
                              AND C.ContratoPagRec = 'REC'
                              AND C.ContratoVigDataProrrog <= DATEADD(DAY, 90, GETDATE())
                              AND ISNULL(UC.USERGeraNotificacao, '') <> 'NÃO'
                              AND (
                                    UC.USERDataNotificacaoEmail IS NULL 
                                    OR UC.USERDataNotificacaoEmail <= DATEADD(DAY, -30, GETDATE())
                                  )
                              AND C.EmpCod = '1.01' 

                            ";




                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var gruposInseridos = new HashSet<string>();

                        while (reader.Read())
                        {
                            string numeroContrato = reader["ContratoNum"].ToString();

                            if (!gruposInseridos.Contains(numeroContrato))
                            {
                                var contratoRec = new ContratoRec
                                {
                                    NumeroCT = numeroContrato,
                                    TipoCT = reader["ContratoTipoVigencia"]?.ToString(),
                                    DescricaoCT = reader["ContratoNome"]?.ToString(),
                                    DescricaoORC = reader["OrcamentoDescricao"]?.ToString(),
                                    EntidadeNome = reader["NomeEntidade"]?.ToString(),
                                    Doc = FormatarCpfCnpj(reader["EntCpfCgc"]?.ToString()),
                                    DataUltimaParcela = reader["DataUltParc"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["DataUltParc"]).ToString("dd/MM/yyyy")
                                    : "Data não informada",
                                    ValorUltimaParcela = reader["ValorUltParc"] != DBNull.Value
                                        ? $"R$ {Convert.ToDecimal(reader["ValorUltParc"]):N2}"
                                        : "R$ 0,00",

                                    ValorTotal = reader["ContratoValorAtual"] != DBNull.Value
                                        ? $"R$ {Convert.ToDecimal(reader["ContratoValorAtual"]):N2}"
                                        : "R$ 0,00"
                                };

                                ListaSaida.REC.Add(contratoRec);
                                gruposInseridos.Add(numeroContrato);
                            }
                        }
                    }
                    ListNotificao = ListaSaida;

                }
                catch (Exception ex)
                {
                    var msgErro = $"Erro na execução do Select CT REC: {ex.Message}";
                    LogProcesso.AdicionarLog("Erro na busca ", msgErro);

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


                try
                {
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = $@"SELECT 
                                C.ContratoNum,
                                C.ContratoTipoVigencia,
                                ISNULL(CC.CONTRATONOME, 'Sem Descrição') AS ContratoNome,
                                CASE 
                                    WHEN LTRIM(RTRIM(ISNULL(E.EntNomeFant, ''))) <> '' THEN E.EntNomeFant 
                                    ELSE E.EntNome 
                                END AS NomeEntidade,
                                E.EntCpfCgc,

                                PPC.ParcPagContratoDataVenc AS DataUltParc,
                                PPC.ParcPagContratoVal AS ValorUltParc,
								C.ContratoValorAtual, 
								C.CONTRATODATAPROXAJUSTE
                            FROM CONTRATO C
                            INNER JOIN U_CONTRATO UC ON C.EmpCod = UC.EmpCod AND C.ContratoNum = UC.ContratoNum
                            INNER JOIN CONTRATO1 CC ON CC.EmpCod = C.EmpCod AND CC.ContratoNum = C.ContratoNum
                            INNER JOIN ENTIDADE E ON C.EntCod = E.EntCod
                            OUTER APPLY (
                                SELECT TOP 1 ParcPagContratoDataVenc, ParcPagContratoVal
                                FROM PARC_PAG_CONTRATO 
                                WHERE ContratoNum = C.ContratoNum AND EmpCod = C.EmpCod
                                ORDER BY ParcPagContratoSeq DESC
                            ) PPC

                            WHERE C.ContratoStat = 'Ativo'
                              AND C.ContratoPagRec = 'PAG'
                              AND ISNULL(C.CONTRATODATAPROXAJUSTE,C.ContratoVigDataProrrog) <= DATEADD(DAY, 30, GETDATE())
                              AND ISNULL(UC.USERGeraNotificacao, '') <> 'NÃO'
                              AND (
                                    UC.USERDataNotificacaoEmail IS NULL 
                                    OR UC.USERDataNotificacaoEmail <= DATEADD(DAY, -30, GETDATE())
                                  )
                              AND C.EmpCod = '1.01' 



                            ";



                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var contratosPagInseridos = new HashSet<string>();

                        while (reader.Read())
                        {
                            string numeroContrato = reader["ContratoNum"].ToString();

                            if (!contratosPagInseridos.Contains(numeroContrato))
                            {
                                var contratoPag = new ContratoPag
                                {
                                    NumeroCT = numeroContrato,
                                    DescricaoCT = reader["ContratoNome"]?.ToString(),
                                    EntidadeNome = reader["NomeEntidade"]?.ToString(),
                                    Doc = FormatarCpfCnpj(reader["EntCpfCgc"]?.ToString()),
                                    ValorTotal = reader["ContratoValorAtual"] != DBNull.Value
                                        ? $"R$ {Convert.ToDecimal(reader["ContratoValorAtual"]):N2}"
                                        : "R$ 0,00",
                                    DataUltimaParcela = reader["DataUltParc"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["DataUltParc"]).ToString("dd/MM/yyyy")
                                    : "Data não informada",
                                    ValorUltimaParcela = reader["ValorUltParc"] != DBNull.Value
                                        ? $"R$ {Convert.ToDecimal(reader["ValorUltParc"]):N2}"
                                        : "R$ 0,00",


                                    DataReajusteProximo = reader["CONTRATODATAPROXAJUSTE"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["CONTRATODATAPROXAJUSTE"]).ToString("dd/MM/yyyy")
                                        : "Não informado"
                                };

                                ListaSaida.PAG.Add(contratoPag);
                                contratosPagInseridos.Add(numeroContrato);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    var msgErro = $"Erro na execução do Select CT PAG : {ex.Message}";
                    LogProcesso.AdicionarLog("Erro na busca ", msgErro);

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


                ListNotificao = ListaSaida;

                    List<string> listaNumerosContrato = new List<string>();

                    // Adicionando números dos contratos REC
                    if (ListaSaida.REC != null)
                    {
                        foreach (var contrato in ListaSaida.REC)
                        {
                            if (!string.IsNullOrEmpty(contrato.NumeroCT) && !listaNumerosContrato.Contains(contrato.NumeroCT))
                            {
                                listaNumerosContrato.Add(contrato.NumeroCT);
                            }
                        }
                    }

                    // Adicionando números dos contratos PAG
                    if (ListaSaida.PAG != null)
                    {
                        foreach (var contrato in ListaSaida.PAG)
                        {
                            if (!string.IsNullOrEmpty(contrato.NumeroCT) && !listaNumerosContrato.Contains(contrato.NumeroCT))
                            {
                                listaNumerosContrato.Add(contrato.NumeroCT);
                            }
                        }
                    }


                //Console.WriteLine("==== LISTA DE CONTRATOS REC ====");

                //foreach (var item in ListaSaida.REC)
                //{
                //    Console.WriteLine("-------------");
                //    Console.WriteLine($"NUMERO CT          : {item.NumeroCT}");
                //    Console.WriteLine($"TIPO CONTRATO      : {item.TipoCT}");
                //    Console.WriteLine($"DESCRIÇÃO CONTRATO : {item.DescricaoCT}");
                //    Console.WriteLine($"DESCRIÇÃO ORÇAMENTO: {item.DescricaoORC}");
                //    Console.WriteLine($"ENTIDADE           : {item.EntidadeNome}");
                //    Console.WriteLine($"DOC                : {item.Doc}");
                //    Console.WriteLine($"VALOR TOTAL        : {item.ValorTotal}");
                //    Console.WriteLine($"DATA ÚLTIMA PARCELA: {item.DataUltimaParcela}");
                //    Console.WriteLine($"VALOR ÚLT. PARCELA : {item.ValorUltimaParcela}");
                //}
                //Console.WriteLine("================================\n");

                //Console.WriteLine("==== LISTA DE CONTRATOS PAG ====");

                //foreach (var item in ListaSaida.PAG)
                //{
                //    Console.WriteLine("-------------");
                //    Console.WriteLine($"NUMERO CT          : {item.NumeroCT}");
                //    Console.WriteLine($"DESCRIÇÃO CONTRATO : {item.DescricaoCT}");
                //    Console.WriteLine($"ENTIDADE           : {item.EntidadeNome}");
                //    Console.WriteLine($"DOC                : {item.Doc}");
                //    Console.WriteLine($"VALOR TOTAL        : {item.ValorTotal}");
                //    Console.WriteLine($"DATA ÚLTIMA PARCELA: {item.DataUltimaParcela}");
                //    Console.WriteLine($"VALOR ÚLT. PARCELA : {item.ValorUltimaParcela}");
                //    Console.WriteLine($"DATA REAJ. PRÓXIMO : {item.DataReajusteProximo}");
                //}
                //Console.WriteLine("================================");




                try
                {
                        conexao.desconectar();
                        cmd.Connection = conexao.conectar();
                        cmd.CommandType = CommandType.Text;

                        DateTime dataAtual = DateTime.Today;

                        foreach (var numeroContrato in listaNumerosContrato)
                        {
                            cmd.Parameters.Clear();

                            cmd.CommandText = @"
                                UPDATE U_CONTRATO
                                SET USERDataNotificacaoEmail = @dataAtual
                                WHERE EMPCOD = '1.01' 
                                AND ContratoNum = @numeroContrato
                            ";

                            cmd.Parameters.AddWithValue("@dataAtual", dataAtual);
                            cmd.Parameters.AddWithValue("@numeroContrato", numeroContrato);

                            int linhasAfetadas = cmd.ExecuteNonQuery();
                            LogProcesso.AdicionarLog("Execução do Update " , $"Contrato {numeroContrato} atualizado. Linhas afetadas: {linhasAfetadas}");
                        }
                    }

                    catch (Exception ex)
                    {
                        var msgErro = $"Erro na execução do Update: {ex.Message}";
                        LogProcesso.AdicionarLog("Erro na busca ", msgErro);

                        LogExec = LogProcesso;
                        PossuiErro = true;
                        Success = false;
                        Message = msgErro;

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

