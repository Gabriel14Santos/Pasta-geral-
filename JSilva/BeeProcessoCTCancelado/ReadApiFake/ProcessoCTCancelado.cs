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
    [Description(Idiom.English, "Inserting api ALVO ProcessoCTCancelado")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO ProcessoCTCancelado")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO ProcessoCTCancelado")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO ProcessoCTCancelado")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO ProcessoCTCancelado")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO ProcessoCTCancelado")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ProcessoCTCancelado : IStepTask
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


        [Input(PropertyType.String, "Contrato")]
        [Translate(Idiom.English, "Contrato")]
        [Translate(Idiom.Portuguese, "Contrato")]
        [Translate(Idiom.Spanish, "Contrato")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Contrato { get; set; }

        [Input(PropertyType.String, "EmpresaCod")]
        [Translate(Idiom.English, "EmpresaCod")]
        [Translate(Idiom.Portuguese, "EmpresaCod")]
        [Translate(Idiom.Spanish, "EmpresaCod")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string EmpresaCod { get; set; }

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
        public bool PossuiErro { get; set; } =  false;

        [Output(PropertyType.Object, "ListaProdDados")]
        [Translate(Idiom.English, "ListaProdDados")]
        [Translate(Idiom.Portuguese, "ListaProdDados")]
        [Translate(Idiom.Spanish, "ListaProdDados")]
        public object ListaProdDados { get; set; }

        [Output(PropertyType.Object, "ListaOrcam")]
        [Translate(Idiom.English, "ListaOrcam")]
        [Translate(Idiom.Portuguese, "ListaOrcam")]
        [Translate(Idiom.Spanish, "ListaOrcam")]
        public object ListaOrcam { get; set; }


        [Output(PropertyType.String, "CentroNome")]
        [Translate(Idiom.English, "CentroNome")]
        [Translate(Idiom.Portuguese, "CentroNome")]
        [Translate(Idiom.Spanish, "CentroNome")]
        public string CentroNome { get; set; }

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


                LogProcesso.AdicionarLog("Inicio de processo  ", $@"Busca de Dados Select Lista Produtos");
                LogExec = LogProcesso;

                ListExecDados listaDados = new ListExecDados();
                PossuiErro = false;
                cmd.Connection = conexao.conectar();
                DateTime? DataCancEfetivo = null;
                string ListProdCod = "";


                cmd.CommandText = $@"SELECT 
<<<<<<< HEAD
                        C.ContratoStat AS STATUS,
                        C.ContratoStatDataFim AS DataCanc,
                        T2.CCtrlNome AS CentroNome,
                        T3.ItContratoProd AS Produto,
                        T4.ProdCodAlt AS CodAlt, 
                        T4.PRODTIPOMIDIA AS Midia,
                        T4.ProdNome AS Nome, 
                        T5.PRODILUM AS Iluminacao,
                        T5.PRODILUMTIPO AS TipoIlu, 
                        T5.PRODENERGELETRRESP AS RespEnergia
=======
                     C.ContratoStat as STATUS,
                     C.ContratoStatDataFim as DataCanc,
                        T2.CCtrlNome  AS CentroNome,
                        T3.ProdCodEstr AS Produto,
	                    T4.ProdCodAlt AS CodAlt, 
	                    T4.PRODTIPOMIDIA as Midia,
	                    T4.ProdNome as Nome, 
	                    T5.PRODILUM as Iluminacao ,
	                    T5.PRODILUMTIPO As TipoIlu, 
	                    T5.PRODENERGELETRRESP as RespEnergia
>>>>>>> 240f4f1dffd5f380a8792c43c7989eae797d5280
                    FROM CONTRATO C  
                    INNER JOIN RATEIO_CONTRATO T1 ON T1.ContratoNum = C.ContratoNum
                    INNER JOIN CENTRO_CTRL T2 ON T1.CCtrlCodEstr = T2.CCtrlCodEstr
                    --INNER JOIN CENTRO_CTRL_LOCAL_FACE_PROD T3 ON T3.CCtrlCodEstr = T2.CCtrlCodEstr
                    INNER JOIN ITEM_CONTRATO T3 ON T3.ContratoNum  = C.ContratoNum And T3.EmpCod = C.EmpCod
                    LEFT JOIN PRODUTO T4 ON T4.ProdCodEstr = T3.ItContratoProd
                    LEFT JOIN PRODUTO1 T5 ON T5.ProdCodEstr = T4.ProdCodEstr

                    WHERE C.ContratoNum = @Contrato
                      AND C.EmpCod = @EmpCod; ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Contrato", Contrato);  // Certifique-se que 'contrato' seja uma variável válida
                cmd.Parameters.AddWithValue("@EmpCod", EmpresaCod);      // Certifique-se que 'empCod' seja uma variável válida

                try
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {

                        LogProcesso.AdicionarLog("Execução de Select  ", $@"Busca de Dados Select Lista Produtos");
                        LogExec = LogProcesso;

                        List<DadosProduto> ListaDadosPorudos = new List<DadosProduto>();


                        StringBuilder sbListProdCod = new StringBuilder();


                        while (reader.Read())
                        {
                            CentroNome = reader["CentroNome"].ToString();

                            var produto = new DadosProduto
                            {
                                Produto = reader["Produto"].ToString(),
                                CodAlt = reader["CodAlt"].ToString(),
                                Midia = reader["Midia"].ToString(),
                                Nome = reader["Nome"].ToString(),
                                Iluminacao = reader["Iluminacao"].ToString(),
                                TipoIlu = reader["TipoIlu"].ToString(),
                                RespEnergia = reader["RespEnergia"].ToString()
                            };

                            // Adiciona o código do produto formatado corretamente
                            if (sbListProdCod.Length > 0)
                            {
                                sbListProdCod.Append(",");
                            }
                            sbListProdCod.Append("'").Append(produto.Produto).Append("'");

                            ListaDadosPorudos.Add(produto);

                            DataCancEfetivo = reader.GetDateTime(reader.GetOrdinal("DataCanc"));
                        }

                   


                        // Converte o StringBuilder para string
                        ListProdCod = sbListProdCod.ToString();

                        //
                        ListaProdDados = ListaDadosPorudos;

                        // string json = JsonConvert.SerializeObject(ListaDadosPorudos, Formatting.Indented);

                        // //// Exibindo o JSON no console
                        //Console.WriteLine(json);




                        LogProcesso.AdicionarLog("Execução de Select  ", $@"Pós execução De select ");
                        LogExec = LogProcesso;
                    }

                }
                catch (Exception ex)
                {
                    LogProcesso.AdicionarLog("Execução do Primeiro Select com Erro", $@"Processo abortado - Primeira busca com erro {ex}");
                    LogExec = LogProcesso;
                    PossuiErro = true;
                    Success = false;
                    Message = $@"Dados do erro de busca -  Ex : {ex}";

                    conexao.desconectar();

                    // Relança a exceção para ser tratada pelo try principal
                    throw;
                }
                finally
                {
                    conexao.desconectar();
                }

                DateTime? DataCancEfetivoA = DataCancEfetivo; // Supondo que DataCancEfetivo seja do tipo DateTime?
                string formatoConvertido = DataCancEfetivoA?.ToString("yyyy-MM-ddTHH:mm:ss") ?? "Data inválida";



                LogProcesso.AdicionarLog("Inico  de Select  ", $@"Busca de relação de  Vendedor X Orçamento ");
                LogExec = LogProcesso;

                cmd.Connection = conexao.conectar();
                cmd.CommandText = @"    SELECT 
                        P.ProdCodEstr AS Produto,
                        T6.ProdCodAlt AS ProdutoAlt,
                        P.DataInicial AS DataIni,
                        P.DataFinal AS DataFin,
                        P.ORCNUM AS OrcNum,
	                    T1.StatOrcCod AS StartuCod,
                        P.PEDVENDANUM AS DocNum,
	                    T7.ContratoNum AS ContratoNum,
	                    T8.PedVendaNum AS PedVendaNum,
                        T3.VendCod AS CodVend,
                        T3.VendNome AS NomeVend,
                        T5.EntWebEMail AS Email,
                        T1.OrcDescr AS Descricao,
                        E.EntNomeFant AS NomeCliente,
                      CASE 
                        WHEN T1.StatOrcCod IN ('03', '10') THEN 'VEICULANDO' ELSE 'PREVISTO' END  AS StatusContrato
                    FROM PROD_LOC_ARMAZ_VALID P
                    INNER JOIN ORCAMENTO T1 ON T1.OrcNum = P.ORCNUM
                    INNER JOIN VEND_ORC T2 ON T2.OrcNum = P.ORCNUM AND T2.EmpCod = T1.EmpCod
                    INNER JOIN VENDEDOR T3 ON T2.VendCod = T3.VendCod
                    INNER JOIN ENT_WEB T5 ON T3.EntCod = T5.ENTCOD
                    INNER JOIN U_ENT_WEB T4 ON T3.EntCod = T4.ENTCOD AND T4.USEREmpresa = T1.EmpCod
                    INNER JOIN Entidade E ON E.EntCod = T1.EntCod
                    INNER JOIN PRODUTO T6 ON P.ProdCodEstr = T6.ProdCodEstr
                    LEFT  JOIN ITEM_CONTRATO  T7 ON T7.OrcNum = P.ORCNUM
                    LEFT  JOIN ITEM_PED_VENDA  T8 ON T8.ItPedVendaProcNum = P.ORCNUM
                    WHERE P.DataFinal > @DataCancelamento
                    AND P.ProdCodEstr IN (" + ListProdCod + @")  -- Aqui, usamos a string formatada
                    AND T4.USEREmpresa = @EmpCod
                    AND T2.VendOrcPrinc = 'Sim'
                    AND T1.StatOrcCod <> '04'
                    GROUP BY 
                        P.ProdCodEstr, T6.ProdCodAlt, P.DataInicial, P.DataFinal, P.ORCNUM,T1.StatOrcCod, 
                        P.PEDVENDANUM,T7.ContratoNum,T8.PedVendaNum , T3.VendCod, T3.VendNome, 
                        T5.EntWebEMail, T1.OrcDescr, E.EntNomeFant, 
                         CASE 
                        WHEN T1.StatOrcCod IN ('03', '10') THEN 'VEICULANDO' ELSE 'PREVISTO' END 
                    ORDER BY P.ORCNUM;
                    ";



                // Limpa os parâmetros
                cmd.Parameters.Clear();

                //Console.WriteLine(ListProdCod);


                LogProcesso.AdicionarLog(" Atribuição de dados ao Select  ", $@"Busca de relação de  Vendedor X Orçamento ");
                LogExec = LogProcesso;

                // Adiciona os outros parâmetros necessários
                cmd.Parameters.AddWithValue("@EmpCod", EmpresaCod);

                //LogProcesso.AdicionarLog(" Atribuição de dados ao Select  ", $@"Dados cmd.Parameters.AddWithValue(""@EmpCod"", EmpresaCod); Dados {EmpresaCod} ");
                //LogExec = LogProcesso;


                //LogProcesso.AdicionarLog(" Atribuição de dados ao Select  ", $@"Dados DateTime dataCancelamento = DateTime.ParseExact(DataCancEfetivo, ""dd/MM/yyyy HH:mm:ss"", CultureInfo.InvariantCulture); Dados  DataCancEfetivo {DataCancEfetivo} ");
                //LogExec = LogProcesso;

                //// Converte DataCancEfetivo para DateTime usando o formato correto
                //DateTime dataCancelamento = DateTime.ParseExact(DataCancEfetivo, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                //LogProcesso.AdicionarLog(" Atribuição de dados ao Select  ", $@"Dados  dataCancelamento {dataCancelamento} ");
                //LogExec = LogProcesso;




                //// Agora formata a data para o formato desejado no SQL Server (yyyy-MM-dd HH:mm:ss.fff)
                //string dataCancelamentoFormatada = DataCancEfetivo.ToString("yyyy-MM-dd HH:mm:ss.fff");

                //LogProcesso.AdicionarLog(" Atribuição de dados ao Select  ", $@"Dados string dataCancelamentoFormatada = dataCancelamento.ToString(""yyyy-MM-dd HH:mm:ss.fff""); Dados  dataCancelamentoFormatada {dataCancelamentoFormatada} ");
                //LogExec = LogProcesso;

             
                cmd.Parameters.AddWithValue("@DataCancelamento", formatoConvertido);


                //LogProcesso.AdicionarLog(" Atribuição de dados ao Select  ", $@"Dados cmd.Parameters.AddWithValue(""@DataCancelamento"", dataCancelamentoFormatada);  dataCancelamentoFormatada {dataCancelamentoFormatada} ");
                //LogExec = LogProcesso;

                try
                {

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        LogProcesso.AdicionarLog("Execução de Select  ", $@"Busca de relação de  Vendedor X Orçamento ");
                        LogExec = LogProcesso;

                        while (reader.Read())
                        {
                            string vendedorNome = reader["NomeVend"].ToString();
                            string emailVendedor = reader["Email"].ToString();
                            string statusContrato = reader["StatusContrato"].ToString();


                            LogProcesso.AdicionarLog("Dentro do  While de Processamento de Select  ", $@"Busca de relação de  Vendedor X Orçamento ");
                            LogExec = LogProcesso;

                            // Busca se o vendedor já existe na lista
                            var vendedorExistente = listaDados.Processos.FirstOrDefault(v => v.Vendedor == vendedorNome);

                            if (vendedorExistente == null)
                            {
                                // Se não existe, cria um novo
                                vendedorExistente = new VendedorProcesso
                                {
                                    Vendedor = vendedorNome,
                                    EmailVendedor = emailVendedor
                                };

                                listaDados.Processos.Add(vendedorExistente);
                            }
                            LogProcesso.AdicionarLog("Antes da Geração do Objeto   novoOrcamento  ", $@"Busca de relação de  Vendedor X Orçamento ");
                            LogExec = LogProcesso;

                            // Criando o objeto de orçamento
                            Orcamento novoOrcamento = new Orcamento
                            {
                                NumeroOrcamento = Convert.ToInt32(reader["OrcNum"]),
                                NumeroPedido = reader["PedVendaNum"] != DBNull.Value ? reader["PedVendaNum"].ToString() : "",
                                NumeroContrato = reader["ContratoNum"] != DBNull.Value ? reader["ContratoNum"].ToString() : "",
                                CodigoEstr = reader["Produto"].ToString(),
                                CodigoAlternativo = reader["ProdutoAlt"].ToString(),
                                Descricao = reader["Descricao"].ToString(),
                                ClienteNomeFant = reader["NomeCliente"].ToString(),
                                PeriodoInicio = Convert.ToDateTime(reader["DataIni"]),
                                PeriodoFim = Convert.ToDateTime(reader["DataFin"])
                            };

                            LogProcesso.AdicionarLog("Pós Geração do Objeto   novoOrcamento  ", $@"Busca de relação de  Vendedor X Orçamento ");
                            LogExec = LogProcesso;

                            // Adiciona na lista correta de acordo com o status do contrato
                            if (statusContrato == "VEICULANDO")
                            {

                                LogProcesso.AdicionarLog(" Dentro de  if (statusContrato == \"VEICULANDO\") é True   ", $@"Busca de relação de  Vendedor X Orçamento ");
                                LogExec = LogProcesso;

                                if (DataCancEfetivo.HasValue)
                                {
                                    if (novoOrcamento.PeriodoInicio <= DataCancEfetivo) // Cancelamento durante o contrato
                                    {
                                        TimeSpan diasPerdidos = novoOrcamento.PeriodoFim - DataCancEfetivo.Value;
                                        novoOrcamento.DiasPerdidos = Math.Max(diasPerdidos.Days, 0); // Garante que não seja negativo
                                    }
                                    else // Cancelamento antes do início do serviço
                                    {
                                        TimeSpan diasPerdidos = novoOrcamento.PeriodoFim - novoOrcamento.PeriodoInicio;
                                        novoOrcamento.DiasPerdidos = Math.Max(diasPerdidos.Days, 0);
                                    }
                                }
                                else
                                {
                                    novoOrcamento.DiasPerdidos = 0; // Sem cancelamento, sem dias perdidos
                                }

                                vendedorExistente.ListaOrcamConfirmados.Add(novoOrcamento);
                            }
                            else if (statusContrato == "PREVISTO")
                            {
                                LogProcesso.AdicionarLog(" Dentro de  else if (statusContrato == \"PREVISTO\") é True   ", $@"Busca de relação de  Vendedor X Orçamento ");
                                LogExec = LogProcesso;

                                vendedorExistente.ListaOrcamAberto.Add(novoOrcamento);
                            }

                            LogProcesso.AdicionarLog("Execução de Select  ", $@" Final da Atribuição de dados da relação de  Vendedor X Orçamento ");
                            LogExec = LogProcesso;

                        }


                    }
                }
                catch (Exception ex)
                {
                    LogProcesso.AdicionarLog("Execução do Segundo  Select com Erro", $@"Processo abortado - Segunda ( Dados Vendedor X Processo de venda ) busca com erro {ex}");
                    LogExec = LogProcesso;
                    PossuiErro = true;
                    Success = false;
                    Message = $@"Dados do erro de busca -  Ex : {ex}";
                }
                finally
                {
                    conexao.desconectar();
                }


                LogProcesso.AdicionarLog("Inico de Tratamento de Agendas  ", $@"Busca de relação de  Vendedor X Orçamento ");
                LogExec = LogProcesso;

                foreach (var vendedor in listaDados.Processos)
                {
                    foreach (var orcamento in vendedor.ListaOrcamConfirmados)
                    {
                        // Verificar se a data de cancelamento está dentro do período do orçamento
                        if (DataCancEfetivo < orcamento.PeriodoFim)
                        {
                            // Marca para atualização
                            orcamento.Atualizar = true;

                            try
                            {
                                LogProcesso.AdicionarLog("Execução de Update para Tratamento de Agendas",
                                    "Antes da atribuição de valor - Dados do UPDATE PROD_LOC_ARMAZ_VALID");

                                LogExec = LogProcesso;
                                cmd.Connection = conexao.conectar();

                                // Primeiro Update na tabela PROD_LOC_ARMAZ_VALID
                                cmd.CommandText = @"
                                    UPDATE PROD_LOC_ARMAZ_VALID
                                    SET DataFinal = @NovaDataFinal
                                    WHERE ProdCodEstr = @ProdCodEstr
                                    AND DataInicial = @DataInicial 
                                    AND DataFinal = @DataFinal 
                                    AND OrcNum = @OrcNum
                                    AND EmpCod = @EmpCod";

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@NovaDataFinal", DataCancEfetivo);
                                cmd.Parameters.AddWithValue("@ProdCodEstr", orcamento.CodigoEstr);
                                cmd.Parameters.AddWithValue("@DataInicial", orcamento.PeriodoInicio);
                                cmd.Parameters.AddWithValue("@DataFinal", orcamento.PeriodoFim);

                                string numeroOrcamentoFormatado = orcamento.NumeroOrcamento.ToString().PadLeft(7, '0');
                                cmd.Parameters.AddWithValue("@OrcNum", numeroOrcamentoFormatado);
                                cmd.Parameters.AddWithValue("@EmpCod", EmpresaCod);

                                LogProcesso.AdicionarLog("Execução de Update para Tratamento de Agendas",
                                    $@"Antes da Execução - Dados | @NovaDataFinal: {DataCancEfetivo} | @ProdCodEstr: {orcamento.CodigoEstr} | @DataInicial: {orcamento.PeriodoInicio} | @DataFinal: {orcamento.PeriodoFim}");

                                LogExec = LogProcesso;
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                PossuiErro = true; // Marca que houve erro, mas continua o processo

                                LogProcesso.AdicionarLog("Erro ao executar update",
                                    $@"Falha ao atualizar orcamento {orcamento.NumeroOrcamento} - Erro: {ex.Message} | Updade e Dados UPDATE PROD_LOC_ARMAZ_VALID SET DataFinal = @NovaDataFinal WHERE ProdCodEstr = @ProdCodEstr AND DataInicial = @DataInicial AND DataFinal = @DataFinal AND OrcNum = @OrcNum AND EmpCod = @EmpCod  Dados | @NovaDataFinal: {DataCancEfetivo} | @ProdCodEstr: {orcamento.CodigoEstr} | @DataInicial: {orcamento.PeriodoInicio} | @DataFinal: {orcamento.PeriodoFim} ");

                                LogExec = LogProcesso;

                            }
                            finally
                            {
                                conexao.desconectar();
                            }
                        }
                        else if (DataCancEfetivo >= orcamento.PeriodoInicio)
                        {
                            // Marca para atualização
                            orcamento.Atualizar = true;

                            try
                            {
                                LogProcesso.AdicionarLog("Execução de DELETE para Tratamento de Agendas",
                                    "Antes da atribuição de valor - Dados do DELETE  PROD_LOC_ARMAZ_VALID");

                                LogExec = LogProcesso;
                                cmd.Connection = conexao.conectar();

                                //  DELETE na tabela PROD_LOC_ARMAZ_VALID
                                cmd.CommandText = @"
                                    DELETE FROM PROD_LOC_ARMAZ_VALID
                                    WHERE ProdCodEstr = @ProdCodEstr
                                    AND DataInicial = @DataInicial 
                                    AND DataFinal = @DataFinal 
                                    AND OrcNum = @OrcNum
                                    AND EmpCod = @EmpCod";

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@NovaDataFinal", DataCancEfetivo);
                                cmd.Parameters.AddWithValue("@ProdCodEstr", orcamento.CodigoEstr);
                                cmd.Parameters.AddWithValue("@DataInicial", orcamento.PeriodoInicio);
                                cmd.Parameters.AddWithValue("@DataFinal", orcamento.PeriodoFim);

                                string numeroOrcamentoFormatado = orcamento.NumeroOrcamento.ToString().PadLeft(7, '0');
                                cmd.Parameters.AddWithValue("@OrcNum", numeroOrcamentoFormatado);
                                cmd.Parameters.AddWithValue("@EmpCod", EmpresaCod);

                                LogProcesso.AdicionarLog("Execução de DELETE para Tratamento de Agendas",
                                    $@"Antes da Execução - Dados | @NovaDataFinal: {DataCancEfetivo} | @ProdCodEstr: {orcamento.CodigoEstr} | @DataInicial: {orcamento.PeriodoInicio} | @DataFinal: {orcamento.PeriodoFim}");

                                LogExec = LogProcesso;
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                PossuiErro = true; // Marca que houve erro, mas continua o processo

                                LogProcesso.AdicionarLog("Erro ao executar DELETE",
                                    $@"Falha ao atualizar orcamento {orcamento.NumeroOrcamento} - Erro: {ex.Message} | Delete e Dados DELETE FROM PROD_LOC_ARMAZ_VALID  WHERE ProdCodEstr = @ProdCodEstr AND DataInicial = @DataInicial AND DataFinal = @DataFinal AND OrcNum = @OrcNum AND EmpCod = @EmpCod  Dados | @NovaDataFinal: {DataCancEfetivo} | @ProdCodEstr: {orcamento.CodigoEstr} | @DataInicial: {orcamento.PeriodoInicio} | @DataFinal: {orcamento.PeriodoFim} ");

                                LogExec = LogProcesso;

                            }
                            finally
                            {
                                conexao.desconectar();
                            }
                        }
                        else
                        {
                            // Caso contrário, não precisa de atualização
                            orcamento.Atualizar = false;
                        }
                    }
                }

               
                //// Serializa a listaExecDadosExterna
                //string jsonA = JsonConvert.SerializeObject(listaDados, Formatting.Indented);

                //// Exibe no console
                //Console.WriteLine(jsonA);

                var listaExecDadosExterna = new ListExecDadosExterna
                {
                    Processos = listaDados.Processos.Select(vendedor => new VendedorProcessoAgrupado
                    {
                        Vendedor = vendedor.Vendedor,
                        EmailVendedor = vendedor.EmailVendedor,

                        // Agrupar ListaOrcamAberto por NumeroOrcamento
                        ListaOrcamAberto = vendedor.ListaOrcamAberto
                            .GroupBy(o => o.NumeroOrcamento) // Agrupa por NumeroOrcamento
                            .Select(group => new OrcamentoAgrupado
                            {
                                NumeroOrcamento = group.Key,
                                Descricao = group.First().Descricao, // Atribui a Descricao do primeiro item do grupo
                                ClienteNomeFant = group.First().ClienteNomeFant, // Atribui o ClienteNomeFant do primeiro item do grupo
                                Itens = group.Select(o => new OrcamentoItem
                                {
                                    NumeroPedido = o.NumeroPedido,
                                    NumeroContrato = o.NumeroContrato,
                                    CodigoEstr = o.CodigoEstr,
                                    CodigoAlternativo = o.CodigoAlternativo,
                                    PeriodoInicio = o.PeriodoInicio,
                                    PeriodoFim = o.PeriodoFim,
                                    DiasPerdidos = o.DiasPerdidos,
                                    Atualizar = o.Atualizar,
                                    Atualizado = o.Atualizado,
                                    Erro = o.Erro
                                }).ToList()
                            }).ToList(),

                        // Agrupar ListaOrcamConfirmados por NumeroOrcamento
                        ListaOrcamConfirmados = vendedor.ListaOrcamConfirmados
                            .GroupBy(o => o.NumeroOrcamento) // Agrupa por NumeroOrcamento
                            .Select(group => new OrcamentoAgrupado
                            {
                                NumeroOrcamento = group.Key,
                                Descricao = group.First().Descricao, // Atribui a Descricao do primeiro item do grupo
                                ClienteNomeFant = group.First().ClienteNomeFant, // Atribui o ClienteNomeFant do primeiro item do grupo
                                Itens = group.Select(o => new OrcamentoItem
                                {
                                    NumeroPedido = o.NumeroPedido,
                                    NumeroContrato = o.NumeroContrato,
                                    CodigoEstr = o.CodigoEstr,
                                    CodigoAlternativo = o.CodigoAlternativo,
                                    PeriodoInicio = o.PeriodoInicio,
                                    PeriodoFim = o.PeriodoFim,
                                    DiasPerdidos = o.DiasPerdidos,
                                    Atualizar = o.Atualizar,
                                    Atualizado = o.Atualizado,
                                    Erro = o.Erro
                                }).ToList()
                            }).ToList()
                    }).ToList()
                };

                ListaOrcam = listaExecDadosExterna;
                //// Serializa a listaExecDadosExterna
                //string json = JsonConvert.SerializeObject(listaExecDadosExterna, Formatting.Indented);

                //// Exibe no console
                //Console.WriteLine(json);


            }

            catch (Exception ex)
            {
                LogProcesso.AdicionarLog("Erro Critico", $@"Erro Critico processo abortado  Dados:  {ex}");
                LogExec = LogProcesso;
                PossuiErro = true;
                Success = false;
                Message = $@"Dados do erro de busca -  Ex : {ex}";
            }
            finally
            {
                conexao.desconectar();
            }

        }
    }
}

