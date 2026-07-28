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

           
            var url = classInfAdicionais.dominio+classInfAdicionais.url+ classInfAdicionais.clienteID;
            var client = new RestClient(url);

            // Credenciais OAuth
            string consumerKey = classInfAdicionais.consumerKey;
            string consumerSecret = classInfAdicionais.consumerSecret;
            string accessToken = classInfAdicionais.accessToken;
            string tokenSecret = classInfAdicionais.tokenSecret;

            // Gerar oauth_timestamp e oauth_nonce
            string oauthTimestamp = GenerateTimestamp();
            string oauthNonce = GenerateNonce();

            // Gerar a assinatura
            string oauthSignature = GenerateSignature(url, consumerKey, consumerSecret, accessToken, tokenSecret, oauthTimestamp, oauthNonce);

            var request = new RestRequest(url, Method.Get);

            // Adicionar cabeçalho de autorização de forma dinâmica
            string authorizationHeader =
                $"OAuth oauth_consumer_key=\"{consumerKey}\", " +
                $"oauth_token=\"{accessToken}\", " +
                $"oauth_signature_method=\"HMAC-SHA1\", " +
                $"oauth_timestamp=\"{oauthTimestamp}\", " +
                $"oauth_nonce=\"{oauthNonce}\", " +
                $"oauth_version=\"1.0\", " +
                $"oauth_signature=\"{Uri.EscapeDataString(oauthSignature)}\"";

            request.AddHeader("Authorization", authorizationHeader);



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
            var response = client.Execute(request);

            int statusCode = (int)response.StatusCode;

            if (response.IsSuccessful)
            {
                
                var jObject = JObject.Parse(response.Content);
                Result = response.Content;
                TemRegistro = true;

            }
            else if (statusCode == 0)
            {
                TemRegistro = false;
                Message = $"Erro: {response.StatusCode} , Conteúdo de Resposta: {response.Content} ";

               
            }
            else 
            {
                TemRegistro = false;
                Message = $"Erro: {response.StatusCode} , Conteúdo de Resposta: {response.Content} ";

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


            static string GenerateTimestamp()
            {
                return ((int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString();
            }

            static string GenerateNonce()
            {
                return Guid.NewGuid().ToString("N");
            }

            static string GenerateSignature(string url, string consumerKey, string consumerSecret, string accessToken, string tokenSecret, string timestamp, string nonce)
            {
                // Parâmetros para gerar a assinatura
                var parameters = new SortedDictionary<string, string>
                {
                    { "oauth_consumer_key", consumerKey },
                    { "oauth_nonce", nonce },
                    { "oauth_signature_method", "HMAC-SHA1" },
                    { "oauth_timestamp", timestamp },
                    { "oauth_token", accessToken },
                    { "oauth_version", "1.0" },
                 };


                // Criar o base string
                string baseString = CreateBaseString("GET", url, parameters);
               

                // Criar o key para HMAC
                string key = $"{Uri.EscapeDataString(consumerSecret)}&{Uri.EscapeDataString(tokenSecret)}";

                // Gerar a assinatura usando HMAC-SHA1
                using (var hmacsha1 = new HMACSHA1(Encoding.ASCII.GetBytes(key)))
                {
                    byte[] hashBytes = hmacsha1.ComputeHash(Encoding.ASCII.GetBytes(baseString));
                    return Convert.ToBase64String(hashBytes);
                }
            }
            static string CreateBaseString(string method, string url, SortedDictionary<string, string> parameters)
            {
                // Concatena os parâmetros na ordem correta
                var parameterString = string.Join("&", parameters.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
                return $"{method.ToUpper()}&{Uri.EscapeDataString(url.Split('?')[0])}&{Uri.EscapeDataString(parameterString)}";
            }
        }
    }
}
