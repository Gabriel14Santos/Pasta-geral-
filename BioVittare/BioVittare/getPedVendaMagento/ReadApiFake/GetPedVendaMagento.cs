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
using System.Data;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api Magento getPedVenda")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendo api Magento getPedVenda")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api Magento getPedVenda")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api Magento getPedVenda")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api Magento getPedVenda")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api Magento getPedVenda")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GetPedVendaMagento : IStepTask
    {
        [Input(PropertyType.String, "JsonInfAdicionais")]
        [Translate(Idiom.English, "JsonInfAdicionais")]
        [Translate(Idiom.Portuguese, "JsonInfAdicionais")]
        [Translate(Idiom.Spanish, "JsonInfAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string JsonInfAdicionais { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Base { get; set; }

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

        [Output(PropertyType.Boolean, "HoraListaVazia")]
        [Translate(Idiom.English, "HoraListaVazia")]
        [Translate(Idiom.Portuguese, "HoraListaVazia")]
        [Translate(Idiom.Spanish, "HoraListaVazia")]
        public string  HoraListaVazia { get; set; } = string.Empty;

        #endregion
        public void Execute(dynamic bo)
        {
            var classInfAdicionais = new ClassInfAdicionais();
            classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonInfAdicionais);


            DateTime dataConvertida = DateTime.Parse(classInfAdicionais.filtro1Inf);
            dataConvertida = dataConvertida.AddHours(3);

            string filter1 = classInfAdicionais.filtro1;
            string filter2 = classInfAdicionais.filtro2;

            //            string datafilter1 = classInfAdicionais.filtro1Inf;
            string datafilter1 = dataConvertida.ToString("yyyy/MM/dd HH:mm:ss");

            string datafilter2 = classInfAdicionais.filtro2Inf;


            var filtro = "filter[1][attribute]=" + classInfAdicionais.filtro1 + "&filter[1][gt]=" + datafilter1 + "&filter[2][attribute]=" + classInfAdicionais.filtro2 + "&filter[2][eq]=" + classInfAdicionais.filtro2Inf + "&order=updated_at&dir=asc";
            //
            var url = classInfAdicionais.dominio + classInfAdicionais.url + filtro;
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
            string oauthSignature = GenerateSignature(url, consumerKey, consumerSecret, accessToken, tokenSecret, oauthTimestamp, oauthNonce, filter1, datafilter1, filter2, datafilter2);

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

            // Logando o cabeçalho de autorização e a URL
            // Console.WriteLine("Cabeçalho de Autorização:");
            //Console.WriteLine(authorizationHeader);
            // Console.WriteLine("URL Final: " + url);

            // Executar a requisição
            var response = client.Execute(request);

            if (response.IsSuccessful)
            {
                try
                {

                    


                    // Desserializa o JSON para um JObject
                    var jObject = JObject.Parse(response.Content);
                    List<ClassRecebPed> listaPedidos = new List<ClassRecebPed>();
                    List<ClassRecebPed> listaSaida = new List<ClassRecebPed>();
                    
                    StringBuilder listaIncrementIds = new StringBuilder();

                    // Iterar sobre as propriedades dinamicamente
                    foreach (var property in jObject.Properties())
                    {
                        string entityId = property.Name;
                        var orderData = property.Value;

                        // Converte para a classe ClassRecebPed
                        ClassRecebPed order = orderData.ToObject<ClassRecebPed>();
                        listaPedidos.Add(order);

                        // Adiciona o increment_id à string se não for nulo
                        if (!string.IsNullOrEmpty(order.increment_id))
                        {
                            if (listaIncrementIds.Length > 0)
                                listaIncrementIds.Append(", ");

                            listaIncrementIds.Append($"'{order.increment_id}'");
                        }
                    }


                    //QTDRegistro = listaPedidos.Count();
                    //Result = listaPedidos;

                    // Verifica se listaIncrementIds tem conteúdo antes de executar o SQL
                    if(listaIncrementIds.Length > 0)
{
                        // Inicializando a conexão
                        Conexao conexao = new Conexao(Base);
                        SqlConnection con = conexao.conectar();  // Abrindo a conexão

                        SqlCommand cmd = new SqlCommand
                        {
                            Connection = con,  // Associando a conexão ao comando
                            CommandText = @"
                                SELECT PEDIDO_MAGENTO
                                FROM USER_TABELA_ERROS
                                WHERE PEDIDO_MAGENTO IN (" + listaIncrementIds.ToString() + @")"
                        };
                        try {

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                // Criar uma lista para armazenar os PEDIDO_MAGENTO que estão na tabela USER_TABELA_ERROS
                                List<string> pedidosComErro = new List<string>();

                                // Preencher a lista pedidosComErro com os resultados da consulta
                                while (reader.Read())
                                {
                                    // Obter o PEDIDO_MAGENTO e adicionar à lista
                                    pedidosComErro.Add(reader["PEDIDO_MAGENTO"].ToString());
                                }

                                // Remover os itens da listaPedidos que têm o PEDIDO_MAGENTO presente na lista pedidosComErro
                                listaSaida = listaPedidos.Where(pedido => !pedidosComErro.Contains(pedido.increment_id)).ToList();

                                // Contar os itens restantes
                                int quantidadeRestante = listaSaida.Count;

                                // Verificar se há itens restantes na lista
                                if (quantidadeRestante > 0)
                                {
                                    // Define a quantidade de registros e a lista final de resultados
                                    QTDRegistro = listaSaida.Count();
                                    Result = listaSaida;



                                }
                                else
                                {
                                    foreach (var List in listaPedidos)
                                    {
                                        HoraListaVazia = List.updated_at.ToString();
                                        QTDRegistro = 0;
                                        Result = "";
                                    }

                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Success = false;
                            QTDRegistro = 0;
                            Result = "";
                            WrongMessage = "Erro ao executar o comando SQL: " + ex.Message;
                        }


                    }

                }
                catch (JsonSerializationException)
                {
                    QTDRegistro = 0;
                    Result = "";
                }
            }
            else
            {
                Success = false;
                QTDRegistro = 0;
                Result = "";

                int statusCode = (int)response.StatusCode;

                if (!string.IsNullOrEmpty(response.Content))
                {
                    WrongMessage = $"Erro retornado pela API - Cod de retorno {statusCode}: {response.Content}. ";
                }
                else
                {
                    WrongMessage = $"Erro desconhecido. A resposta da API está vazia. Cod de Erro {statusCode}";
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

            static string GenerateSignature(string url, string consumerKey, string consumerSecret, string accessToken, string tokenSecret, string timestamp, string nonce, string filter1, string datafilter1, string filter2, string datafilter2)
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
                    { "filter[1][attribute]", filter1 },
                    { "filter[1][gt]", datafilter1 },
                    { "filter[2][attribute]", filter2 },
                    { "filter[2][eq]", datafilter2 },
                    { "order", "updated_at"},
                    { "dir", "asc"},


                };

                // Criar o base string
                string baseString = CreateBaseString("GET", url, parameters);
                //Console.WriteLine($"Base String: {baseString}"); // Log da base string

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
