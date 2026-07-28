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

          cmd.CommandText = "SELECT OrcTextoHist FROM TEXTO_ORC WHERE Orcnum = @Numero AND EmpCod = @Empresa";

            // Adicionando os parâmetros
            cmd.Parameters.Add("@Numero", SqlDbType.VarChar).Value = lista[1]; 
            cmd.Parameters.Add("@Empresa", SqlDbType.VarChar).Value = lista[0]; 

            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) // Se houver resultado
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

