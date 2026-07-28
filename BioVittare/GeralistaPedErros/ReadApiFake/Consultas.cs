using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace Consultas1
{
    public class Consultas
    {
        public bool Sucesso { get; set; } = true; // Sucesso no select
        public bool haitens { get; set; } = true; // Verifica se há itens na lista
        public List<string> Resultados { get; set; }  // Lista para armazenar os resultados (increment_id)

        public Consultas(string Base, string Date)
        {
            Resultados = new List<string>();  // Inicializa a lista de resultados
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand
            {
                Connection = conexao.conectar(),
                CommandText = @"SELECT PEDIDO_MAGENTO  
                            FROM USER_TABELA_ERROS
                            WHERE DATA_LIBERACAO > @DataHora"
            };
            // Convertendo diretamente a string para DateTime
            DateTime dataExecucao = DateTime.Parse(Date); // Aqui, não há verificação de erro

            // Atribuindo o valor convertido para o parâmetro SQL
            cmd.Parameters.Add("@DataHora", SqlDbType.DateTime).Value = dataExecucao;

            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read()) // Itera sobre os resultados
                {
                    // Adiciona cada valor de 'PEDIDO_MAGENTO' à lista de resultados
                    Resultados.Add(reader["PEDIDO_MAGENTO"].ToString());
                }

                if (Resultados.Count == 0)
                {
                    haitens = false; // Atribui o valor correto se não houver itens
                    Resultados.Add("Nada informado.");
                }
            }
            catch (Exception ex)
            {
                Resultados.Add("false");
                Sucesso = false; // Se ocorrer erro, altera o sucesso
            }
            finally
            {
                conexao.desconectar();
            }
        }
    }
}

