using beew4y.BPA.Essential;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using ConexaoBC;
using System.Data.SqlClient;
using System.Data;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api Via CEP")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendo api Via CEP")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api Via CEP")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api Via CEP")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api Via CEP")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api Via CEP")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class getViaCEP : IStepTask
    {


        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
         public string Base { get; set; }

        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "Codigo")]
        [Translate(Idiom.English, "Codigo")]
        [Translate(Idiom.Portuguese, "Codigo")]
        [Translate(Idiom.Spanish, "Codigo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        // Obrigatório em tela ou não...
        public string Codigo { get; set; }

        [Input(PropertyType.String, "Filtro1")]
        [Translate(Idiom.English, "Filtro1")]
        [Translate(Idiom.Portuguese, "Filtro1")]
        [Translate(Idiom.Spanish, "Filtro1")]
        [beew4y.BPA.Essential.Order(3)]
        // Obrigatório em tela ou não...
        public string Filtro1 { get; set; }

        [Input(PropertyType.String, "PedidoMagento")]
        [Translate(Idiom.English, "PedidoMagento")]
        [Translate(Idiom.Portuguese, "PedidoMagento")]
        [Translate(Idiom.Spanish, "PedidoMagento")]
        [beew4y.BPA.Essential.Order(4)]

        public string PedidoMagento { get; set; }
        // Obrigatório em tela ou não...

  


        #region Outputs

        [Output(PropertyType.Object, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Resultado")]
        [Translate(Idiom.Spanish, "Resultado")]
        public object Result { get; set; }

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.Boolean, "ReturnCode")]
        [Translate(Idiom.English, "ReturnCode")]
        [Translate(Idiom.Portuguese, "CodRetorno")]
        [Translate(Idiom.Spanish, "CodRetorno")]
        public object ReturnCode { get; set; } = string.Empty;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;

        [Output(PropertyType.Boolean, "Registro")]
        [Translate(Idiom.English, "Registro")]
        [Translate(Idiom.Portuguese, "Registro")]
        [Translate(Idiom.Spanish, "Registro")]
        public bool Registro { get; set; } = false;

        #endregion
        public void Execute(dynamic bo)
        {

            Conexao conexao = new Conexao(Base);

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };
            try
            {


                SqlCommand cmd = new SqlCommand();
                // Abrir a conexão com o banco
                cmd.Connection = conexao.conectar();

                // Definir o comando como execução de uma procedure
                cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                // Adicionando os parâmetros necessários
                cmd.Parameters.AddWithValue("@PedidoMagento", PedidoMagento);
                cmd.Parameters.AddWithValue("@Origem", " ");  // Substitua "valor_da_origem" pelo valor desejado
                cmd.Parameters.AddWithValue("@Mensagem", " ");  // Passando a mensagem de erro
                cmd.Parameters.AddWithValue("@Tipo", "EXCLUI");  // Substitua "erro" ou ajuste conforme necessário

                try
                {
                    // Executar a stored procedure
                    cmd.ExecuteNonQuery();
                    conexao.desconectar();
                }
                catch (Exception ex)
                {
                    // Tratar erro caso a execução falhe
                    Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                Dados :
                                 Pedido Magento : {PedidoMagento}
                                 Origiem : 
                                 Mensagem : 
                                 Tipo : EXCLUI";
                }

                var sucesso = true;

                using (var client = new HttpClient(httpClientHandler))
                {



                    if (sucesso)
                    {
                        //teste Lubmix
                        var result = client.GetAsync(Dominio + Codigo + Filtro1).Result;
                        var retornoteste = result.IsSuccessStatusCode;

                        ReturnCode = result.StatusCode;

                        var content = result.Content.ReadAsStringAsync().Result;

                        dynamic novoJson = "";

                        Result = JsonConvert.DeserializeObject<ExpandoObject>(content);

                            novoJson = JsonConvert.DeserializeObject(content);

                            string novoJson2 = novoJson.erro;

     

                        if (!result.IsSuccessStatusCode)
                        {
                            dynamic teste2 = JsonConvert.DeserializeObject(content);
                            Message = teste2.message;

                            int statusCode = (int)result.StatusCode;
                            string mensagemErro =  $@"Plugin GetViaCEP
				                                             Operação: Get no ViaCEP.
                                                             Mensagem: Erro no Get - Erro {Message} Cod {statusCode}
					                                         Tipo: API";

                            // Criando a conexão



                            // Abrir a conexão com o banco
                            cmd.Connection = conexao.conectar();

                            // Definir o comando como execução de uma procedure
                            cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;

                            // Adicionando os parâmetros necessários
                            cmd.Parameters.Clear(); 

                            cmd.Parameters.AddWithValue("@PedidoMagento", PedidoMagento);
                            cmd.Parameters.AddWithValue("@Origem", "ENTIDADE");  // Substitua "valor_da_origem" pelo valor desejado
                            cmd.Parameters.AddWithValue("@Mensagem", mensagemErro);  // Passando a mensagem de erro
                            cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

                            try
                            {
                                // Executar a stored procedure
                                cmd.ExecuteNonQuery();
                                
                            }
                            catch (Exception ex)
                            {
                                // Tratar erro caso a execução falhe
                                Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                Dados :
                                 Pedido Magento : {PedidoMagento}
                                 Origiem : Entidade
                                 Mensagem :  {mensagemErro}
                                 Tipo : INSERE";
                            }
                            conexao.desconectar();


                        }

                        else if (result.IsSuccessStatusCode && string.IsNullOrEmpty(novoJson2))
                        {
                            Registro = true;
                        }
                        else
                        {
                            Registro = false;
                            Message = "Não Encontrou o CEP " + Codigo + ", para inclusão automática";
                           
                            int statusCode = (int)result.StatusCode;

                            string mensagemErro = $@"Plugin GetViaCEP
				                                   Operação: Get no ViaCEP.
                                                   Mensagem: Cep não Cadastrado no VIACEP - {Message} -  Cod {statusCode}
					                               Tipo: API";

                            // Criando a conexão



                            // Abrir a conexão com o banco
                            cmd.Connection = conexao.conectar();

                            // Definir o comando como execução de uma procedure
                            cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;

                            // Adicionando os parâmetros necessários
                            cmd.Parameters.Clear();

                            cmd.Parameters.AddWithValue("@PedidoMagento", PedidoMagento);
                            cmd.Parameters.AddWithValue("@Origem", "ENTIDADE");  // Substitua "valor_da_origem" pelo valor desejado
                            cmd.Parameters.AddWithValue("@Mensagem", mensagemErro);  // Passando a mensagem de erro
                            cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

                            try
                            {
                                // Executar a stored procedure
                                cmd.ExecuteNonQuery();
                              
                            }
                            catch (Exception ex)
                            {
                                // Tratar erro caso a execução falhe
                                Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                Dados :
                                 Pedido Magento : {PedidoMagento}
                                 Origiem : Entidade
                                 Mensagem :  {mensagemErro}
                                 Tipo : INSERE";
                            }
                            conexao.desconectar();

                        }


                    }
                    else if (!sucesso)
                    {
                        Registro = false;
                        Message = "A API de integração do CEP não está funcionando!";
                        string mensagemErro = $@"Plugin GetViaCEP
				                               Operação: Get no ViaCEP.
                                               Mensagem:  {Message} 
					                           Tipo: API";

                        // Abrir a conexão com o banco
                        cmd.Connection = conexao.conectar();

                        // Definir o comando como execução de uma procedure
                        cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        // Adicionando os parâmetros necessários
                        cmd.Parameters.Clear();

                        cmd.Parameters.AddWithValue("@PedidoMagento", PedidoMagento);
                        cmd.Parameters.AddWithValue("@Origem", "ENTIDADE");  // Substitua "valor_da_origem" pelo valor desejado
                        cmd.Parameters.AddWithValue("@Mensagem", mensagemErro);  // Passando a mensagem de erro
                        cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

                        try
                        {
                            // Executar a stored procedure
                            cmd.ExecuteNonQuery();
                           
                        }
                        catch (Exception ex)
                        {
                            // Tratar erro caso a execução falhe
                            Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                Dados :
                                 Pedido Magento : {PedidoMagento}
                                 Origiem : Entidade
                                 Mensagem :  {mensagemErro}
                                 Tipo : INSERE";
                        }
                        conexao.desconectar();
                    }
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;

                
              

                SqlCommand cmd = new SqlCommand();
                string mensagemErro = Message;

                // Abrir a conexão com o banco
                cmd.Connection = conexao.conectar();

                // Definir o comando como execução de uma procedure
                cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                // Adicionando os parâmetros necessários
                cmd.Parameters.Clear();

                cmd.Parameters.AddWithValue("@PedidoMagento", PedidoMagento);
                cmd.Parameters.AddWithValue("@Origem", "ENTIDADE");  // Substitua "valor_da_origem" pelo valor desejado
                cmd.Parameters.AddWithValue("@Mensagem", mensagemErro);  // Passando a mensagem de erro
                cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

               
                    // Executar a stored procedure
                    cmd.ExecuteNonQuery();

                
                conexao.desconectar();

            }
        }
    }
}