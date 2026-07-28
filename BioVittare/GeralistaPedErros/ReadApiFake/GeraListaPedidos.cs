using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using Consultas1;
using PostAtualizaStatus;
using Newtonsoft.Json;
using PostPedVenda2;
using System.Data.SqlClient;
using System.Data;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO GeraListaPedidos")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO GeraListaPedidos")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO GeraListaPedidos")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO GeraListaPedidos")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO GeraListaPedidos")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO GeraListaPedidos")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GeraListaPedidos : IStepTask
    {

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Base { get; set; }

        [Input(PropertyType.String, "DateExecucao")]
        [Translate(Idiom.English, "DateExecucao")]
        [Translate(Idiom.Portuguese, "DateExecucao")]
        [Translate(Idiom.Spanish, "DateExecucao")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string DateExecucao { get; set; }


        #region Outputs

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;

    
        [Output(PropertyType.Object, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Result")]
        [Translate(Idiom.Spanish, "Result")]
        public object Result { get; set; }


        [Output(PropertyType.Boolean, "HaItens")]
        [Translate(Idiom.English, "HaItens")]
        [Translate(Idiom.Portuguese, "HaItens")]
        [Translate(Idiom.Spanish, "HaItens")]
        public bool HaItens { get; set; } = true;

        #endregion
        public void Execute(dynamic bo)
        {



            // Inicializa a conexão com o banco de dados
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand
            {
                Connection = conexao.conectar(),
                CommandText = @"
                        SELECT PEDIDO_MAGENTO 
                        FROM USER_TABELA_ERROS
                        WHERE DATA_LIBERACAO <= @DataHora
						ORDER BY  DATA_LIBERACAO ASC"


            };

            try
            {
                // Aqui, supõe-se que Date seja uma string que pode ser convertida para DateTime.
                DateTime dataExecucao = DateTime.Parse(DateExecucao); // Faz a conversão direta da string para DateTime.

                // Atribui o valor convertido para o parâmetro SQL
                cmd.Parameters.Add("@DataHora", SqlDbType.DateTime).Value = dataExecucao;

                // Lista para armazenar os resultados
                List<dynamic> Resultados = new List<dynamic>();

                // Executa a consulta
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read()) // Itera sobre os resultados
                {
                    // Adiciona cada valor de 'PEDIDO_MAGENTO' à lista de resultados
                    Resultados.Add(new { Item = reader["PEDIDO_MAGENTO"].ToString() });
                }
                conexao.desconectar();
                // Verifica se não há resultados e atualiza o status
                if (Resultados.Count == 0)
                {
                    Result = null; // Se não houver resultados, atribui null
                    HaItens = false; // Atualiza HaItens para false

                }
                else
                {
                    Result = Resultados; // Se houver resultados, atribui à propriedade Result
                    HaItens = true; // Marca HaItens como verdadeiro
                }
            }
            catch (Exception ex)
            {

                // Se ocorrer um erro, marca o sucesso como false e armazena a mensagem de erro
                Result = null;
                Success = false;
                Message = ex.Message; // Adiciona a mensagem do erro
            }
            finally
            {
                conexao.desconectar(); // Fecha a conexão com o banco de dados
            }
        }
    }
}