using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Net.Http;
using System.Text;
using ConexaoBC;
using System.Data.SqlClient;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO postCEP")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO postCEP")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO postCEP")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postCEP")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postCEP")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postCEP")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostCEP : IStepTask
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

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        // Obrigatório em tela ou não...
        public string Url { get; set; }

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Token { get; set; }

        [Input(PropertyType.String, "CodigoCidade")]
        [Translate(Idiom.English, "CodeCity")]
        [Translate(Idiom.Portuguese, "CodigoCidade")]
        [Translate(Idiom.Spanish, "CodigoCidade")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public string CodigoCidade { get; set; }

        [Input(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        [beew4y.BPA.Essential.Required]
        public string Json { get; set; }
        [beew4y.BPA.Essential.Order(5)]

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

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;


        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;
        #endregion

        public void Execute(dynamic bo)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };
            try
            {

                using (var client = new HttpClient(httpClientHandler))
                {
                    // Inicializando a conexão
                    Conexao conexao = new Conexao(Base);
                    SqlConnection con = conexao.conectar();  // Abrindo a conexão

                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);

                    var classPedSite = new ClassPedSite();
                    ClassAlvo classAlvo = new ClassAlvo();
                    classPedSite = JsonConvert.DeserializeObject<ClassPedSite>(Json);

                    classAlvo.Codigo = classPedSite.cep.Replace("-", "");
                    classAlvo.Sequencia = "-1";
                    classAlvo.Logradouro = classPedSite.logradouro;
                    classAlvo.CodigoCidade = CodigoCidade;
                    classAlvo.CodigoCidadeCorreio = (Int64.Parse(CodigoCidade)).ToString();
                    classAlvo.Bairro = classPedSite.bairro;

                    var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });


                    SqlCommand cmd = new SqlCommand();
                    // Abrir a conexão com o banco
                    cmd.Connection = conexao.conectar();

                    // Definir o comando como execução de uma procedure
                    cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // Adicionando os parâmetros necessários
                    cmd.Parameters.AddWithValue("@PedidoMagento", classPedSite.PedMagento);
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
                                 Pedido Magento : {classPedSite.PedMagento}
                                 Origiem : 
                                 Mensagem : 
                                 Tipo : INSERE";
                    }
                    conexao.desconectar();


                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                    var result = client.PostAsync(Dominio + Url, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;

                     Result = content;

                    if (result.IsSuccessStatusCode)
                    {
                        TemRegistro = true;
                       
                    }

                    else
                    {
                        TemRegistro = false;
                        Result = JsonConvert.DeserializeObject(content);
                        string str = JsonConvert.SerializeObject(Result);
                        dynamic obj = JsonConvert.DeserializeObject(str);
                        Message = obj.Message;

                        int statusCode = (int)result.StatusCode;
                        //int statusCode = (int)result.StatusCode;
                        //string mensagemErro = $@"Erro na inclusão da Entidade - Erro {str} Cod {statusCode}";
                        string mensagemErro = $@"
                            Plugin: PostCEP
                            Operação: Inclusão de CEP
                            Mensagem: Erro ao incluir o CEP. Detalhes: {str}.
                            Código do Status: {statusCode}
                            Tipo: API";

                        // Criando a conexão

                        cmd.CommandText= string.Empty; 
                            cmd.Parameters.Clear();

                        // Abrir a conexão com o banco
                        cmd.Connection = conexao.conectar();

                        // Definir o comando como execução de uma procedure
                        cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        // Adicionando os parâmetros necessários
                        cmd.Parameters.AddWithValue("@PedidoMagento", classPedSite.PedMagento);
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
                                 Pedido Magento : {classPedSite.PedMagento}
                                 Origiem : Entidade
                                 Mensagem :  {mensagemErro}
                                 Tipo : INSERE";
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;

                // Inicializando a conexão
                Conexao conexao = new Conexao(Base);
                SqlConnection con = conexao.conectar();  // Abrindo a conexão 
                SqlCommand cmd = new SqlCommand();
                
                var classPedSite = new ClassPedSite();
                classPedSite = JsonConvert.DeserializeObject<ClassPedSite>(Json);

                cmd.CommandText = string.Empty;
                cmd.Parameters.Clear();

                // Abrir a conexão com o banco
                cmd.Connection = conexao.conectar();

                // Definir o comando como execução de uma procedure
                cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                // Adicionando os parâmetros necessários
                cmd.Parameters.AddWithValue("@PedidoMagento", classPedSite.PedMagento);
                cmd.Parameters.AddWithValue("@Origem", "ENTIDADE");  // Substitua "valor_da_origem" pelo valor desejado
                cmd.Parameters.AddWithValue("@Mensagem", $"Plugin: PostCEP   Operação: Execução do Processo (Try Geral)   Mensagem: Erro crítico durante a execução. Detalhes: {ex.Message}.  Tipo: API");  // Passando a mensagem de erro
                cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

               
                    // Executar a stored procedure
                    cmd.ExecuteNonQuery();
                    conexao.desconectar();
                
               
            }
        }
    }
}
