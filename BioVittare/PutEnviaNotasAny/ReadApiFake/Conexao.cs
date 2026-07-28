using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace beew4y.BPA.Task
{
    public class Conexao
    {
 
        SqlConnection con = new SqlConnection();

        //Construtor
        public Conexao(string Base)
        {
            con.ConnectionString = @"Data Source=192.168.80.9\SQLEXPRESS;Initial Catalog=" + Base + ";Persist Security Info=True;User ID=sa;Password=Bio@sys";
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
