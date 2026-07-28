using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace Consultas1
{
    public class Consultas
    {
        public Consultas(string Base, List<object> lista)
        {
            int registrosafetados = 0;

            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexao.conectar();
            cmd.CommandText = " Exec USER_GERAR_ORD_SERV_PED_VENDA "
                 + " @VEmpCod, "
                 + " @VPedVendaNum,"
                 + " @VUsuCod,"
                 + " @VTipoOrdServCod,"
                 + " @VProdCodEstr,"
                 + " @VSeq,"
                 + " @VOrigem ,"
                 + " @VMsg ";
            cmd.Parameters.Add("@VEmpCod", SqlDbType.VarChar);
            cmd.Parameters["@VEmpCod"].Value = lista[0];

            cmd.Parameters.Add("@VPedVendaNum", SqlDbType.VarChar);
            cmd.Parameters["@VPedVendaNum"].Value = lista[1];

            cmd.Parameters.Add("@VUsuCod", SqlDbType.VarChar);
            cmd.Parameters["@VUsuCod"].Value = lista[2];

            cmd.Parameters.Add("@VTipoOrdServCod", SqlDbType.VarChar);
            cmd.Parameters["@VTipoOrdServCod"].Value = lista[3];

            cmd.Parameters.Add("@VProdCodEstr", SqlDbType.VarChar);
            cmd.Parameters["@VProdCodEstr"].Value = lista[4]; 

            cmd.Parameters.Add("@VSeq", SqlDbType.Int);
            cmd.Parameters["@VSeq"].Value = lista[5];

            cmd.Parameters.Add("@VOrigem", SqlDbType.VarChar);
            cmd.Parameters["@VOrigem"].Value = lista[6];

            cmd.Parameters.Add("@VMsg", SqlDbType.VarChar, 255);
            cmd.Parameters["@VMsg"].Direction = ParameterDirection.Output;

            SqlDataReader retorno = cmd.ExecuteReader();
            registrosafetados = retorno.RecordsAffected;
            conexao.desconectar();
            lista.Clear();
            lista.Add(registrosafetados);
            conexao.desconectar();
        }
    }
}

