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



namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO ListaItensInclusOS")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO ListaItensInclusOS")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO ListaItensInclusOS")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO ListaItensInclusOS")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO ListaItensInclusOS")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO ListaItensInclusOS")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ListaItensInclusOS : IStepTask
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

        [Output(PropertyType.Object, "ListInclusao")]
        [Translate(Idiom.English, "ListInclusao")]
        [Translate(Idiom.Portuguese, "ListInclusao")]
        [Translate(Idiom.Spanish, "ListInclusao")]
        public object ListInclusao { get; set; }

        [Output(PropertyType.Object, "DadosComp")]
        [Translate(Idiom.English, "DadosComp")]
        [Translate(Idiom.Portuguese, "DadosComp")]
        [Translate(Idiom.Spanish, "DadosComp")]
        public object DadosComp { get; set; }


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
                    $@" inclusão de segurança de dados do Item_PedVenda na U_PedVenda.");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"INSERT INTO U_PED_VENDA(EMPCOD, PEDVENDANUM)  
                                    SELECT P.EMPCOD, P.PEDVENDANUM  
                                    FROM PED_VENDA P  
                                    LEFT JOIN U_PED_VENDA U  
                                        ON P.EmpCod = U.EMPCOD  
                                        AND P.PedVendaNum = U.PedVendaNum  
                                    WHERE U.PedVendaNum IS NULL;";

                    cmd.ExecuteNonQuery();
                }



                catch (Exception ex) // Captura erros na configuração da conexão/comando
                {
                    string mensagemErro = "Erro na execução do insert de Contrato em U_PedVenda.";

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
                    $@" inclusão de segurança de dados do Contrato na U_ITEM_PED_VENDA.");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"
                                     INSERT INTO U_ITEM_PED_VENDA(EMPCOD, PEDVENDANUM,ITPEDVENDASEQ)  
                                     SELECT I.EMPCOD, I.PEDVENDANUM , I.ITPEDVENDASEQ 
                                     FROM ITEM_PED_VENDA I 
                                     LEFT JOIN U_ITEM_PED_VENDA U  
                                         ON I.EmpCod = U.EMPCOD   
                                                        AND I.PEDVENDANUM = U.PEDVENDANUM 
					                                    AND I.ITPEDVENDASEQ = U.ITPEDVENDASEQ
					                                    WHERE U.PEDVENDANUM IS NULL";

                    cmd.ExecuteNonQuery();
                }

                catch (Exception ex) // Captura erros na configuração da conexão/comando
                {
                    string mensagemErro = "Erro na execução do insert de pedido em U_ITEM_PED_VENDA.";

                    LogProcesso.AdicionarLog(mensagemErro, ex.Message);
                    LogExec = LogProcesso;

                    throw new Exception("Erro no processo de inserção de pedido.", ex); // Mantém a rastreabilidade da exceção original
                }
                finally
                {
                    conexao.desconectar();
                }


                try
                {
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    DateTime dataAtual = DateTime.Today; // Equivalente a CAST(GETDATE() AS DATE)
                    DateTime dataRetroativa = dataAtual.AddDays(-7); // DATEADD(DAY, -7, @DataAtual)
                    DateTime dataFutura = dataAtual.AddDays(21);     // DATEADD(DAY, 21, @DataAtual)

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
	                        TAB1.Tipo
                        FROM (
                        SELECT T8.EmpCod, T3.ProdCodEstr, T3.ItPedVendaProcNum as OrcNum, T8.PedVendaNum, T3.ItPedVendaProcSeqIt as SeqItemOrig, T3.ItPedVendaSeq, 'PV' as Tipo 
                        FROM PED_VENDA T8
                        INNER JOIN ITEM_PED_VENDA T3 
                            ON T3.EmpCod = T8.EmpCod 
	                        AND T3.PedVendaNum = T8.PedVendaNum
                           AND T3.ItPedVendaProcMod = 'ORC'

                        INNER JOIN U_ITEM_PED_VENDA T4 
                            ON T4.EmpCod = T3.EmpCod 
                           AND T4.PEDVENDANUM = T3.PEDVENDANUM 
                           AND T4.ITPEDVENDASEQ = T3.ITPEDVENDASEQ 
                           AND ISNULL(T4.USERGerouOrdenServ, 'Não') <> 'Sim'
                        WHERE T8.StatPedVendaCod  in ( '03', '04', '07', '08' )
                        union all

                        --- CONSULTA DO CONTRATO 
                        SELECT T8.EmpCod, T3.ItContratoProd as ProdCodEstr, T3.OrcNum as OrcNum, T8.ContratoNum, T3.itcontratoseq as SeqItemOrig, T3.itcontratoseq ItPedVendaSeq, 
                        'CT' as Tipo 
                        FROM CONTRATO T8
                        INNER JOIN ITEM_CONTRATO T3 ON T8.ContratoNum = T3.ContratoNum AND T8.EmpCod = T3.EmpCod 	AND T3.ItContratoStat = 'Ativo'
                        INNER JOIN U_ITEM_CONTRATO T4 
                            ON T4.EmpCod = T3.EmpCod 
                           AND T4.ContratoNum = T3.ContratoNum 
                           AND T4.ItContratoSeq = T3.ItContratoSeq 
                           AND T4.ItContratoVersao = T3.ItContratoVersao
                           AND ISNULL(T4.USERGerouOrdenServ, 'Não') <> 'Sim'
                        WHERE 	
	                        T8.ContratoStat = 'Ativo' AND T8.ContratoPagRec = 'REC'

                        ) TAB1
                        INNER JOIN PRODUTO T7 on T7.ProdCodEstr = TAB1.ProdCodEstr
                        INNER JOIN PROD_LOC_ARMAZ_VALID T1 ON T1.ORCNUM = TAB1.OrcNum AND T1.ProdCodEstr = TAB1.ProdCodEstr and T1.EmpCod = TAB1.EmpCod
                        INNER JOIN ITEM_ORC T5 ON T5.EmpCod = TAB1.EmpCod AND T5.OrcNum = TAB1.OrcNum AND T5.ProdCodEstr = TAB1.ProdCodEstr and TAB1.SeqItemOrig = T5.ItOrcSeq
                        INNER JOIN ORCAMENTO T2 ON T2.EmpCod = T5.EmpCod AND T2.OrcNum = T5.OrcNum
                        WHERE
                            T1.DataInicial >= @DataRetroativa
                            AND T1.DataInicial <= @DataFutura

                            ";

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@DataRetroativa", dataRetroativa);
                    cmd.Parameters.AddWithValue("@DataFutura", dataFutura);

                    List<JsonDado> ListProd = new List<JsonDado>();
                    List<Documento> documentos = new List<Documento>();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var gruposInseridos = new HashSet<string>();

                        while (reader.Read())
                        {


                            string usuario = "RIOSOFT";
                            string midia = reader["MIDIA"]?.ToString()?.ToUpperInvariant() ?? "";
                            string OrigTipo = reader["TIPO"]?.ToString() ?? "";

                            //string codAlt = reader["CodAlt"]?.ToString() ?? "";
                            string tipo = "";
                            string seq = "";
                            seq = reader["SEQ"].ToString();

                            bool isMidiaDigital = midia.Contains("DIGITAL");


                            // Regra para tipo
                            if (isMidiaDigital)
                            {
                                tipo = "015"; // MÍDIA DIGITAL
                                usuario = "DIGITAL1";

                            }
                            else
                            {

                                tipo = "001"; //INSTALAÇÂO

                                if (midia == "Mobiliário Estático" || midia == "Outdoor")
                                {
                                    usuario = "OPERACIONAL1";
                                }
                                else if (midia != "")
                                {
                                    usuario = "PRODUCAO1";

                                }

                            }

                            // Criação do objeto JsonDado
                            JsonDado item = new JsonDado
                            {
                                EMPRESA = "1.01",
                                NUMERO = reader["NUMERO"].ToString(),
                                USUARIO = usuario,
                                TIPO = tipo,
                                PRODUTO = reader["PRODUTO"].ToString(),
                                SEQ = seq,
                                ORIGEM = OrigTipo
                            };

                            ListProd.Add(item);


                            string numero = reader["NUMERO"]?.ToString();
                            string descOrc = reader["DESCORC"]?.ToString();
                            string codAlt = reader["CodAlt"]?.ToString();
                            

                            if (string.IsNullOrWhiteSpace(numero) || string.IsNullOrWhiteSpace(descOrc) || string.IsNullOrWhiteSpace(codAlt) || string.IsNullOrWhiteSpace(midia))
                                continue;

                            // 1. Localiza ou cria o Documento
                            var documento = documentos.FirstOrDefault(d => d.Numero == OrigTipo+numero);
                            if (documento == null)
                            {
                                documento = new Documento { Numero = OrigTipo+numero };
                                documentos.Add(documento);
                            }

                            // 2. Localiza ou cria a Campanha
                            var campanha = documento.Campanhas.FirstOrDefault(c => c.Nome == descOrc);
                            if (campanha == null)
                            {
                                campanha = new Campanha { Nome = descOrc };
                                documento.Campanhas.Add(campanha);
                            }

                            // 3. Verifica duplicidade de item
                            bool itemExiste = campanha.Itens.Any(i => i.CodAlt == codAlt && i.Midia == midia);
                            if (!itemExiste)
                            {
                                campanha.Itens.Add(new Item
                                {
                                    CodAlt = codAlt,
                                    Midia = midia
                                });
                            }


                        }
                        ListInclusao = ListProd;
                        DadosComp = documentos;
                    }


                    //Console.WriteLine("==== LISTA DE DOCUMENTOS / CAMPANHAS / ITENS ====");

                    //foreach (var doc in documentos)
                    //{
                    //    Console.WriteLine("======================================");
                    //    Console.WriteLine($"DOCUMENTO: {doc.Numero}");

                    //    foreach (var campanha in doc.Campanhas)
                    //    {
                    //        Console.WriteLine($"\n  -> CAMPANHA: {campanha.Nome}");

                    //        foreach (var item in campanha.Itens)
                    //        {
                    //            Console.WriteLine("     ---------------------------");
                    //            Console.WriteLine($"     CodAlt : {item.CodAlt}");
                    //            Console.WriteLine($"     Mídia  : {item.Midia}");
                    //        }
                    //    }

                    //    Console.WriteLine("======================================\n");
                    //}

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

