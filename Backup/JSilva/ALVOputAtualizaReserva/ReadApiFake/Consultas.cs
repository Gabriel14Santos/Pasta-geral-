using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Consultas1
{
    public class Consultas
    {
        public Consultas(string Base, string ConsultaOrdem, List<object> lista)
        {
            int registrosafetados = 0;

            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexao.conectar();

            if (ConsultaOrdem == "Atualiza_Reserva")
            {
                cmd.CommandText = " UPDATE PROD_LOC_ARMAZ_VALID "
                    + " SET PEDVENDANUM = TABELA.PEDVENDANUM "
                    + " FROM ( select B.EMPCOD, A1.ID, B.PEDVENDANUM FROM PED_VENDA B "
                    + " INNER JOIN ITEM_PED_VENDA IP ON B.EmpCod = IP.EmpCod and B.PedVendaNum = IP.PedVendaNum "
                    + " INNER JOIN CONTRATO CT ON IP.ItPedVendaProcNum = CT.ContratoNum and B.EmpCod = CT.EmpCod "
                    + " INNER JOIN ORCAMENTO ORC ON CT.EmpCod = ORC.EmpCod and CT.OrcNum = Orc.OrcNum "
                    + " INNER JOIN ITEM_ORC IORC ON IORC.EmpCod = ORC.EmpCod and IORC.OrcNum = Orc.OrcNum "
                    + " INNER JOIN PROD_LOC_ARMAZ_VALID A1 ON CT.ORCNUM = A1.ORCNUM AND A1.ProdCodEstr = IORC.ProdCodEstr "
                    + " WHERE B.PedVendaNum = @PedVendaNum AND B.EmpCod = @Empresa AND B.PedVendaOrigMod = 'Contrato' "
                    + " GROUP BY B.EMPCOD, A1.ID, B.PEDVENDANUM ) TABELA "
                    + " INNER JOIN PROD_LOC_ARMAZ_VALID B ON TABELA.ID = B.ID AND TABELA.EmpCod = B.EmpCod " ;
                cmd.Parameters.Add("@Empresa", SqlDbType.VarChar);
                cmd.Parameters["@Empresa"].Value = lista[0];
                cmd.Parameters.Add("@PedVendaNum", SqlDbType.VarChar);
                cmd.Parameters["@PedVendaNum"].Value = lista[1];
                SqlDataReader retorno = cmd.ExecuteReader();
                registrosafetados = retorno.RecordsAffected;
                conexao.desconectar();
                lista.Clear();
                lista.Add(registrosafetados);
            }

            conexao.desconectar();
        }
    }
}

