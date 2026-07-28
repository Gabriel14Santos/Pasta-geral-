using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace ALVOEmpISS2
{
    public class Conexao
    {
        SqlConnection con = new SqlConnection();
        //Construtor
        public Conexao(string Task)
        {
            con.ConnectionString = @"Data Source=WIN-SRCLM6U45KA\SQL;Initial Catalog=" + Task + ";Persist Security Info=True;User ID=erp_vertice;Password=wE2orD94s";            // Execução Fora Server Riolax
        }
        //Metodo para Conectar com o Banco de dados
        public SqlConnection conectar()
        {
            if (con.State == System.Data.ConnectionState.Closed)
            {
                con.Open();
            }
            return con;
        }
        //Metodo para Desconectar com o Banco de dados
        public void desconectar()
        {
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();
            }
        }
    }
}
