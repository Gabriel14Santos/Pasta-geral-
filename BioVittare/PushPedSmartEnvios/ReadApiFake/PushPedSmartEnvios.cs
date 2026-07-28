using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using PostAtualizaStatus;
using System.Data.SqlClient;
using PostPedVenda2;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Security.Cryptography;
using System.Globalization;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PushPedSmartEnvios")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PushPedSmartEnvios")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PushPedSmartEnvios")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PushPedSmartEnvios")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PushPedSmartEnvios")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PushPedSmartEnvios")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PushPedSmartEnvios : IStepTask
    {

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]//Alterar Bases
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }

        [Input(PropertyType.String, "Fluxo")]
        [Options("Envio", "Envio", "Envio", "Envio")]//Alterar Bases
        [Options("Consulta", "Consulta", "Consulta", "Consulta")]
        [Translate(Idiom.English, "Fluxo")]
        [Translate(Idiom.Portuguese, "Fluxo")]
        [Translate(Idiom.Spanish, "Fluxo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Fluxo { get; set; }

        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]

        [beew4y.BPA.Essential.Order(1)]

        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "TokenSmart")]
        [Translate(Idiom.English, "TokenSmart")]
        [Translate(Idiom.Portuguese, "TokenSmart")]
        [Translate(Idiom.Spanish, "TokenSmart")]

        [beew4y.BPA.Essential.Order(2)]
        public string TokenSmart { get; set; }


        [Input(PropertyType.String, "JsonEntrada")]
        [Translate(Idiom.English, "JsonEntrada")]
        [Translate(Idiom.Portuguese, "JsonEntrada")]
        [Translate(Idiom.Spanish, "JsonEntrada")]

        [beew4y.BPA.Essential.Order(3)]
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
            PedidoVenda DadosPedido = null;
            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();


            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            if (Fluxo == "Envio")
            {
                var DadosEnt = new ClasseEntrada();

                LogProcesso.AdicionarLog("Inicio de execução.",
                       $@"Select de Dados com pedido e empresa ");
                LogExec = LogProcesso;

                DadosEnt = JsonConvert.DeserializeObject<ClasseEntrada>(JsonEntrada);

                string resultados = "";
                try
                {
                    cmd.Connection = conexao.conectar();
                    cmd.CommandText =
                            $@"select
                            p.EmpCod,
                            p.PedVendaNum,
                            ItPedVendaSeq,
							P.PedVendaNumPedEnt as PedMagento,
							PU.USERIDCotSmart as CotacaoSmatr,
                            PO.ProdCodAlt as SKU,
                            PO.ProdNome as NomeProd,
                            ItPedVendaQtd as Quantidade,
                            ItPedVendaPesoUnit as PesoUnitario,
                            ItPedVendaPesoTot as PesoTotal,
                            ItPedVendaProdAltura as Altura,
                            ItPedVendaProdLargura as Largura,
                            ItPedVendaProdComprimento as Comprimento,
                            ItPedVendaValUnit as ValorUnitario,
                            ItPedVendaValTot as ValorTotalItem, 
                            P.PedVendaValTotal as TotalPed, 
                            E.EmpNome as sender_name,
                            E.EmpCpfCgc as sender_document,
                            E.EmpCep as sender_zipcode,
                            E.EmpEnder as sender_street,
                            E.EmpEnderNo as sender_number,
                            E.EmpBair as sender_neighborhood,
                            IIf(E.EmpEnderComp Is Null Or E.EmpEnderComp = '' Or Trim(E.EmpEnderComp) = '', ' - ', E.EmpEnderComp) as sender_complement ,
                            E.EmpFone2 as sender_phone,
                            E.EmpEmail as sender_email,
                            ET.EntCpfCgc as destiny_document,
                            ET.EntNome as destiny_name,
                            IIf(P.PEDVENDAENDERENTREGAOMESMO = 'Não', EC.ENDERENTCEP, ET.EntCep) as destiny_zipcode,
                            IIf(P.PEDVENDAENDERENTREGAOMESMO = 'Não', EC.ENDERENT, ET.EntEnder) as destiny_street,
                            IIf(P.PEDVENDAENDERENTREGAOMESMO = 'Não', EC.ENDERENTNO, ET.EntEnderNo) as destiny_number,
                            IIf(P.PEDVENDAENDERENTREGAOMESMO = 'Não', EC.ENDERENTBAIR, ET.EntBair) as destiny_neighborhood,
                            IIf(
                            P.PEDVENDAENDERENTREGAOMESMO = 'Não',
                            IIf(EC.ENDERENTCOMP Is Null Or Trim(EC.ENDERENTCOMP) = '', ' - ', EC.ENDERENTCOMP),
                            IIf(ET.EntEnderComp Is Null Or Trim(ET.EntEnderComp) = '', ' - ', ET.EntEnderComp)
                            ) as destiny_complement,
                            IIF(ISNULL(EF.EntFoneNum, '') = '', '', ISNULL(EF.EntFoneDDD, '') + EF.EntFoneNum) AS destiny_phone,
                            IIF(EW.EntWebEmail IS NULL, '', EW.EntWebEmail) AS destiny_email, 
                            'Destinatário final ' + PU.USERnomeEntrega + '.'  as observation, 
							NTT.NFETransChvAcesso as ChaveNF, 
							IIF(UN.USERordernumberSmart Is NULL , '', UN.USERordernumberSmart)  as OrderNum,
							IIF(UN.USERorderidSmart Is NULL , '', UN.USERorderidSmart)  as OrderID,
							IIF(UN.USERtrackingcodeSmart Is NULL , '', UN.USERtrackingcodeSmart)  as TrackingID 


                            from Item_ped_venda I 
                            Inner join Ped_venda P on P.pedvendanum = I.pedvendanum and I.EmpCod = P.Empcod 
                            Inner Join U_PED_VENDA PU on PU.EMPCOD = P.EmpCod and P.PedVendaNum = PU.PEDVENDANUM
                            Inner join produto PO  on PO .ProdCodEstr =  I.ProdCodEstr and PO.TipoProdCod <> '08'
                            Inner Join EMPRESA_FILIAL E on P.EmpCod = E.EmpCod
                            Inner Join ENTIDADE ET on ET.EntCod = P.EntCod
                            Left Join ENT_FONE EF on ET.EntCod = EF.EntCod and EF.EntFonePrinc = 'Sim'
                            Left Join ENT_WEB EW on ET.EntCod = EW.EntCod and EW.EntWebEmailPrinc = 'Sim'
                            Left Join ENDER_ENT EC on EC.EntCod = P.EntCod and EC.EnderSeq = P.PEDVENDAENDERENTSEQENTREGA
	                        Inner Join Nota_fiscal NT on NT.EmpCod = p.EmpCod and NT.NFPedVenda = P.PedVendaNum
							Left Join NOTA_FISCAL_ELETRONICA_TRANS NTT on NTT.EmpCod = P.EmpCod and NTT.CtrlDFModForm  = NT.CtrlDFModForm and NTT.CtrlDFSerie = NT.CtrlDFSerie And NTT.NFNum = NT.NFNum
							Left Join U_NOTA_FISCAL UN on UN.EmpCod = P.EmpCod and UN.CtrlDFModForm  = NT.CtrlDFModForm and UN.CtrlDFSerie = NT.CtrlDFSerie And UN.NFNum = NT.NFNum
                            
                            where P.EmpCod = @Empresa
                            and P.PedVendaNum = @numero;

                             ";
                    // Validar se tem telefone e email , se não tiver  Saida de erro e avisar 


                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Empresa", DadosEnt.EMPRESA);
                    cmd.Parameters.AddWithValue("@numero", DadosEnt.CODIGO_PEDIDO);
                    try
                    {
                        LogProcesso.AdicionarLog("Execução.", $@"Atribuição de Dados ao Classe de envio de  pedido");
                        LogExec = LogProcesso;

                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read()) // Se houver resultado
                        {
                            if (DadosPedido == null)
                            {
                                DadosPedido = new PedidoVenda();
                                DadosPedido.EmpCod = reader["EmpCod"].ToString();
                                DadosPedido.PedVendaNum = reader["PedVendaNum"].ToString();
                                DadosPedido.ChaveNota = reader["ChaveNF"] == DBNull.Value ? null : reader["ChaveNF"].ToString();
                                DadosPedido.TotalPed = reader["TotalPed"].ToString();
                                DadosPedido.PedMagento = reader["PedMagento"].ToString();
                                DadosPedido.CotacaoSmart = reader["CotacaoSmatr"].ToString();


                                DadosPedido.SenderName = reader["sender_name"].ToString();
                                DadosPedido.SenderDocument = reader["sender_document"].ToString();
                                DadosPedido.SenderZipcode = reader["sender_zipcode"].ToString();
                                DadosPedido.SenderStreet = reader["sender_street"].ToString();
                                DadosPedido.SenderNumber = reader["sender_number"].ToString();
                                DadosPedido.SenderNeighborhood = reader["sender_neighborhood"].ToString();
                                DadosPedido.SenderComplement = reader["sender_complement"].ToString();
                                DadosPedido.SenderPhone = reader["sender_phone"].ToString();
                                DadosPedido.SenderEmail = reader["sender_email"].ToString();

                                DadosPedido.DestinyDocument = reader["destiny_document"].ToString();
                                DadosPedido.DestinyName = reader["destiny_name"].ToString();
                                DadosPedido.DestinyZipcode = reader["destiny_zipcode"].ToString();
                                DadosPedido.DestinyStreet = reader["destiny_street"].ToString();
                                DadosPedido.DestinyNumber = reader["destiny_number"].ToString();
                                DadosPedido.DestinyNeighborhood = reader["destiny_neighborhood"].ToString();
                                DadosPedido.DestinyComplement = reader["destiny_complement"].ToString();
                                DadosPedido.DestinyPhone = reader["destiny_phone"].ToString();
                                DadosPedido.DestinyEmail = reader["destiny_email"].ToString();

                                DadosPedido.Observation = reader["observation"].ToString();
                                DadosPedido.freight_order_id = reader["OrderID"].ToString();
                                DadosPedido.freight_order_number = reader["OrderNum"].ToString();
                                DadosPedido.freight_order_tracking_code = reader["TrackingID"].ToString();




                            }
                            ItemPedidoVenda item = new ItemPedidoVenda();

                            item.ItPedVendaSeq = int.TryParse(reader["ItPedVendaSeq"]?.ToString(), out var seq)
                                ? seq
                                : 0;

                            item.SKU = reader["SKU"]?.ToString();
                            item.NomeProd = reader["NomeProd"]?.ToString();

                            //if (decimal.TryParse(reader["Quantidade"]?.ToString(), NumberStyles.Number, new CultureInfo.InvariantCulture (), out var qtd))
                            //    item.Quantidade = (int)Math.Truncate(qtd);
                            //else
                            //    item.Quantidade = 1;

                            var qtdStr = reader["Quantidade"]?.ToString()?.Replace(".", ",");

                            item.Quantidade = decimal.TryParse(qtdStr, NumberStyles.Number, new CultureInfo("pt-BR"), out var qtd)
                                ? (int)Math.Truncate(qtd)
                                : 1;

                            if (decimal.TryParse(
                                    reader["PesoUnitario"]?.ToString(),
                                    NumberStyles.Number,
                                    new CultureInfo("pt-BR"),
                                    out var pUnitParsed) && pUnitParsed > 0)
                            {
                                item.PesoUnitario = Math.Truncate(pUnitParsed * 100m) / 100m;
                            }
                            else
                            {
                                item.PesoUnitario = 0.100m;
                            }

                            if (decimal.TryParse(reader["PesoTotal"]?.ToString(), NumberStyles.Number, new CultureInfo("pt-BR"), out var pTotalParsed))
                                item.PesoTotal = Math.Truncate(pTotalParsed * 100m) / 100m;
                            else
                                item.PesoTotal = 0;
                            if (item.PesoTotal == 0)
                            { item.PesoTotal =  item.PesoUnitario* item.Quantidade;}


                            if (decimal.TryParse(reader["Altura"]?.ToString(), NumberStyles.Number, new CultureInfo("pt-BR"), out var altura))
                                item.Altura = (int)Math.Truncate(altura * 100);
                            else
                                item.Altura = 10;
                            if (item.Altura == 0)
                                item.Altura = 10;

                            if (decimal.TryParse(reader["Largura"]?.ToString(), NumberStyles.Number, new CultureInfo("pt-BR"), out var largura))
                                item.Largura = (int)Math.Truncate(largura * 100);
                            else
                                item.Largura = 10;
                            if (item.Largura == 0)
                                item.Largura = 10;


                            if (decimal.TryParse(reader["Comprimento"]?.ToString(), NumberStyles.Number, new CultureInfo("pt-BR"), out var comprimento))
                                item.Comprimento = (int)Math.Truncate(comprimento * 100);
                            else
                                item.Comprimento = 10;
                            if (item.Comprimento == 0)
                                item.Comprimento = 10;


                            var vUnitStr = reader["ValorUnitario"]?.ToString()?.Replace(".", ",");

                            item.ValorUnitario = decimal.TryParse(vUnitStr, NumberStyles.Number, new CultureInfo("pt-BR"), out var vUnit)
                                ? Math.Truncate(vUnit * 100) / 100
                                : 0m;

                            var vTotalStr = reader["ValorTotalItem"]?.ToString()?.Replace(".", ",");

                            item.ValorTotalItem = decimal.TryParse(vTotalStr, NumberStyles.Number, new CultureInfo("pt-BR"), out var vTotal)
                                ? Math.Truncate(vTotal * 100) / 100
                                : 0m;


                            DadosPedido.Itens.Add(item);
                        }

                 

                    }
                    catch (Exception ex)
                    {
                        resultados = "false";
                        LogProcesso.AdicionarLog("Erro na Atribuição do Classe.", $@"Erro na atribuição de dados selct para Classe de envio {ex.Message}");
                        LogExec = LogProcesso; 
                    }
                    finally
                    {
                        conexao.desconectar();
                    }


                    #region Regras de validação 

                    LogProcesso.AdicionarLog("Pos atribuir a Classe", $@" Validando se telefoe ou Email são vazios, DadosPedido.DestinyPhone: {DadosPedido.DestinyPhone} e DadosPedido.DestinyEmail {DadosPedido.DestinyEmail} ");
                    LogExec = LogProcesso;

                    if (string.IsNullOrWhiteSpace(DadosPedido.DestinyPhone) || DadosPedido.DestinyPhone.Length < 5)
                        throw new InvalidOperationException("Validação falhou: o campo DestinyNumber ( Numero de Telefone do Cliente ) é obrigatório e não foi informado.");

                    if (string.IsNullOrWhiteSpace(DadosPedido.DestinyEmail))
                        throw new InvalidOperationException("Validação falhou: o campo DestinyEmail ( Email do clinete ) é obrigatório e não foi informado.");

                    LogProcesso.AdicionarLog("Pos atribuir a Classe", $@" Passou da validação de Telefone e email ");
                    LogExec = LogProcesso;
                    #endregion

                    if (string.IsNullOrWhiteSpace(DadosPedido.freight_order_id))
                    {
                        try
                        {
                            LogProcesso.AdicionarLog("Entrou no Envio de Pedido.",$@"Entrou no processo de envio  de pedido, atribuição de http ");
                            LogExec = LogProcesso;

                            var httpClientHandler = new HttpClientHandler();
                            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                            {
                                return true;
                            };
                            LogProcesso.AdicionarLog("Entrou no Envio de Pedido.", $@"Criou o Http");
                            LogExec = LogProcesso;
                            using (var client = new HttpClient(httpClientHandler))
                            {

                                LogProcesso.AdicionarLog("Entrou no Envio de Pedido.", $@"Dentro do using.");
                                LogExec = LogProcesso;

                                client.Timeout = TimeSpan.FromMinutes(5);

                                if (!string.IsNullOrEmpty(TokenSmart))
                                    client.DefaultRequestHeaders.Add("token", TokenSmart);

                                if (!client.DefaultRequestHeaders.Contains("Accept"))
                                    client.DefaultRequestHeaders.Add("Accept", "application/json");



                                LogProcesso.AdicionarLog(" Envio do Pedido.","Atribuição de dados ao Json de Envio");
                                LogExec = LogProcesso;

                                int QuantidadeVolumes = 0;
                                EnvioPedido envio = new EnvioPedido();


                                LogProcesso.AdicionarLog(" Envio do Pedido.", "Criou Classe ");
                                LogExec = LogProcesso;
                                
                                     envio.external_order_id = DadosPedido.PedMagento;
                                     envio.external_id = DadosPedido.PedVendaNum + " - " + DadosEnt.EMPRESA;
                                     envio.external_commerce_id =  DadosPedido.PedMagento;
                                     envio.external_origin = "Alvo";
                                     envio.integration_id = "4309a019-59c2-4f97-94d2-c7c132271ff8";

                                    envio.freightContentStatement = new FreightContentStatement();

                                    envio.freightContentStatement.nfe_key = DadosPedido.ChaveNota;

                                    envio.freightContentStatement.sender_name = DadosPedido.SenderName;
                                    envio.freightContentStatement.sender_document = DadosPedido.SenderDocument;
                                    envio.freightContentStatement.sender_zipcode = DadosPedido.SenderZipcode;
                                    envio.freightContentStatement.sender_street = DadosPedido.SenderStreet;
                                    envio.freightContentStatement.sender_number = DadosPedido.SenderNumber;
                                    envio.freightContentStatement.sender_neighborhood = DadosPedido.SenderNeighborhood;
                                    envio.freightContentStatement.sender_complement = DadosPedido.SenderComplement;
                                    envio.freightContentStatement.sender_phone = DadosPedido.SenderPhone;
                                    envio.freightContentStatement.sender_email = DadosPedido.SenderEmail;

                                    LogProcesso.AdicionarLog(" Envio do Pedido.", $" Dentro da atribuição {DadosPedido.Observation}");
                                    LogExec = LogProcesso;

                                    envio.freightContentStatement.observation = DadosPedido.Observation;

                                    envio.freightContentStatement.destiny_document = DadosPedido.DestinyDocument;
                                    envio.freightContentStatement.destiny_name = DadosPedido.DestinyName;
                                    envio.freightContentStatement.destiny_zipcode = DadosPedido.DestinyZipcode;
                                    envio.freightContentStatement.destiny_street = DadosPedido.DestinyStreet;
                                    envio.freightContentStatement.destiny_phone = DadosPedido.DestinyPhone;
                                    envio.freightContentStatement.destiny_number = DadosPedido.DestinyNumber;
                                    envio.freightContentStatement.destiny_neighborhood = DadosPedido.DestinyNeighborhood;
                                    envio.freightContentStatement.destiny_complement = DadosPedido.DestinyComplement;
                                    envio.freightContentStatement.destiny_email = DadosPedido.DestinyEmail;

                                    envio.freightContentStatement.adjusted_volume_quantity = 1;


                                    LogProcesso.AdicionarLog(" Envio do Pedido.", " Atribuido dados principais para envio ");
                                    LogExec = LogProcesso;


                                    foreach (var item in DadosPedido.Itens)
                                    {

                                        FreightItem freightItem = new FreightItem();

                                    freightItem.description = item.NomeProd;
                                    freightItem.amount = item.Quantidade;

                                    freightItem.unit_price = item.ValorUnitario;
                                    freightItem.total_price = item.ValorTotalItem;
                                    freightItem.weight = item.PesoUnitario;

                                    freightItem.height = item.Altura;
                                    freightItem.width = item.Largura;
                                    freightItem.length = item.Comprimento;

                                    QuantidadeVolumes++;
                                        //Incluir regra de EAN/Rec Pedido  ou SKU 

                                        LogProcesso.AdicionarLog(" Envio do Pedido.", $" Dentro do foreach , passagem {QuantidadeVolumes}");
                                        LogExec = LogProcesso;

                                        if (!string.IsNullOrEmpty(item.SKU))
                                        {
                                            freightItem.sku.Add(item.SKU);
                                        }

                                        envio.freightContentStatement.items.Add(freightItem);
                                    }
                                    LogProcesso.AdicionarLog(" Envio do Pedido.", "Saio da atribuiçao");
                                    LogExec = LogProcesso;

                                    envio.freightContentStatement.adjusted_volume_quantity = QuantidadeVolumes;



                                LogProcesso.AdicionarLog("Fluxo de envio de pedido.", $@"Antes de atribuir Json");
                                LogExec = LogProcesso;

                                var json = JsonConvert.SerializeObject(envio, new JsonSerializerSettings
                                {
                                    NullValueHandling = NullValueHandling.Include
                                });

                                //Console.WriteLine(json);
                                LogProcesso.AdicionarLog("Fluxo de envio de pedido.", $@"Depois  de atribuir  Json  : {json}");
                                LogExec = LogProcesso;

                                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                                var result = client
                                    .PostAsync(Dominio + "/dc-create?quote_service_id=" + DadosPedido.CotacaoSmart, stringContent)
                                    .Result;

                                var content = result.Content.ReadAsStringAsync().Result;
                                Result = content;
                                dynamic retorno = JsonConvert.DeserializeObject(content);

                                LogProcesso.AdicionarLog("Fluxo de envio de pedido.", $@" Envio: {retorno}");
                                LogExec = LogProcesso;

                                // Primeiro valida se existe erro lógico no JSON
                                if (retorno.type != null && retorno.type.ToString() == "HttpResponseError")
                                {
                                    Success = false;

                                    Message = retorno.message;

                                    LogProcesso.AdicionarLog("Erro no Pedido.", $" Erro :{Message}");
                                    LogExec = LogProcesso;

                                    if (Message == null)
                                    {
                                        Message = "Erro não identificado no retorno da API.";

                                        LogProcesso.AdicionarLog("Erro no Pedido.", $" Erro :{Message}");
                                        LogExec = LogProcesso;
                                    }
                                }
                                else if (result.IsSuccessStatusCode)
                                {

                                    LogProcesso.AdicionarLog("Sucesso na inclusão do Pedido.", " Entrou na atribuição do camos Smart ");
                                    LogExec = LogProcesso;
                                    Success = true;


                                    //dynamic testex = JsonConvert.DeserializeObject(content);
                                    //Console.WriteLine(testex);

                                    DadosPedido.freight_order_id = retorno.result.freight_order_id;
                                    DadosPedido.freight_order_number = retorno.result.freight_order_number.ToString();
                                    DadosPedido.freight_order_tracking_code = retorno.result.freight_order_tracking_code;
                                }
                                else
                                {
                                    Success = false;

                                    dynamic testex = JsonConvert.DeserializeObject(content);

                                    Message = testex.FriendlyInnerExceptionMessage;

                                    if (Message == null)
                                    {
                                        Message = testex.Message;
                                    }

                                    LogProcesso.AdicionarLog("Erro no Pedido retorno != 200.", $" Erro :{Message}");
                                    LogExec = LogProcesso;

                                    LogProcesso.AdicionarLog("Erro no Pedido retorno != 200.", $" Content :{testex}");
                                    LogExec = LogProcesso;


                                }


                            }

                        }
                        catch (Exception ex)
                        {
                            Success = false;
                            Message = ex.Message;
                            LogProcesso.AdicionarLog("Erro no Pedido", $"Saida Cath do try do pedido , Mensagem: {Message} ");
                            LogExec = LogProcesso;
                            
                            throw new InvalidOperationException($" Houve um erro na try  de processo da Envio de pedido. Mensagem : {Message} ");

                        }

                    }

                    string EtiquetaUm = "";
                    string EtiquetaDois = "";
                    string EtiquetaTres = "";
                    string EtiquetaQuatro = "";
                    string EtiquetaCinco = "";
                    string EtiquetaSeis = "";
                    string VolumesExtra = "";
                    LogProcesso.AdicionarLog("Fluxo de envio de Etiqueta .", $@" Antes da Entrada do fluxo");
                    LogExec = LogProcesso;
                   
                    //if (!string.IsNullOrWhiteSpace(DadosPedido.freight_order_id))
                    //{
                    //    LogProcesso.AdicionarLog("Fluxo de envio de Etiqueta .", $@" Depois  da Entrada do fluxo");
                    //    LogExec = LogProcesso;
                    //    try
                    //    {

                    //        LogProcesso.AdicionarLog("Fluxo de envio de Etiqueta .", $@" Antes da criação do http");
                    //        LogExec = LogProcesso;
                    //        var httpClientHandler = new HttpClientHandler();
                    //        httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                    //        {
                    //            return true;
                    //        };
                    //        Etiqueta envioEtiq = new Etiqueta();


                    //        LogProcesso.AdicionarLog("Fluxo de envio de Etiqueta .", $@" Depois  da criação do http");
                    //        LogExec = LogProcesso;

                    //        using (var client = new HttpClient(httpClientHandler))
                    //        {
                    //            client.Timeout = TimeSpan.FromMinutes(5);

                    //            if (!string.IsNullOrEmpty(TokenSmart))
                    //                client.DefaultRequestHeaders.Add("token", TokenSmart);

                    //            if (!client.DefaultRequestHeaders.Contains("Accept"))
                    //                client.DefaultRequestHeaders.Add("Accept", "application/json");



                    //            //Atribui Pedido 

                    //            envioEtiq.order_ids.Add(DadosPedido.freight_order_id);



                    //            LogProcesso.AdicionarLog("Fluxo de envio de Etiqueta .", $@" Antes  da criação do Json  - OrderID {envioEtiq.order_ids}");
                    //            LogExec = LogProcesso;


                    //            var json = JsonConvert.SerializeObject(envioEtiq, new JsonSerializerSettings
                    //            {
                    //                NullValueHandling = NullValueHandling.Include
                    //            });


                    //            LogProcesso.AdicionarLog("Fluxo de envio de Etiqueta .", $@" Depois  da criação do Json  -  {json}");
                    //            LogExec = LogProcesso;

                    //            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                    //            var result = client
                    //                .PostAsync(Dominio + "/ticket-pdf", stringContent)
                    //                .Result;

                    //            var content = result.Content.ReadAsStringAsync().Result;
                    //            Result = content;



                    //            dynamic retorno = JsonConvert.DeserializeObject(content);


                    //            LogProcesso.AdicionarLog("Fluxo de envio de Etiqueta .", $@" Depois  da Envio  do Json  -  {retorno}");
                    //            LogExec = LogProcesso;


                    //            if (retorno.type != null && retorno.type.ToString() == "HttpResponseError")
                    //            {
                    //                Success = false;

                    //                Message = retorno.message;

                    //                if (Message == null)
                    //                {
                    //                    Message = "Erro não identificado no retorno da API.";
                    //                }

                    //                LogProcesso.AdicionarLog("Erro na Geração de Etiquetas.", $" Erro :{Message}");
                    //                LogExec = LogProcesso;

                    //            }
                    //            else if (result.IsSuccessStatusCode)
                    //            {
                    //                Success = true;

                    //                dynamic retornoSucesso = JsonConvert.DeserializeObject(content);

                    //                List<string> listaVolumesExtras = new List<string>();

                    //                try
                    //                {
                    //                    foreach (var ticket in retornoSucesso.tickets)
                    //                    {
                    //                        int contador = 0;

                    //                        LogProcesso.AdicionarLog("Entrou na analise do retorno.", "Gerando String das Etiquetas");
                    //                        LogExec = LogProcesso;

                    //                        foreach (var volume in ticket.volumes)
                    //                        {
                    //                            string barcode = (string)volume.barcode;

                    //                            contador++;

                    //                            if (contador == 1) EtiquetaUm = barcode;
                    //                            else if (contador == 2) EtiquetaDois = barcode;
                    //                            else if (contador == 3) EtiquetaTres = barcode;
                    //                            else if (contador == 4) EtiquetaQuatro = barcode;
                    //                            else if (contador == 5) EtiquetaCinco = barcode;
                    //                            else if (contador == 6) EtiquetaSeis = barcode;
                    //                            else
                    //                            {
                    //                                listaVolumesExtras.Add(barcode);
                    //                            }
                    //                        }

                    //                        VolumesExtra = string.Join(";", listaVolumesExtras);
                    //                        listaVolumesExtras.Clear();
                    //                    }

                    //                    LogProcesso.AdicionarLog("Sucesso na Geração de Etiquetas.", "Etiquetas atribuídas com sucesso.");
                    //                    LogExec = LogProcesso;
                    //                }
                    //                catch (Exception ex)
                    //                {
                    //                    Success = false;
                    //                    PossuiErro = true;

                    //                    Message = "Erro na Atribuição das Etiquetas " + ex.Message;

                    //                    LogProcesso.AdicionarLog("Erro na atribuição da Etiqueta.", $" Dados {Message}");
                    //                    LogExec = LogProcesso;
                    //                }

                    //            }
                    //            else
                    //            {
                    //                Success = false;

                    //                dynamic testex = JsonConvert.DeserializeObject(content);

                    //                Message = testex.FriendlyInnerExceptionMessage;

                    //                if (Message == null)
                    //                {
                    //                    Message = testex.Message;
                    //                }

                    //                LogProcesso.AdicionarLog("Erro na Geração de Etiquetas retorno != 200.", $" Erro :{Message}");
                    //                LogExec = LogProcesso;

                    //                LogProcesso.AdicionarLog("Erro na Geração de Etiquetas retorno != 200.", $" Content :{testex}");
                    //                LogExec = LogProcesso;
                    //            }


                    //        }

                    //    }
                    //    catch (Exception ex)
                    //    {

                    //        Success = false;
                    //        Message = ex.Message;
                    //        LogProcesso.AdicionarLog("Erro no etiqueta ", $"Saida Cath do try do Etiqueta , Mensagem: {Message} ");
                    //        LogExec = LogProcesso;
                            
                    //        throw new InvalidOperationException(" Houve um erro na try  de processo da Etiqueta.");

                    //    }



                    //}
                    //else
                    //{
                    //    Success = false;


                    //    LogProcesso.AdicionarLog(" O Campos de IDStamr estava vazio ou null.", " Erro critico no processo");
                    //    LogExec = LogProcesso;
                    // }

                    LogProcesso.AdicionarLog(" O Update de IDStamr  e Etiquetas.", " Antes de realizar ");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                        cmd.CommandText = @"
                                UPDATE U
                                SET 
                                    U.USERordernumberSmart = @OrderNum,
                                    U.USERorderidSmart = @OrderID,
                                    U.USERtrackingcodeSmart = @Rastreio,
                                    U.USEREtiquetaUm = @EtiquetaUm,
                                    U.USEREtiquetaDois = @EtiquetaDois,
                                    U.USEREtiquetaTres = @EtiquetaTres,
                                    U.USEREtiquetaQuatro = @EtiquetaQuatro,
                                    U.USEREtiquetaCinco = @EtiquetaCinco,
                                    U.USEREtiquetaSeis = @EtiquetaSeis,
                                    U.USERbarcodeSmart = @VolumesExtra
                                FROM U_NOTA_FISCAL U
                                INNER JOIN Nota_fiscal N
                                    ON U.EMPCOD = N.EMPCOD 
                                   AND U.CTRLDFMODFORM = N.CTRLDFMODFORM 
                                   AND U.CTRLDFSERIE = N.CTRLDFSERIE  
                                   AND N.NFNUM = U.NFNUM
                                WHERE N.NFPedVenda = @numero
                                   AND N.EmpCod = @Empresa

                            ";

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@Empresa", DadosEnt.EMPRESA); // se precisar, mas não usado no WHERE aqui
                        cmd.Parameters.AddWithValue("@numero", DadosEnt.CODIGO_PEDIDO);

                        cmd.Parameters.AddWithValue("@OrderNum", DadosPedido.freight_order_number ?? "");
                        cmd.Parameters.AddWithValue("@OrderID", DadosPedido.freight_order_id ?? "");
                        cmd.Parameters.AddWithValue("@Rastreio", DadosPedido.freight_order_tracking_code ?? "");
                        cmd.Parameters.AddWithValue("@EtiquetaUm", EtiquetaUm ?? "");
                        cmd.Parameters.AddWithValue("@EtiquetaDois", EtiquetaDois ?? "");
                        cmd.Parameters.AddWithValue("@EtiquetaTres", EtiquetaTres ?? "");
                        cmd.Parameters.AddWithValue("@EtiquetaQuatro", EtiquetaQuatro ?? "");
                        cmd.Parameters.AddWithValue("@EtiquetaCinco", EtiquetaCinco ?? "");
                        cmd.Parameters.AddWithValue("@EtiquetaSeis", EtiquetaSeis ?? "");
                        cmd.Parameters.AddWithValue("@VolumesExtra", VolumesExtra ?? "");

                        try
                        {
                            LogProcesso.AdicionarLog("Atualização dos campos da nota fiscal.", "Update final");
                            LogExec = LogProcesso;

                            int linhasAfetadas = cmd.ExecuteNonQuery();

                            if (linhasAfetadas > 0)
                            {
                                Success = true;
                            }
                            else
                            {
                                Success = false;
                            }
                        }
                        catch
                        {

                            LogProcesso.AdicionarLog("Atualização dos campos da nota fiscal.", " Erro no Update final");
                            LogExec = LogProcesso;

                            LogProcesso.AdicionarLog("Dados do Update",
                                $@"UPDATE U_NOTA_FISCAL SET USERordernumberSmart = '{DadosPedido.freight_order_number ?? ""}', USERorderidSmart = '{DadosPedido.freight_order_id ?? ""}', USERtrackingcodeSmart = '{DadosPedido.freight_order_tracking_code ?? ""}', USEREtiquetaUm = '{EtiquetaUm ?? ""}', USEREtiquetaDois = '{EtiquetaDois ?? ""}', USEREtiquetaTres = '{EtiquetaTres ?? ""}', USEREtiquetaQuatro = '{EtiquetaQuatro ?? ""}', USEREtiquetaCinco = '{EtiquetaCinco ?? ""}', USEREtiquetaSeis = '{EtiquetaSeis ?? ""}', USERbarcodeSmart = '{VolumesExtra ?? ""}' FROM U_NOTA_FISCAL U INNER JOIN Nota_fiscal N ON U.EMPCOD = N.EMPCOD AND U.CTRLDFMODFORM = N.CTRLDFMODFORM AND U.CTRLDFSERIE = N.CTRLDFSERIE AND N.NFNUM = U.NFNUM WHERE N.NFPedVenda = '{DadosEnt.CODIGO_PEDIDO}' AND N.EmpCod = '{DadosEnt.EMPRESA}'"
                            );
                            LogExec = LogProcesso;

                            resultados = "false";
                        }
                   

                }
                catch (Exception ex)
                {
                    Success = false;
                    Message = ex.Message;

                }

                ////Debag ver log em cw
                //if (LogProcesso != null && LogProcesso.ItensLog != null && LogProcesso.ItensLog.Count > 0)
                //{
                //    foreach (var item in LogProcesso.ItensLog)
                //    {
                //        Console.WriteLine("--------------------------------------------------");
                //        Console.WriteLine("ID: " + item.Id);
                //        Console.WriteLine("Processo: " + item.Processo);
                //        Console.WriteLine("Descrição: " + item.Descrição);
                //    }
                //    Console.WriteLine("");
                //    Console.WriteLine("---------------- Saida Final de Variaveis ----------------");
                //    Console.WriteLine("Secess: " + Success);
                //    Console.WriteLine("Message: " + Message);


                //}
                //else
                //{
                //    Console.WriteLine("Nenhum log registrado no processo.");
                //}
                //Console.WriteLine("FIM");
            }
            else
            {



                LogProcesso.AdicionarLog("Execução de insert",
                $@"Início do processo com inclusão de segurança de dados PED_VENDA para U_PED_VENDA.");
                LogExec = LogProcesso;

                cmd.Connection = conexao.conectar();
                cmd.CommandText = $@"
                        INSERT INTO U_PED_VENDA (EMPCOD, PEDVENDANUM)  
                                  SELECT P.EMPCOD, P.PEDVENDANUM  
                                  FROM PED_VENDA P  
                                  LEFT JOIN U_PED_VENDA U  
                                      ON P.EmpCod = U.EMPCOD  
                                      AND P.PEDVENDANUM = U.PEDVENDANUM  
                                  WHERE U.PEDVENDANUM IS NULL";

                cmd.ExecuteNonQuery();



                LogProcesso.AdicionarLog("Execução de insert",
                $@"Início do processo com inclusão de segurança de dados NOTA_FISCAL para U_NOTA_FISCAL.");
                LogExec = LogProcesso;

                cmd.Connection = conexao.conectar();
                cmd.CommandText = $@"
			                      INSERT INTO U_NOTA_FISCAL (EMPCOD, CTRLDFMODFORM, CTRLDFSERIE, NFNUM)  
                    SELECT N.EMPCOD, N.CTRLDFMODFORM, N.CTRLDFSERIE, N.NFNUM  
                    FROM Nota_fiscal N  
                    LEFT JOIN U_NOTA_FISCAL UN  
                        ON UN.EmpCod = N.EmpCod 
                       AND UN.CtrlDFModForm = N.CtrlDFModForm 
                       AND UN.CtrlDFSerie = N.CtrlDFSerie 
                       AND UN.NFNum = N.NFNum  
                    WHERE UN.NFNum IS NULL";

                cmd.ExecuteNonQuery();


                LogProcesso.AdicionarLog("Inicio de execução Consulta.",
                          $@"Select de Dados");
                LogExec = LogProcesso;


                cmd.Connection = conexao.conectar();
                cmd.CommandText = $@"
                        SELECT UP.EMPCOD, UP.PEDVENDANUM
                        FROM U_PED_VENDA UP
                        INNER JOIN NOTA_FISCAL N 
                            ON UP.EMPCOD = N.EmpCod 
                           AND UP.PEDVENDANUM = N.NFPedVenda
                           AND (N.CtrlDFModForm = 'NF-e' OR N.CtrlDFModForm = 'NFS-e')
                           AND N.NFCancelada = 'Não'
                        INNER JOIN NOTA_FISCAL_ELETRONICA_TRANS NT
                            ON NT.EmpCod = N.EmpCod 
                           AND NT.CtrlDFModForm = N.CtrlDFModForm
                           AND NT.CtrlDFSerie = N.CtrlDFSerie
                           AND NT.NFNum = N.NFNum
                           AND NT.NFETransCodStatRet = '100'
                        INNER JOIN U_NOTA_FISCAL UN
                            ON UN.EmpCod = N.EmpCod
                           AND UN.CtrlDFModForm = N.CtrlDFModForm
                           AND UN.CtrlDFSerie = N.CtrlDFSerie
                           AND UN.NFNum = N.NFNum
                         WHERE UP.USERIDCotSmart IS NOT NULL
                        AND UP.USERIDCotSmart <> ''
                        AND (UN.USERorderidSmart IS NULL OR UN.USERorderidSmart = '')
                        AND (UN.USERtrackingcodeSmart IS NULL OR UN.USERtrackingcodeSmart = '')

                        UNION ALL

                        -- Seleciona pedidos com outros tipos de nota
                        SELECT UP.EMPCOD, UP.PEDVENDANUM
                        FROM U_PED_VENDA UP
                        INNER JOIN NOTA_FISCAL N 
                            ON UP.EMPCOD = N.EmpCod 
                           AND UP.PEDVENDANUM = N.NFPedVenda
                           AND (N.CtrlDFModForm <> 'NF-e' AND N.CtrlDFModForm <> 'NFS-e')
                           AND N.NFCancelada = 'Não'
                        INNER JOIN U_NOTA_FISCAL UN
                            ON UN.EmpCod = N.EmpCod
                           AND UN.CtrlDFModForm = N.CtrlDFModForm
                           AND UN.CtrlDFSerie = N.CtrlDFSerie
                           AND UN.NFNum = N.NFNum
                        WHERE UP.USERIDCotSmart IS NOT NULL
                        AND UP.USERIDCotSmart <> ''
                        AND (UN.USERorderidSmart IS NULL OR UN.USERorderidSmart = '')
                        AND (UN.USERtrackingcodeSmart IS NULL OR UN.USERtrackingcodeSmart = '')
                        AND N.NFDataDig < DATEADD(MINUTE, -10, GETDATE());";

                cmd.Parameters.Clear();
                List<ListSaida> ListaSaida = new List<ListSaida>();
                try
                {
                    LogProcesso.AdicionarLog("Execução.",
                    $@"Select de Dados com pedido e empresa ");
                    LogExec = LogProcesso;

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read()) // Se houver resultado
                    {

                        ListSaida obj = new ListSaida();
                            obj.Empresa = reader["EMPCOD"].ToString();
                            obj.Pedido = reader["PEDVENDANUM"].ToString();

                        ListaSaida.Add(obj);
                        

                    }
                    ListSaida = ListaSaida;
                     Success = true;
                 
                }
                catch (Exception ex)
                {
                    LogProcesso.AdicionarLog("Erro na Execução do Select",
                        $@"Mensagem: {ex.Message} | StackTrace: {ex.StackTrace}");
                    LogExec = LogProcesso;

                    Success = false;
                    ListSaida = ListaSaida;
                }

                //foreach (var item in ListaSaida)
                //{
                //    Console.WriteLine($"Empresa: {item.Empresa} | Pedido: {item.Pedido}");
                //}
                //Console.ReadLine();
            }
        }
    }
    }





