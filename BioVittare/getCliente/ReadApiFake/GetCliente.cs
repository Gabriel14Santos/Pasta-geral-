using beew4y.BPA.Essential;
using System;
using RestSharp;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using GetPedVendaAnyMarket2;
using Newtonsoft.Json;
using System.Dynamic;
using Newtonsoft.Json.Linq;
using ConexaoBC;
using System.Data.SqlClient;
using System.Net.Http;
using System.Net.Http.Headers;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api Magento getCliente")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendo api Magento getCliente")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api Magento getCliente")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api Magento getCliente")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api Magento getCliente")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api Magento getCliente")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GetCliente : IStepTask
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

        [Input(PropertyType.String, "JsonInfAdicionais")]
        [Translate(Idiom.English, "JsonInfAdicionais")]
        [Translate(Idiom.Portuguese, "JsonInfAdicionais")]
        [Translate(Idiom.Spanish, "JsonInfAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string JsonInfAdicionais { get; set; }

        #region Outputs

        [Output(PropertyType.Boolean, "QTDRegistro")]
        [Translate(Idiom.English, "QTDRegistro")]
        [Translate(Idiom.Portuguese, "QTDRegistro")]
        [Translate(Idiom.Spanish, "QTDRegistro")]
        public Int64 QTDRegistro { get; set; } = 0;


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

        [Output(PropertyType.String, "WrongMessage")]
        [Translate(Idiom.English, "WrongMessage")]
        [Translate(Idiom.Portuguese, "MensagemErro")]
        [Translate(Idiom.Spanish, "MensagemErro")]
        public string WrongMessage { get; set; } = string.Empty;

        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;

        #endregion
        public void Execute(dynamic bo)
        {
            //Conexão com a Base 
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();


            var classInfAdicionais = new ClassInfAdicionais();
            classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonInfAdicionais);


            var url = classInfAdicionais.dominio + classInfAdicionais.url + classInfAdicionais.clienteID;
            // var client = new RestClient(url);


            cmd.Connection = conexao.conectar();

            // Definir o comando como execução de uma procedure
            cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // Adicionando os parâmetros necessários
            cmd.Parameters.AddWithValue("@PedidoMagento", classInfAdicionais.PEDMAGNTO);
            cmd.Parameters.AddWithValue("@Origem", " ");  // Substitua "valor_da_origem" pelo valor desejado
            cmd.Parameters.AddWithValue("@Mensagem", " ");  // Passando a mensagem de erro
            cmd.Parameters.AddWithValue("@Tipo", "EXCLUI");  // Substitua "erro" ou ajuste conforme necessário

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
                                 Pedido Magento : {classInfAdicionais.PEDMAGNTO}
                                 Origiem : 
                                 Mensagem : 
                                 Tipo : INSERE";
            }
            conexao.desconectar();

            // Executar a requisição

            //Novo Tempo 

            var httpClientHandler = new HttpClientHandler();

            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>

            {
                return true;
            };

            using (var client = new HttpClient(httpClientHandler))
            {
                if (!string.IsNullOrEmpty(classInfAdicionais.token))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", classInfAdicionais.token);

                var result = client.GetAsync(url).Result;
                var retornoteste = result.StatusCode;
                var content = result.Content.ReadAsStringAsync().Result;

                if (result.IsSuccessStatusCode)
                {
                    string jsonResponse = content;
                    var token = JToken.Parse(jsonResponse);

                    Result = content;
                    TemRegistro = true;

                }
                else
                {
                    TemRegistro = false;
                    Message = $@"Plugin GetCliente
				        Operação: Sem Resposta no Get magento Cliente .
                        Mensagem: Codigo Retorno: {result.StatusCode} , Conteúdo de Resposta: {content}.
					    Tipo: API";

                    string mensagemErro = Message;

                    // Abrir a conexão com o banco
                    cmd.Connection = conexao.conectar();

                    // Definir o comando como execução de uma procedure
                    cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.Clear();
                    // Adicionando os parâmetros necessários
                    cmd.Parameters.AddWithValue("@PedidoMagento", classInfAdicionais.PEDMAGNTO);
                    cmd.Parameters.AddWithValue("@Origem", "ENTIDADE");  // Substitua "valor_da_origem" pelo valor desejado
                    cmd.Parameters.AddWithValue("@Mensagem", mensagemErro);  // Passando a mensagem de erro
                    cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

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
                                 Pedido Magento : {classInfAdicionais.PEDMAGNTO}
                                 Origiem : Entidade
                                 Mensagem :  {mensagemErro}
                                 Tipo : INSERE";
                    }
                }
            }
        }
    }
}
