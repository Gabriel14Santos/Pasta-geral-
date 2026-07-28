using beew4y.BPA.Essential;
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
        private int registrosafetados = 0;

        // Propriedade de saída para fornecer informações sobre o resultado da consulta
        public int RegistrosAfetados
        {
            get { return registrosafetados; }
        }

        public Consultas(string Base, string ConsultaOrdem, List<object> lista)
        {
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexao.conectar();

            if (ConsultaOrdem == "1_PedVenda")
            {
                cmd.CommandText = " select A.StatPedVendaCod from ped_Venda a "
                    + " where a.empcod = @EmpresaPed and A.pedvendanum = @PedidoFranq ";
                cmd.Parameters.Add("@EmpresaPed", SqlDbType.VarChar);
                cmd.Parameters["@EmpresaPed"].Value = lista[0];
                cmd.Parameters.Add("@PedidoFranq", SqlDbType.VarChar);
                cmd.Parameters["@PedidoFranq"].Value = lista[1];
                SqlDataReader retorno = cmd.ExecuteReader();

                lista.Clear();
                while (retorno.Read())
                {
                    lista.Add(retorno["StatPedVendaCod"].ToString());
                }
            }
            if (ConsultaOrdem == "Novo_Contrato" || ConsultaOrdem == "Cancela_Contrato" || ConsultaOrdem == "Gerou_OrderServ" || ConsultaOrdem == "Gerou_ServAtribuido" || ConsultaOrdem == "Abate_Agencia")
            {
                cmd.CommandText = "USER_ALTER_COMPONENTE";
                cmd.CommandType = CommandType.StoredProcedure;

                // Adicionando os parâmetros
                cmd.Parameters.Add("@Empresa", SqlDbType.VarChar).Value = lista[0];
                cmd.Parameters.Add("@Tipo", SqlDbType.VarChar).Value = ConsultaOrdem;
                cmd.Parameters.Add("@Numero", SqlDbType.VarChar).Value = lista[1];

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

