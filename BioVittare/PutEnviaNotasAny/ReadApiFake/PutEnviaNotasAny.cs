using beew4y.BPA.Essential;
using Newtonsoft.Json;
using System;
using PutEnviaNotasMM2;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using System.Text.Json;
using System.Reflection.Metadata;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Updating api EnviaNotasAnyMarket")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Atualizando api EnviaNotasAnyMarket")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Atualizando api EnviaNotasAnyMarket")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api Any Market Envia Notas")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api Any Market Envia Notas")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api Any Market Envia Notas")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PutEnviaNotasAny : IStepTask
    {

        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        // Obrigatório em tela ou não...
        public string Url { get; set; }

        [Input(PropertyType.String, "Filtro1")]
        [Translate(Idiom.English, "Filtro1")]
        [Translate(Idiom.Portuguese, "Filtro1")]
        [Translate(Idiom.Spanish, "Filtro1")]
        [beew4y.BPA.Essential.Order(3)]
        // Obrigatório em tela ou não...
        public string Filtro1 { get; set; }

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Order(4)]
        public string Token { get; set; }
        [Input(PropertyType.String, "PedAnyMarket")]
        [Translate(Idiom.English, "PedAnyMarket")]
        [Translate(Idiom.Portuguese, "PedAnyMarket")]
        [Translate(Idiom.Spanish, "PedAnyMarket")]
        [beew4y.BPA.Essential.Order(5)]
        public string PedAnyMarket { get; set; }

        [Input(PropertyType.String, "CodigoProd")]
        [Translate(Idiom.English, "CodigoProd")]
        [Translate(Idiom.Portuguese, "CodigoProd")]
        [Translate(Idiom.Spanish, "CodigoProd")]
        [beew4y.BPA.Essential.Order(6)]
        public string CodigoProd { get; set; }

        [Input(PropertyType.String, "CodigoMM")]
        [Translate(Idiom.English, "CodigoMM")]
        [Translate(Idiom.Portuguese, "CodigoMM")]
        [Translate(Idiom.Spanish, "CodigoMM")]
        [beew4y.BPA.Essential.Order(7)]
        public string CodigoMM { get; set; }

        [Input(PropertyType.String, "Operacao")]
        [Options("Faturado", "Faturado", "Faturado", "Faturado")]
        [Options("Enviado", "Enviado", "Enviado", "Enviado")]
        [Options("XML", "XML", "XML", "XML")]

        [Translate(Idiom.English, "Operacao")]
        [Translate(Idiom.Portuguese, "Operacao")]
        [Translate(Idiom.Spanish, "Operacao")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(8)]
        public string Operacao { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]//Alterar Bases
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]

        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(9)]
        public string Base { get; set; }

        [Input(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        [beew4y.BPA.Essential.Order(10)]
        public string Json { get; set; }

        #region Outputs

        [Output(PropertyType.String, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Resultado")]
        [Translate(Idiom.Spanish, "Resultado")]
        public string Result { get; set; }

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.String, "WrongMessage")]
        [Translate(Idiom.English, "WrongMessage")]
        [Translate(Idiom.Portuguese, "MensagemErro")]
        [Translate(Idiom.Spanish, "MensagemErro")]
        public string WrongMessage { get; set; } = string.Empty;


        [Output(PropertyType.Boolean, "SuccessSQL")]
        [Translate(Idiom.English, "SuccessSQL")]
        [Translate(Idiom.Portuguese, "SuccessSQL")]
        [Translate(Idiom.Spanish, "SuccessSQL")]
        public bool SuccessSQL { get; set; } = true;

        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }


        #endregion


        public string mensagem;
        public string retorno;
        public string xmlNota;
        public string idAny;
        public string empresa;
        public string nota;
        public string serie;
        public string chaveacesso;
        public string codigorastreio;
        public string linkRastreio;
        public string transpNome;
        public string transpCNPJ;
        public DateTime dataemis;
        public string natop;
        public string validador;
        public DateTime dataEnvio;
        public DateTime dataEstimada;
        public string tipoEnvio;
        public string json;

        public void Execute(dynamic bo)
        {
            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();

            var invoiceStatus = new InvoiceStatus();
            var classDados = new ClassNfeXML();

            try
            {
                cmd.Connection = conexao.conectar();
              
                try
                {

                    LogProcesso.AdicionarLog("Execução de insert ", $@"Incio de processo com Inclusão de seguração de dados da Nota)fiscal na U_nota_fiscal  ");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"
                    INSERT INTO U_NOTA_FISCAL (EMPCOD, CtrlDFModForm, CtrlDFSerie, NFNUM)
                     SELECT N.EMPCOD, N.CtrlDFModForm, N.CtrlDFSerie, N.NFNUM 
                      FROM Nota_fiscal N
                      LEFT JOIN U_NOTA_FISCAL U  
                      ON N.EmpCod = U.EMPCOD 
                      AND N.CtrlDFModForm = U.CTRLDFMODFORM 
                      AND N.CtrlDFSerie = U.CTRLDFSERIE 
                      AND N.NFNum = U.NFNUM
                      WHERE U.NFNUM IS NULL";

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)  // Captura erros na configuração da conexão/comando
                {
                    Success = false;
                    SuccessSQL = false;
                    LogProcesso.AdicionarLog("Erro na execução de insert ", $@" Erro na execução de insert de Nota_fisval em U_nota_fiscal  ");
                    LogExec = LogProcesso;
                    throw new Exception("Erro no processo de inserção.");  // Lançar a exceção para interromper

                }
                finally
                {
                    conexao.desconectar();
                }


                LogProcesso.AdicionarLog("Incio de Processo ", $@" Validação de Tipo: {Operacao} " );
                if (Operacao == "XML")

                {
                    LogProcesso.AdicionarLog("Entrou no Processo XML", $@" Validação de Tipo: {Operacao} ");
                    try
                    {
                        var jsonDoc = JsonDocument.Parse(Json);
                        var root = jsonDoc.RootElement;
                        LogProcesso.AdicionarLog("Atirbuição de dados ", $@" Demenbramento de Json entrada  em jsonDoc e root  ");
                        // Preencher ClassNfeXML

                        idAny = root.GetProperty("PedAnyMark").GetString();

                        classDados.CodigoEmpresaFilial = root.GetProperty("Empresa").GetString();
                        classDados.ModeloCtrlDf = root.GetProperty("Modelo").GetString();
                        classDados.SerieCtrlDf = root.GetProperty("Serie").GetString();
                        classDados.NumeroNotaFiscal = root.GetProperty("Numero").GetString();
                        classDados.XmlNF = root.GetProperty("XmlArq").GetString();

                        // Recupera a data do JSON
                        DateTime invoiceDate = root.GetProperty("invoice").GetProperty("date").GetDateTime();
                        // Formata a data para o formato ISO 8601 com fuso horário
                        string formattedDate = invoiceDate.ToString("yyyy-MM-ddTHH:mm:sszzz");


                        invoiceStatus.status = root.GetProperty("status").GetString();
                        invoiceStatus.invoice = new InvoiceDetails
                        {
                            accessKey = root.GetProperty("invoice").GetProperty("accessKey").GetString(),
                            date = formattedDate,
                            cfop = root.GetProperty("invoice").GetProperty("cfop").GetString()
                        };


                        validador = idAny;

                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        WrongMessage = @$"Erro na atribuição  de dados para processo: {ex} ";
                        LogProcesso.AdicionarLog("Atirbuição de dados ", $@" Erro na atribuição  de dados para processo: {ex} ");
                        LogExec = LogProcesso;
                    }


                    //if (Operacao == "Faturado")
                    //{
                    //    cmd.CommandText = "SELECT  top 1 t1.EmpCod, t1.PedVendaNumPedEnt, t2.NFNum, T7.USERIDAnyMarket, T5.NFeTransArqXml, T4.CtrlDFSerie, T4.NFETransChvAcesso, T4.NFETransDtRec, T3.NFNatOpProd"
                    //        + " from PED_VENDA T1 "
                    //        + " left join user_envio_any T6 ON T1.EmpCod = T6.EmpCod and T1.PedVendaNumPedEnt = T6.PedEnt"
                    //        + " INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum"
                    //        + " INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não'"
                    //        + " INNER JOIN NOTA_FISCAL_ELETRONICA_TRANS T4 ON T4.EmpCod = T3.EmpCod AND T4.CtrlDFModForm = T3.CtrlDFModForm AND T4.CtrlDFSerie = T3.CtrlDFSerie AND T4.NFNum = T3.NFNum AND T4.NFETransCodStatRet = 100"
                    //        + " INNER JOIN nfe_trans_arq_xml T5 ON T4.EmpCod = T5.EmpCod AND T4.CtrlDFModForm = T5.CtrlDFModForm AND T4.CtrlDFSerie = T5.CtrlDFSerie AND T4.NFNum = T5.NFNum"
                    //        + " INNER JOIN U_PED_VENDA T7 ON T1.EMPCOD = T7.EMPCOD AND T1.PEDVENDANUM = T7.PEDVENDANUM "
                    //        + " WHERE T1.TipoVendaCod in ('0000004')"
                    //        + " and  T6.PedEnt is null";

                    //    SqlDataReader retorno = cmd.ExecuteReader();
                    //    var registrosAfetados = retorno.RecordsAffected;
                    //    while (retorno.Read())
                    //    {
                    //        empresa = (retorno["EmpCod"].ToString());
                    //        PedAnyMarket = (retorno["PedVendaNumPedEnt"].ToString());
                    //        xmlNota = (retorno["NFeTransArqXml"].ToString());
                    //        idAny = (retorno["USERIDAnyMarket"].ToString());
                    //        serie = (retorno["CtrlDFSerie"].ToString());
                    //        nota = (retorno["NFNum"].ToString());
                    //        chaveacesso = (retorno["NFETransChvAcesso"].ToString());
                    //        dataemis = Convert.ToDateTime(retorno["NFETransDtRec"]);
                    //        natop = (retorno["NFNatOpProd"].ToString());
                    //    }
                    //    conexao.desconectar();
                    //    this.mensagem = "Consulta realizada com sucesso !";
                    //    validador = PedAnyMarket;
                    //}
                    //if (Operacao == "Enviado")
                    //{
                    //    var classNfeTrans = new ClassNfeTrans();
                    //    classNfeTrans = JsonConvert.DeserializeObject<ClassNfeTrans>(Json);
                    //    dataEnvio = Convert.ToDateTime(classNfeTrans.Data);
                    //    codigorastreio = String.IsNullOrEmpty(classNfeTrans.NomeContato) ? classNfeTrans.NumeroNotaFiscal : classNfeTrans.NomeContato;

                    //    dataEstimada = dataEnvio.AddDays(10);
                    //    tipoEnvio = classNfeTrans.Tipo;
                    //    cmd.CommandText = "SELECT T7.USERIDAnyMarket, NFNomeMotor, TRANSP.EntNome, Transp.EntCpfCgc, NFETransDtRec, (SELECT TOP 1 ENTWEBWWW FROM ENT_WEB WHERE ENTCOD = TRANSP.ENTCOD and entwebtipo = 'Web') 'Link' "
                    //    + " from PED_VENDA T1 "
                    //    + " INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum"
                    //    + " INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não'"
                    //    + " INNER JOIN NOTA_FISCAL_ELETRONICA_TRANS T4 ON T4.EmpCod = T3.EmpCod AND T4.CtrlDFModForm = T3.CtrlDFModForm AND T4.CtrlDFSerie = T3.CtrlDFSerie AND T4.NFNum = T3.NFNum AND T4.NFETransCodStatRet = 100"
                    //    + " INNER JOIN nfe_trans_arq_xml T5 ON T4.EmpCod = T5.EmpCod AND T4.CtrlDFModForm = T5.CtrlDFModForm AND T4.CtrlDFSerie = T5.CtrlDFSerie AND T4.NFNum = T5.NFNum"
                    //    + " INNER JOIN U_PED_VENDA T7 ON T1.EMPCOD = T7.EMPCOD AND T1.PEDVENDANUM = T7.PEDVENDANUM "
                    //    + " INNER JOIN ENTIDADE TRANSP ON NFTranspEntCod = TRANSP.ENTCOD "
                    //    + " WHERE T1.TipoVendaCod in ('0000004') "
                    //    + " and  T3.EmpCod = @Empresa and  T3.CtrlDFModForm = @Especie "
                    //    + " and  T3.CtrlDFSerie = @Serie and  T3.NFNum = @Nota";
                    //    cmd.Parameters.Add("@Empresa", SqlDbType.VarChar);
                    //    cmd.Parameters["@Empresa"].Value = classNfeTrans.CodigoEmpresaFilial;
                    //    cmd.Parameters.Add("@Especie", SqlDbType.VarChar);
                    //    cmd.Parameters["@Especie"].Value = classNfeTrans.ModeloCtrlDf;
                    //    cmd.Parameters.Add("@Serie", SqlDbType.VarChar);
                    //    cmd.Parameters["@Serie"].Value = classNfeTrans.SerieCtrlDf;
                    //    cmd.Parameters.Add("@Nota", SqlDbType.VarChar);
                    //    cmd.Parameters["@Nota"].Value = classNfeTrans.NumeroNotaFiscal;

                    //    SqlDataReader retorno = cmd.ExecuteReader();
                    //    var registrosAfetados = retorno.RecordsAffected;
                    //    while (retorno.Read())
                    //    {
                    //        transpNome = (retorno["EntNome"].ToString());
                    //        transpCNPJ = (retorno["EntCpfCgc"].ToString());
                    //        idAny = (retorno["USERIDAnyMarket"].ToString());
                    //        dataemis = Convert.ToDateTime(retorno["NFETransDtRec"]);
                    //        linkRastreio = (retorno["Link"].ToString());
                    //    }
                    //    conexao.desconectar();
                    //    this.mensagem = "Consulta realizada com sucesso !";
                    //    validador = idAny;
                    //}

                    LogProcesso.AdicionarLog("Antes Validação ", $@" Dados do validador {validador} ");
                    LogExec = LogProcesso;

                    if (!String.IsNullOrEmpty(validador))
                    {
                        LogProcesso.AdicionarLog("Entrou na  Validação ", $@" Dados do validador {validador} ");
                        LogExec = LogProcesso;

                        //if (Operacao == "Faturado")
                        //{
                        //    natop = natop.Replace(".", "");

                        //    classFaturado.invoice = new Classinvoice();
                        //    classFaturado.order_id = idAny;
                        //    classFaturado.status = "INVOICED";
                        //    classFaturado.invoice.series = serie;
                        //    classFaturado.invoice.number = nota;
                        //    classFaturado.invoice.accessKey = chaveacesso;
                        //    classFaturado.invoice.date = dataemis.ToString("s") + "-03:00";
                        //    classFaturado.invoice.cfop = natop;

                        //    json = JsonConvert.SerializeObject(classFaturado, new JsonSerializerSettings
                        //    {
                        //        NullValueHandling = NullValueHandling.Ignore
                        //    });
                        //}
                        //if (Operacao == "Enviado" && tipoEnvio == "Conhecimento de Transporte")
                        //{
                        //    ClassEnviado classEnviado = new ClassEnviado();
                        //    classEnviado.tracking = new Classtracking();
                        //    classEnviado.order_id = idAny;
                        //    classEnviado.status = "PAID_WAITING_DELIVERY";
                        //    classEnviado.tracking.date = dataemis.ToString("s") + "-03:00";
                        //    classEnviado.tracking.shippedDate = dataEnvio.ToString("s") + "-03:00";
                        //    classEnviado.tracking.estimateDate = dataEstimada.ToString("s") + "-03:00";
                        //    classEnviado.tracking.carrier = transpNome;
                        //    classEnviado.tracking.carrierDocument = transpCNPJ;
                        //    classEnviado.tracking.number = codigorastreio;
                        //    classEnviado.tracking.url = linkRastreio;

                        //    json = JsonConvert.SerializeObject(classEnviado, new JsonSerializerSettings
                        //    {
                        //        NullValueHandling = NullValueHandling.Ignore
                        //    });
                        //}
                        //if (Operacao == "Enviado" && tipoEnvio == "Canhoto")
                        //{
                        //    ClassConcluido classConcluido = new ClassConcluido();
                        //    classConcluido.tracking = new Classtracking();
                        //    classConcluido.order_id = idAny;
                        //    classConcluido.status = "CONCLUDED";
                        //    classConcluido.tracking.deliveredDate = dataEnvio.ToString("s") + "-03:00";
                        //    json = JsonConvert.SerializeObject(classConcluido, new JsonSerializerSettings
                        //    {
                        //        NullValueHandling = NullValueHandling.Ignore
                        //    });
                        //}


                        LogProcesso.AdicionarLog("Geração do httpClientHandler ", $@" Antes ");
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

                                LogProcesso.AdicionarLog("Atribuição de dados ", $@" Entrou na formação do client, Token utililizado {Token}");
                                LogExec = LogProcesso;

                                if (!string.IsNullOrEmpty(Token))
                                    client.DefaultRequestHeaders.Add("gumgaToken", Token);

                                string json = JsonConvert.SerializeObject(invoiceStatus, new JsonSerializerSettings{NullValueHandling = NullValueHandling.Ignore});

                                LogProcesso.AdicionarLog("Serelização de json para envio  ", $@" Dados do Json  {json}");
                                LogExec = LogProcesso;

                                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                                var resultx = client.PutAsync(Dominio + Url + idAny, stringContent).Result;
                                var content = resultx.Content.ReadAsStringAsync().Result;



                                LogProcesso.AdicionarLog("Envio de processo ", $@" Content Retonro {content} ");
                                LogExec = LogProcesso;

                                if (resultx.IsSuccessStatusCode)
                                {
                                    LogProcesso.AdicionarLog("Sucesso no Envio ", $@" Content Retonro {content} ");
                                    LogExec = LogProcesso;

                                    Success = true;

                                    if (Operacao == "XML")
                                    {
                                        //var httpClientHandler2 = new HttpClientHandler();
                                        //httpClientHandler2.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                                        //{
                                        //    return true;
                                        //};
                                        try
                                        {
                                            LogProcesso.AdicionarLog("Inicio das atualizações de Banco com Sucesso de envio ", $@" Update ou Insert de Informação no ");
                                            LogExec = LogProcesso;

                                            //using (var client2 = new HttpClient(httpClientHandler2))
                                            //{
                                            //    if (!string.IsNullOrEmpty(Token))
                                            //        client2.DefaultRequestHeaders.Add("gumgaToken", Token);

                                            //    string jsonData = JsonConvert.SerializeObject(XMLnota);

                                            //    var stringContent2 = new StringContent(jsonData, Encoding.UTF8, "application/xml");
                                            //    var resultx2 = client2.PutAsync(Dominio + Url + classFaturado.order_id + Filtro1, stringContent2).Result;
                                            //    var content2 = resultx2.Content.ReadAsStringAsync().Result;

                                            //    if (resultx2.IsSuccessStatusCode || 1 == 1)
                                            //    {
                                            cmd.Connection = conexao.conectar();
                                            cmd.CommandText = @"
                                                        UPDATE U_NOTA_FISCAL
                                                        SET USEREnviadoAnyMarket = 'Sim', 
                                                            USERDataEnvAnyMarket = @DATA
                                                        WHERE EmpCod = @EmpCod
                                                        AND CtrlDFModForm = @Mod
                                                        AND CtrlDFSerie = @Serie
                                                        AND NFNum = @Nfnum";
                                            cmd.Parameters.Clear();
                                            cmd.Parameters.AddWithValue("@DATA", DateTime.Now.ToString("yyyy/MM/dd HH:mm"));
                                            cmd.Parameters.AddWithValue("@EmpCod", classDados.CodigoEmpresaFilial);
                                            cmd.Parameters.AddWithValue("@Mod", classDados.ModeloCtrlDf);
                                            cmd.Parameters.AddWithValue("@Serie", classDados.SerieCtrlDf);
                                            cmd.Parameters.AddWithValue("@Nfnum", classDados.NumeroNotaFiscal);

                                            try
                                            {
                                                int rowsAffected = cmd.ExecuteNonQuery(); // Retorna o número de linhas afetadas

                                                if (rowsAffected == 0)
                                                {

                                                    SuccessSQL = false;
                                                    LogProcesso.AdicionarLog("Execução de Update ", $@" Não houve atulização de registros | UPDATE U_NOTA_FISCAL  SET USEREnviadoAnyMarket = 'Sim',  USERDataEnvAnyMarket = {DateTime.Now.ToString("yyyy/MM/dd HH:mm")} WHERE EmpCod = {classDados.CodigoEmpresaFilial} AND CtrlDFModForm = {classDados.ModeloCtrlDf} AND CtrlDFSerie = {classDados.SerieCtrlDf} AND NFNum = {classDados.NumeroNotaFiscal}");
                                                    LogExec = LogProcesso;
                                                }

                                                    
                                            }
                                            catch (Exception ex)
                                            {
                                                SuccessSQL = false;
                                                WrongMessage = "Erro ao executar a query: " + ex.Message;

                                                LogProcesso.AdicionarLog("Execução de Update ", $@" Erro na exexução : {ex.Message}  - | UPDATE U_NOTA_FISCAL  SET USEREnviadoAnyMarket = 'Sim',  USERDataEnvAnyMarket = {DateTime.Now.ToString("yyyy/MM/dd HH:mm")} WHERE EmpCod = {classDados.CodigoEmpresaFilial} AND CtrlDFModForm = {classDados.ModeloCtrlDf} AND CtrlDFSerie = {classDados.SerieCtrlDf} AND NFNum = {classDados.NumeroNotaFiscal}");
                                                LogExec = LogProcesso;

                                            }
                                            finally
                                            {
                                                conexao.desconectar();
                                            }
                                        }
                                        //}
                                        //}
                                        //}
                                        catch (Exception ex)
                                        {
                                            Success = false;
                                            WrongMessage = ex.Message;
                                        }
                                    }

                                    //if (Operacao == "Faturado")
                                    //{
                                    //    var httpClientHandler2 = new HttpClientHandler();
                                    //    httpClientHandler2.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                                    //    {
                                    //        return true;
                                    //    };
                                    //    try
                                    //    {
                                    //        using (var client2 = new HttpClient(httpClientHandler2))
                                    //        {
                                    //            if (!string.IsNullOrEmpty(Token))
                                    //                client2.DefaultRequestHeaders.Add("gumgaToken", Token);

                                    //            string jsonData = JsonConvert.SerializeObject(xmlNota);

                                    //            var stringContent2 = new StringContent(xmlNota, Encoding.UTF8, "application/xml");
                                    //            var resultx2 = client2.PutAsync(Dominio + Url + idAny + "/nfe", stringContent2).Result;
                                    //            var content2 = resultx2.Content.ReadAsStringAsync().Result;

                                    //            if (resultx2.IsSuccessStatusCode || 1 == 1)
                                    //            {
                                    //                cmd.Connection = conexao.conectar();
                                    //                cmd.CommandText = "insert user_envio_any"
                                    //                + " select '1.01', @Ped, getdate()";

                                    //                cmd.Parameters.Add("@Ped", SqlDbType.VarChar);
                                    //                cmd.Parameters["@Ped"].Value = PedAnyMarket;

                                    //                SqlDataReader retorno3 = cmd.ExecuteReader();
                                    //                conexao.desconectar();
                                    //            }
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        Success = false;
                                    //        WrongMessage = ex.Message;
                                    //    }
                                    //}
                                }
                                else
                                {
                                    LogProcesso.AdicionarLog("Falha  no Envio ", $@" Content Retonro {content} ");
                                    LogExec = LogProcesso;

                                    Success = false;
                                }

                            }
                        }
                        catch (Exception ex)
                        {


                            LogProcesso.AdicionarLog("Falha Critica  ", $@"  critico {ex.Message} ");
                            LogExec = LogProcesso;


                            Success = false;
                            WrongMessage = ex.Message;
                        }
                    }

                }
            }

            catch (Exception ex)
            {
                Success = false;
                WrongMessage = ex.Message;
                LogProcesso.AdicionarLog("Falha Critica  ", $@"  critico {ex.Message} ");
                LogExec = LogProcesso;

            }
        }
    }
}
