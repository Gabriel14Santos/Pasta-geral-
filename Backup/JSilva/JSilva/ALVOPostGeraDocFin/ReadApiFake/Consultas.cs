using beew4y.BPA.Essential;
using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace ConsultasBanco
{
    public class Consultas
    { 

    public Consultas(string Base, string ConsultaOrdem, List<object> lista)
    {

        Conexao conexao = new Conexao(Base);
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conexao.conectar();

        if (ConsultaOrdem == "1_PedVenda")
        {
            cmd.CommandText = " UPDATE PARC_DOC_FIN"
            + " SET ParcDocFinUsuCodAprov = 'RIOSOFT', ParcDocFinUsuAprovDataHora = GETDATE() "
            + " WHERE EMPCOD = '1.01.00001' "
            + " AND Docfinchv =  @Chave";
            cmd.Parameters.Add("@Chave", SqlDbType.VarChar);
            cmd.Parameters["@Chave"].Value = lista[0];
            SqlDataReader retorno = cmd.ExecuteReader();

            lista.Clear();
        }

        conexao.desconectar();

    }

}
}

