using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using Consultas1;
using PostAtualizaStatus;
using System.Data.SqlClient;
using PostPedVenda2;
using System.Text.Json.Serialization;
using System.Text;



namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO GetPedidosEnvTransp")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO GetPedidosEnvTransp")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO GetPedidosEnvTransp")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO GetPedidosEnvTransp")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO GetPedidosEnvTransp")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO GetPedidosEnvTransp")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GetPedidosEnvTransp : IStepTask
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

        [Input(PropertyType.String, "CodCorreio")]
        [Translate(Idiom.English, "CodCorreio")]
        [Translate(Idiom.Portuguese, "CodCorreio")]
        [Translate(Idiom.Spanish, "CodCorreio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string CodCorreio { get; set; }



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
        public string Message { get; set; } = string.Empty;

        #endregion
        [Output(PropertyType.String, "ResultCorreio")]
        [Translate(Idiom.English, "ResultCorreio")]
        [Translate(Idiom.Portuguese, "ResultCorreio")]
        [Translate(Idiom.Spanish, "ResultCorreio")]
        public object ResultCorreio { get; set; }

        [Output(PropertyType.String, "ResultTransportadora")]
        [Translate(Idiom.English, "ResultTransportadora")]
        [Translate(Idiom.Portuguese, "ResultTransportadora")]
        [Translate(Idiom.Spanish, "ResultTransportadora")]
        public object ResultTransportadora { get; set; }

        public void Execute(dynamic bo)
        {
            try

            {
                List<ItensCorreio> itenscorreio = new List<ItensCorreio>();
                List<ItensTransportadora> itensTransportadora = new List<ItensTransportadora>();

                string resultados = "";
                Conexao conexao = new Conexao(Base);
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conexao.conectar();


                cmd.CommandText = $@"SELECT 
LEFT((SELECT  TOP 1   I.ItNFProdNome FROM item_nf I WHERE I.empcod = TAB.EmpCod 
AND I.ctrldfmodform = TAB.ctrldfmodform 
AND I.ctrldfserie = TAB.ctrldfserie 
AND I.nfnum = TAB.nfnum
ORDER BY I.ItNFQtd DESC, I.ItNFValTotFinal DESC),  25) AS Natureza, 
    EF.empcpfcgc AS 'CNPJ_EMPRESA',
    CONVERT(INT, TAB.NFQtdVol) AS 'Volume',
    CONVERT(decimal(10, 2), Tab.NFPesoBruto)  AS 'Peso',
    TAB.PedVendaNum AS 'Pedido',
    IIF(TAB.NFValIcms > 0, 0, 1) AS 'IcmsIsencao',
    TAB.NFENTCPFCGC,
    UNF.USERCodRastTransp AS 'CodRastreio',
    EF.EmpCep AS 'CEP_BIO',
    TAB.NFENTNOME AS 'Cliente',
    IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTCEP, ENDER.EnderEntCEP) AS 'CEPCliente',
    IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDER, ENDER.ENDERENT) AS 'Endereco',
    IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDERNO, ENDER.EnderEntNo) AS 'Numero',
    IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTBAIR, ENDER.EnderEntBair) AS 'Bairro',
    IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFEntEnderComp, ENDER.EnderEntComp) AS 'Complemento',
    IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFCIDNOME, CID.CidNomeComp) AS 'Cidade',
    IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFUFSIGLA, CID.UFSigla) AS 'UF',
    TAB.NFENTFONENUM AS 'Fone',
    TAB.NFNum AS 'nota',
    TAB.CtrlDFSerie AS 'serie',
    TAB.NFETransChvAcesso AS 'xml',
	UNF.USERCodTotalExpress AS 'CodTotalAWG',
	UNF.USERCodCorreios AS 'CodCorreios',
    ( SELECT TOP 1 EW.EntWebEMail FROM ENT_WEB EW WHERE TAB.EntCod = EW.EntCod) AS 'Email',
	CASE 
    WHEN Ent.EntTipoFJ = 'Jurídica' THEN Ent.EntRgIe 
    ELSE '' 
	END AS 'IE',
    TAB.PedVendaTranspEntCod
FROM (
    SELECT  T3.NFQtdVol, T3.NFPesoBruto, T3.NFValIcms, T1.EmpCod, T3.CtrlDFModForm, 
            T1.PedVendaNum, T3.NFENTNOME, NFENTENDER, NFENTENDERNO, NFENTBAIR, 
            NFENTCEP, NFENTFONENUM, NFCIDNOME,NFUFSIGLA,NFEntEnderComp, 
            NFEnderEntregaOMesmo,NFEnderEntCodEntrega, NFEnderEntSeqEntrega, T3.NFNum, T3.CtrlDFSerie,
            NFETransChvAcesso, T3.EntCod, T1.PedVendaTranspEntCod,  T3.NFENTCPFCGC
    FROM PED_VENDA T1 
    INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum 
    INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm AND T2.CtrlDFSerie = T3.CtrlDFSerie 
        AND T2.NFNum = T3.NFNum  AND T3.NFCancelada = 'Não' 
    LEFT JOIN NOTA_FISCAL_ELETRONICA_TRANS T4  ON T4.EmpCod = T3.EmpCod  AND T4.CtrlDFModForm = T3.CtrlDFModForm 
        AND T4.CtrlDFSerie = T3.CtrlDFSerie  AND T4.NFNum = T3.NFNum AND T4.NFETransCodStatRet = 100 
    LEFT JOIN nfe_trans_arq_xml T5  ON T4.EmpCod = T5.EmpCod AND T4.CtrlDFModForm = T5.CtrlDFModForm 
        AND T4.CtrlDFSerie = T5.CtrlDFSerie  AND T4.NFNum = T5.NFNum 
    WHERE T3.CtrlDFModForm <> 'REC'
    
    UNION ALL
    
    SELECT T3.NFQtdVol, T3.NFPesoBruto, 0 AS NFValIcms  , T1.EmpCod, T3.CtrlDFModForm, 
           T1.PedVendaNum, T3.NFENTNOME, NFENTENDER, 
           NFENTENDERNO,  NFENTBAIR, NFENTCEP, NFENTFONENUM, 
           NFCIDNOME, NFUFSIGLA,  NFEntEnderComp, NFEnderEntregaOMesmo, 
           NFEnderEntCodEntrega, NFEnderEntSeqEntrega, T3.NFNum, T3.CtrlDFSerie, 
          '99999999999999999999999999', T3.EntCod, T1.PedVendaTranspEntCod, T3.NFENTCPFCGC
    FROM PED_VENDA T1 
    INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum 
    INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm 
        AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não' 
    WHERE T3.CtrlDFModForm = 'REC' 
        --AND DATEDIFF(MINUTE, NFHORASAIDA, GETDATE()) > 5 
) TAB 
INNER JOIN EMPRESA_FILIAL EF ON TAB.EMPCOD = EF.EMPCOD 
INNER JOIN U_NOTA_FISCAL UNF  ON TAB.EmpCod = UNF.EMPCOD 
    AND TAB.CtrlDFModForm = UNF.CTRLDFMODFORM 
    AND TAB.CtrlDFSerie = UNF.CTRLDFSERIE 
    AND TAB.NFNum = UNF.NFNUM 
LEFT JOIN ENDER_ENT ENDER  ON TAB.NFEnderEntCodEntrega = ENDER.EntCod 
    AND TAB.NFEnderEntSeqEntrega = ENDER.EnderEntSeq 
LEFT JOIN CIDADE CID  ON ENDER.CidCod = CID.CidCod
LEFT JOIN ENTIDADE Ent ON TAB.EntCod = Ent.EntCod
WHERE ISNULL(UNF.USERCodFindMyPack, '') = ''
AND (ISNULL(UNF.USERCodTotalExpress, '') <> '' OR ISNULL(UNF.USERCodCorreios, '') <> '')

                                    ";
      //
      //          Select Antigo
      //
      //          $@" SELECT EF.empcpfcgc 'CNPJ_EMPRESA', TAB.NFQtdVol 'Volume', TAB.NFPesoBruto 'Peso',  TAB.PedVendaNum 'Pedido', IIF(TAB.NFValIcms > 0	,0,1) 'IcmsIsencao', 
						//TAB.NFENTCPFCGC,
      //                  UNF.USERCodRastTransp 'CodRastreio', EF.EmpCep 'CEP_BIO', TAB.NFENTNOME 'Cliente', 
      //                 CONVERT(INT,IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTCEP, ENDER.EnderEntCEP)) 'CEPCliente', IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDER, ENDER.ENDERENT) 'Endereco', 
      //                 IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDERNO, ENDER.EnderEntNo) 'Numero', IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTBAIR, ENDER.EnderEntBair) 'Bairro', 
      //                 IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFEntEnderComp, ENDER.EnderEntComp) 'Complemento', IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFCIDNOME,CID.CidNomeComp ) 'Cidade', 
      //                 IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFUFSIGLA, CID.UFSigla) 'UF', TAB.NFENTFONENUM 'Fone', tab.NFNum 'nota', tab.CtrlDFSerie 'serie', tab.NFETransChvAcesso 'xml', 
      //                 (SELECT TOP 1 EW.EntWebEMail FROM ENT_WEB EW WHERE TAB.EntCod = EW.EntCod) 'Email' , TAB.PedVendaTranspEntCod
      //                 FROM (
					 //  select T3.NFQtdVol, T3.NFPesoBruto, t3.NFValIcms, t1.EmpCod, t3.CtrlDFModForm, t1.PedVendaNum, T3.NFENTNOME, NFENTENDER, NFENTENDERNO, NFENTBAIR, NFENTCEP, NFENTFONENUM, NFCIDNOME, 
      //                 NFUFSIGLA ,NFEntEnderComp, NFEnderEntregaOMesmo, NFEnderEntCodEntrega, NFEnderEntSeqEntrega, t3.nfnum, t3.CtrlDFSerie, NFETransChvAcesso, T3.EntCod , T1.PedVendaTranspEntCod, T3.NFENTCPFCGC
      //                 from PED_VENDA T1 
      //                 INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum 
      //                 INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não' 
      //                 LEFT JOIN NOTA_FISCAL_ELETRONICA_TRANS T4 ON T4.EmpCod = T3.EmpCod AND T4.CtrlDFModForm = T3.CtrlDFModForm AND T4.CtrlDFSerie = T3.CtrlDFSerie AND T4.NFNum = T3.NFNum AND T4.NFETransCodStatRet = 100 
      //                 LEFT JOIN nfe_trans_arq_xml T5 ON T4.EmpCod = T5.EmpCod AND T4.CtrlDFModForm = T5.CtrlDFModForm AND T4.CtrlDFSerie = T5.CtrlDFSerie AND T4.NFNum = T5.NFNum 
      //                 WHERE T3.CtrlDFModForm <> 'REC'
      //                 UNION ALL
      //                 select T3.NFQtdVol, T3.NFPesoBruto, t1.EmpCod, t3.CtrlDFModForm, t1.PedVendaNum, t3.NFValIcms, T3.NFENTNOME, 
      //                 NFENTENDER, NFENTENDERNO, NFENTBAIR, NFENTCEP, NFENTFONENUM, NFCIDNOME, NFUFSIGLA ,NFEntEnderComp, NFEnderEntregaOMesmo, 
      //                 NFEnderEntCodEntrega, NFEnderEntSeqEntrega, t3.nfnum, t3.CtrlDFSerie, '99999999999999999999999999', T3.EntCod , T1.PedVendaTranspEntCod, T3.NFENTCPFCGC
      //                 from PED_VENDA T1 
      //                 INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum 
      //                 INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não' 
      //                 WHERE T3.CtrlDFModForm = 'REC' AND DATEDIFF(MINUTE, NFHORASAIDA, GETDATE()) > 5 ) TAB 
      //                 INNER JOIN EMPRESA_FILIAL EF ON TAB.EMPCOD = EF.EMPCOD 
      //                 INNER JOIN U_NOTA_FISCAL UNF ON TAB.EmpCod = UNF.EMPCOD AND TAB.CtrlDFModForm = UNF.CTRLDFMODFORM AND TAB.CtrlDFSerie = UNF.CTRLDFSERIE AND TAB.NFNum = UNF.NFNUM 
      //                 LEFT JOIN ENDER_ENT ENDER ON TAB.NFEnderEntCodEntrega = ENDER.EntCod AND TAB.NFEnderEntSeqEntrega = ENDER.EnderEntSeq 
      //                 LEFT JOIN CIDADE CID ON ENDER.CidCod = CID.CidCod 
      //                  WHERE isnull(UNF.USERCodFindMyPack,'') = '' ";
                //+ "--WHERE isnull(unf.USERCodRastTransp,'') <> '' and isnull(UNF.USERCodFindMyPack,'') = ''"
                try
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read()) // Se houver resultado
                    {
                        if (CodCorreio == reader["PedVendaTranspEntCod"].ToString())
                        {
                            ItensCorreio itemcorreio = new ItensCorreio();
                            itemcorreio.ob_integracao = "IT4You Alvo ERP";
                            itemcorreio.ob_transportadora_codigo = "1";
                            itemcorreio.ob_codigo_rastreio = reader["CodCorreios"].ToString();
                            itemcorreio.ob_pedido = reader["Pedido"].ToString();
                            itemcorreio.ob_cep = reader["CEP_BIO"].ToString();
                            itemcorreio.ob_cep_destino = reader["CEPCliente"].ToString();
                            itemcorreio.ob_destinatario = reader["Cliente"].ToString();
                            itemcorreio.ob_destinatario_endereco = reader["Endereco"].ToString();
                            itemcorreio.ob_destinatario_numero = reader["Numero"].ToString();
                            itemcorreio.ob_destinatario_complemento = reader["Complemento"].ToString();
                            itemcorreio.ob_destinatario_bairro = reader["Bairro"].ToString();
                            itemcorreio.ob_destinatario_cidade = reader["Cidade"].ToString();
                            itemcorreio.ob_destinatario_estado = reader["UF"].ToString();
                            itemcorreio.ob_destinatario_telefone = reader["fone"].ToString();
                            itemcorreio.ob_notafiscal_numero = reader["nota"].ToString();
                            itemcorreio.ob_notafiscal_serie = reader["serie"].ToString();
                            itemcorreio.ob_notafiscal_id = reader["xml"].ToString();
                            itenscorreio.Add(itemcorreio);
                        }
                        else
                        {

                            ItensTransportadora itemTransportadora = new ItensTransportadora();
                            itemTransportadora.ob_integracao = "IT4You Alvo ERP";
                            itemTransportadora.ob_transportadora_tag = "TOTAL_EXPRESS";
                            itemTransportadora.ob_codigo_rastreio = reader["CodTotalAWG"].ToString();
                            itemTransportadora.ob_cep = reader["CEP_BIO"].ToString();
                            itemTransportadora.ob_cep_destino = reader["CEPCliente"].ToString();
                            itemTransportadora.ob_destinatario = reader["Cliente"].ToString();
                            itemTransportadora.ob_destinatario_endereco = reader["Endereco"].ToString();
                            itemTransportadora.ob_destinatario_numero = reader["Numero"].ToString();
                            itemTransportadora.ob_destinatario_complemento = reader["Complemento"].ToString();
                            itemTransportadora.ob_destinatario_bairro = reader["Bairro"].ToString();
                            itemTransportadora.ob_destinatario_cidade = reader["Cidade"].ToString();
                            itemTransportadora.ob_destinatario_estado = reader["UF"].ToString();
                            itemTransportadora.ob_destinatario_email = reader["Email"].ToString();
                            itemTransportadora.ob_destinatario_telefone = reader["fone"].ToString();
                            itemTransportadora.ob_notafiscal_numero = reader["nota"].ToString();
                            itemTransportadora.ob_notafiscal_serie = reader["serie"].ToString();
                            itemTransportadora.ob_notafiscal_id = reader["xml"].ToString();
                            itensTransportadora.Add(itemTransportadora);

                            //Início do Processo de Montaem da Classe

                            //ItemTransportadora envTransportadora = new ItemTransportadora();
                            //envTransportadora.remetenteId = 17291; //Campo Fixo
                            //envTransportadora.cnpj = reader["CNPJ_EMPRESA"].ToString();

                            //encomendas encomenda = new encomendas();
                            //encomenda.servicoTipo = 1; // Serviço Expresso (Fornecido pela TotalExpress)
                            //encomenda.entregaTipo = 0; // Entrega Normal
                            //encomenda.peso = (Decimal)reader["Peso"];
                            //encomenda.volumes = (Int32)reader["Volume"];
                            //encomenda.condFrete = "CIF"; //Campo Fixo
                            //encomenda.pedido = reader["Pedido"].ToString(); //Concatenar Pedido e Empresa Emp_Pedido 01.001_0003123
                            //encomenda.clienteCodigo = ""; //Enviar Vazio
                            //encomenda.natureza = reader["Natureza"].ToString();
                            //encomenda.volumesTipo = "CX"; // Fixo Caixas
                            //encomenda.icmsIsencao = (Int32)reader["IcmsIsencao"];
                            //encomenda.coletasInfo = ""; // Enviar Vazio
                            ////encomenda.awb = ""
                            ////Código AWB // Enviar Vazio - Incluir o parametro AWB

                            //destinatario dest = new destinatario();
                            //dest.nome = reader["Cliente"].ToString();
                            //dest.cpfCnpj = reader["NFENTCPFCGC"].ToString();

                           
                            //dest.ie = reader["IE"].ToString();

                            //endereco ender = new endereco();
                            //ender.logradouro = reader["Endereco"].ToString();
                            //ender.numero = reader["Numero"].ToString();
                            //ender.complemento = reader["Complemento"].ToString();
                            //ender.pontoReferencia = "";
                            //ender.bairro = reader["Bairro"].ToString();
                            //ender.cidade = reader["Cidade"].ToString();
                            //ender.estado = reader["UF"].ToString();
                            //ender.pais = "Brasil";
                            ////ender.cep = (Int32)reader["CEPCliente"];
                            //ender.cep = reader["CEPCliente"].ToString();
                            //dest.endereco = ender;
                            //dest.email = reader["Email"].ToString();
                            //dest.telefone1 = int.TryParse(reader["Fone"].ToString().Substring(reader["Fone"].ToString().Length - 9), out int numeroTelefone) ? numeroTelefone : 0;


                            //docFiscal nota = new docFiscal();

                            //nfe nfe1 = new nfe();
                            //nfe1.nfeNumero = 0;
                            //nfe1.nfeSerie = 0;
                            //nfe1.nfeData = DateTime.Now;
                            //nfe1.nfeValTotal = 0;
                            //nfe1.nfeValProd = 0;
                            //nfe1.nfeCfop = 0;
                            //nfe1.nfeChave = "";
                            //nota.nfe = nfe1;

                            //encomenda.docFiscal = nota;



                        }
                    }
                    ResultCorreio = itenscorreio;

                  
                    ResultTransportadora = itensTransportadora;

                    
                }
                catch (Exception ex)
                {
                    resultados = "false";
                }
                finally
                {
                    conexao.desconectar();
                }
                if (resultados != "false")
                {
                    Success = true;

                }
                else
                {
                    Success = false;
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }
    }
}