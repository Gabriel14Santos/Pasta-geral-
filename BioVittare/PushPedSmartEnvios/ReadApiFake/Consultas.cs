using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace Consultas1
{
    public class Consultas
    {
        public string Resultados { get; private set; }

        public Consultas(string Base, List<object> lista)
        {
            Resultados = "";
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexao.conectar();

          cmd.CommandText = " SELECT TAB.PedVendaNum 'Pedido', UNF.USERCodRastTransp 'CodRastreio', EF.EmpCep 'CEP_BIO', TAB.NFENTNOME 'Cliente', "
                + " IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTCEP, ENDER.EnderEntCEP) 'CEPCliente', IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDER, ENDER.ENDERENT) 'Endereco', "
                + " IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDERNO, ENDER.EnderEntNo) 'Numero', IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTBAIR, ENDER.EnderEntBair) 'Bairro', "
                + " IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFEntEnderComp, ENDER.EnderEntComp) 'Complemento', IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFCIDNOME,CID.CidNomeComp ) 'Cidade', "
                + " IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFUFSIGLA, CID.UFSigla) 'UF', TAB.NFENTFONENUM 'Fone', tab.NFNum 'nota', tab.CtrlDFSerie 'serie', tab.NFeTransArqXml 'xml', "
                + " (SELECT TOP 1 EW.EntWebEMail FROM ENT_WEB EW WHERE TAB.EntCod = EW.EntCod) 'Email' "
                + " FROM ( select t1.EmpCod, t3.CtrlDFModForm, t1.PedVendaNum, T3.NFENTNOME, NFENTENDER, NFENTENDERNO, NFENTBAIR, NFENTCEP, NFENTFONENUM, NFCIDNOME, "
                + " NFUFSIGLA ,NFEntEnderComp, NFEnderEntregaOMesmo, NFEnderEntCodEntrega, NFEnderEntSeqEntrega, t3.nfnum, t3.CtrlDFSerie, NFeTransArqXml, T3.EntCod "
                + " from PED_VENDA T1 "
                + " INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum "
                + " INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não' "
                + " INNER JOIN NOTA_FISCAL_ELETRONICA_TRANS T4 ON T4.EmpCod = T3.EmpCod AND T4.CtrlDFModForm = T3.CtrlDFModForm AND T4.CtrlDFSerie = T3.CtrlDFSerie AND T4.NFNum = T3.NFNum AND T4.NFETransCodStatRet = 100 "
                + " INNER JOIN nfe_trans_arq_xml T5 ON T4.EmpCod = T5.EmpCod AND T4.CtrlDFModForm = T5.CtrlDFModForm AND T4.CtrlDFSerie = T5.CtrlDFSerie AND T4.NFNum = T5.NFNum "
                + " UNION ALL"
                + " select t1.EmpCod, t3.CtrlDFModForm, t1.PedVendaNum, T3.NFENTNOME, NFENTENDER, NFENTENDERNO, NFENTBAIR, NFENTCEP, NFENTFONENUM, NFCIDNOME, "
                + " NFUFSIGLA ,NFEntEnderComp, NFEnderEntregaOMesmo, NFEnderEntCodEntrega, NFEnderEntSeqEntrega, t3.nfnum, t3.CtrlDFSerie, '99999999999999999999999999', T3.EntCod "
                + " from PED_VENDA T1 "
                + " INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum "
                + " INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não' "
                + " WHERE T3.CtrlDFModForm = 'REC' AND DATEDIFF(MINUTE, NFHORASAIDA, GETDATE()) > 5 ) TAB "
                + " INNER JOIN EMPRESA_FILIAL EF ON TAB.EMPCOD = EF.EMPCOD "
                + " INNER JOIN U_NOTA_FISCAL UNF ON TAB.EmpCod = UNF.EMPCOD AND TAB.CtrlDFModForm = UNF.CTRLDFMODFORM AND TAB.CtrlDFSerie = UNF.CTRLDFSERIE AND TAB.NFNum = UNF.NFNUM "
                + " LEFT JOIN ENDER_ENT ENDER ON TAB.NFEnderEntCodEntrega = ENDER.EntCod AND TAB.NFEnderEntSeqEntrega = ENDER.EnderEntSeq "
                + " LEFT JOIN CIDADE CID ON ENDER.CidCod = CID.CidCod ";
            //+ "--WHERE isnull(unf.USERCodRastTransp,'') <> '' and isnull(UNF.USERCodFindMyPack,'') = ''"
            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if(reader.Read()) // Se houver resultado
                {
                    Resultados = reader["OrcTextoHist"].ToString();
                }
                else
                {
                    Resultados = "Nada informado.";
                }
            }
            catch (Exception ex)
            {
                Resultados = "false";
            }
            finally
            { 
                conexao.desconectar(); 
            }
        }
    }
}

