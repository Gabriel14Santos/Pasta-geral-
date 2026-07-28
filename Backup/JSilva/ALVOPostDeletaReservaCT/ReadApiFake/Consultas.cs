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
        public bool ExecDelete { get; private set; } // Propriedade para indicar se o DELETE foi executado

        public Consultas(string Base, List<object> lista)
        {
            Resultados = "";
            ExecDelete = false; 
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexao.conectar();

            try
            {
                // Verificar se existem registros que atendem aos critérios
                cmd.CommandText = "SELECT COUNT(*) " +
                                  "FROM PROD_LOC_ARMAZ_VALID LC " +
                                  "INNER JOIN Contrato C ON LC.ORCNUM = C.OrcNum " +
                                  "WHERE C.ContratoNum = @Numero " +
                                  "AND C.EmpCod = @Empresa " +
                                  "AND LC.DataInicial >= @DataStatu";

                // Adicionando os parâmetros necessários para o SELECT
                cmd.Parameters.Add("@Numero", SqlDbType.VarChar).Value = lista[1]; // Número do contrato
                cmd.Parameters.Add("@Empresa", SqlDbType.VarChar).Value = lista[0]; // Código da empresa
                cmd.Parameters.Add("@DataStatu", SqlDbType.VarChar).Value = lista[2]; // Data de status

                int count = (int)cmd.ExecuteScalar(); // Executa o SELECT e obtém a contagem de registros

                if (count > 0)
                {
                    // Se houver registros, execute o DELETE
                    cmd.CommandText = "DELETE LC " +
                                      "FROM PROD_LOC_ARMAZ_VALID LC " +
                                      "INNER JOIN Contrato C ON LC.ORCNUM = C.OrcNum " +
                                      "WHERE C.ContratoNum = @Numero " +
                                      "AND C.EmpCod = @Empresa " +
                                      "AND LC.DataInicial >= @DataStatu";

                    int registrosafetados = cmd.ExecuteNonQuery(); // Executa o comando DELETE
                    Resultados = registrosafetados.ToString() + " registros deletados."; // Armazena o resultado
                    ExecDelete = true; // Define como True, indicando que o DELETE foi executado
                }
                else
                {
                    // Se não houver registros, retorna a mensagem apropriada
                    Resultados = "Não há agendas a serem deletadas.";
                    ExecDelete = false; // Define como False, indicando que o DELETE não foi executado
                }
            }
            catch (Exception ex)
            {
                // Lidar com exceções, se necessário
                Console.WriteLine("Ocorreu um erro: " + ex.Message);
                Resultados = "Erro: " + ex.Message;
                ExecDelete = false; // Define como False, indicando que o DELETE não foi executado em caso de erro
            }
            finally
            {
                conexao.desconectar(); // Garante que a conexão seja fechada
            }
        }
    }
}

