using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace ALVOPedCompra2
{
    public class Consultas
    {
        public Consultas(string Base, string ConsultaOrdem, List<object> lista)
        {
            int registrosafetados = 0;

            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexao.conectar();

            if (ConsultaOrdem == "1_Inicio")
            {
                cmd.CommandText = " UPDATE U_PED_COMP "
                    + " SET USEREnviouAprovacao = 'Sim' "
                    + " where EmpCod = @Empresa "
                    + " and PedCompNum = @Pedido";
                cmd.Parameters.Add("@Empresa", SqlDbType.VarChar);
                cmd.Parameters["@Empresa"].Value = lista[0];
                cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                cmd.Parameters["@Pedido"].Value = lista[1];
                SqlDataReader retorno = cmd.ExecuteReader();
                registrosafetados = retorno.RecordsAffected;
                conexao.desconectar();

                lista.Clear();
                lista.Add(registrosafetados);
            }
            if (ConsultaOrdem == "2_Inicio")
            {
                cmd.CommandText = " select u.UsuNome, u.UsuCod, u.UsuEmail from usuario u "
                    + " WHERE u.UsuCod = @Usucod";
                cmd.Parameters.Add("@Usucod", SqlDbType.VarChar);
                cmd.Parameters["@Usucod"].Value = lista[0];
                SqlDataReader retorno = cmd.ExecuteReader();
                lista.Clear();
                while (retorno.Read())
                {
                    lista.Add(retorno["UsuNome"].ToString());
                    lista.Add(retorno["UsuCod"].ToString());
                    lista.Add(retorno["UsuEmail"].ToString());
                }
            }
            if (ConsultaOrdem == "3_Inicio")
            {
                cmd.CommandText = " select b.classerecdespnome, a.pedcompclasserecdespval from ped_comp_classe_rec_desp a "
                    + " inner join classe_rec_desp b on a.ClasseRecDespCodEstr = b.ClasseRecDespCodEstr "
                    + " WHERE a.EmpCod = @Empresa and a.PedCompNum = @Pedido";
                cmd.Parameters.Add("@Empresa", SqlDbType.VarChar);
                cmd.Parameters["@Empresa"].Value = lista[0];
                cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                cmd.Parameters["@Pedido"].Value = lista[1];
                SqlDataReader retorno = cmd.ExecuteReader();
                lista.Clear();
                while (retorno.Read())
                {
                    var lista2 = new List<object>();
                    lista2.Add(retorno["classerecdespnome"].ToString());
                    lista2.Add(Double.Parse(retorno["pedcompclasserecdespval"].ToString()));
                    lista.Add(lista2);
                }
            }
            if (ConsultaOrdem == "4_Inicio")
            {
                cmd.CommandText = " select b.CCtrlNome, sum(a.RatPedCompVal) RatPedCompVal from RATEIO_PED_COMP a "
                    + " inner join centro_Ctrl b on a.CCtrlCodEstr = b.CCtrlCodEstr "
                    + " WHERE a.EmpCod = @Empresa and a.PedCompNum = @Pedido"
                    + " group by a.pedcompnum, b.CCtrlNome ";
                cmd.Parameters.Add("@Empresa", SqlDbType.VarChar);
                cmd.Parameters["@Empresa"].Value = lista[0];
                cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                cmd.Parameters["@Pedido"].Value = lista[1];
                SqlDataReader retorno = cmd.ExecuteReader();
                lista.Clear();
                while (retorno.Read())
                {
                    var lista2 = new List<object>();
                    lista2.Add(retorno["CCtrlNome"].ToString());
                    lista2.Add(Double.Parse(retorno["RatPedCompVal"].ToString()));
                    lista.Add(lista2);
                }
            }
            if (ConsultaOrdem == "5_Inicio")
            {
                cmd.CommandText = " select p.prodcodestr Codigo, g.prodnome Grupo "
                    + " from item_ped_comp i "
                    + " inner join produto p on i.prodcodestr = p.prodcodestr "
                    + " inner join produto g on p.prodcodestrniv = g.prodcodestr "
                    + " WHERE i.EmpCod = @Empresa and i.PedCompNum = @Pedido";
                cmd.Parameters.Add("@Empresa", SqlDbType.VarChar);
                cmd.Parameters["@Empresa"].Value = lista[0];
                cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                cmd.Parameters["@Pedido"].Value = lista[1];
                SqlDataReader retorno = cmd.ExecuteReader();
                lista.Clear();
                while (retorno.Read())
                {
                    var lista2 = new List<object>();
                    lista2.Add(retorno["Codigo"].ToString());
                    lista2.Add(retorno["Grupo"].ToString());
                    lista.Add(lista2);
                }
            }
            if (ConsultaOrdem == "3_Aprova_Reprova")
            {
                SqlCommand cmdexec = new SqlCommand("USER_PED_COMPRA", cmd.Connection);
                cmdexec.CommandType = CommandType.StoredProcedure;
                cmdexec.Parameters.AddWithValue("@vEmpCod", SqlDbType.VarChar).Value = lista[0];
                cmdexec.Parameters.AddWithValue("@vNovoPed", SqlDbType.VarChar).Value = lista[1];
                cmdexec.Parameters.AddWithValue("@vSeqAprov", SqlDbType.VarChar).Value = lista[2];
                cmdexec.Parameters.AddWithValue("@vAprovador", SqlDbType.VarChar).Value = lista[3];
                cmdexec.Parameters.AddWithValue("@vProxAprovador", SqlDbType.VarChar).Value = lista[4];
                cmdexec.Parameters.AddWithValue("@vTipo", SqlDbType.VarChar).Value = lista[5];
                cmdexec.Parameters.AddWithValue("@vMotivo", SqlDbType.VarChar).Value = lista[6];
                cmdexec.Parameters.Add("@vSucesso", SqlDbType.VarChar, 5).Direction = ParameterDirection.Output;
                cmdexec.Parameters.Add("@vMensagem", SqlDbType.VarChar, 2000).Direction = ParameterDirection.Output;

                cmdexec.ExecuteNonQuery();
                lista.Clear();
                lista.Add(cmdexec.Parameters["@VSucesso"].Value.ToString());
                lista.Add(cmdexec.Parameters["@vMensagem"].Value.ToString());
            }

        }
    }
}
