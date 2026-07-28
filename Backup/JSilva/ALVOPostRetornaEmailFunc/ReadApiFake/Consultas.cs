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
            cmd.CommandText = "EXEC USER_RETORNA_EMAIL_FUNCIONARIO "
                + "@EmpCod, "
                + "@ListaDepartamento, "
                + "@result OUTPUT";

            cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar).Value = lista[0];
            cmd.Parameters.Add("@ListaDepartamento", SqlDbType.VarChar).Value = lista[1];

            SqlParameter resultParam = new SqlParameter("@result", SqlDbType.VarChar, 255);
            resultParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(resultParam);

            try
            {
                int registrosafetados = 0;
                registrosafetados = cmd.ExecuteNonQuery();
                string resultadoOutput = cmd.Parameters["@result"].Value.ToString();
                Resultados = resultadoOutput;
               
            }
            catch (Exception ex)
            {
                // Lidar com exceções, se necessário
                Console.WriteLine("Ocorreu um erro: " + ex.Message);
            }
            finally
            {
                conexao.desconectar();
            }
        }
    }
}

