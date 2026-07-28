using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace PostPedVenda2
{
    public class Conexao
    {
        SqlConnection con = new SqlConnection();
        //Construtor
        public Conexao(string Task)
        {

            // Execução Server Riolax
            con.ConnectionString = @"Data Source=45.172.116.62,51433;Initial Catalog=" + Task + ";Persist Security Info=True;User ID=sa;Password=wE2orD94s";
            // Execução Fora Server Riolax
            //con.ConnectionString = @"Data Source=186.225.139.58,51433;Initial Catalog=" + Task + ";Persist Security Info=True;User ID=sa;Password=Riolax@sys";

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
