using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using beew4y.BPA.Task;
using PutAtualizaEstoqueSite;

namespace PutAtualizaEstoqueSite2
{
    public class Conexao
    {
        SqlConnection con = new SqlConnection();
        
        //Construtor
        public Conexao(string Task)
        {
            con.ConnectionString = @"Data Source=45.172.116.62,51433;Initial Catalog="+ Task + ";Persist Security Info=True;User ID=sa;Password=wE2orD94s";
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
