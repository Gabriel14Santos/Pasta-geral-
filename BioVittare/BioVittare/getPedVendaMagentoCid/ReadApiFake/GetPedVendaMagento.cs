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

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api Magento getPedVendaCid")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendo api Magento getPedVendaCid")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api Magento getPedVendaCid")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api Magento getPedVendaCid")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api Magento getPedVendaCid")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api Magento getPedVendaCid")] //Nome do plugin em espanhol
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
            var classInfAdicionais = new ClassInfAdicionais();
            classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonInfAdicionais);

            DateTime dataConvertida = DateTime.Parse(classInfAdicionais.filtro1Inf);
            dataConvertida = dataConvertida.AddHours(3);

            string filter1 = classInfAdicionais.filtro1;
            string filter2 = classInfAdicionais.filtro2;
            string filter3 = classInfAdicionais.filtro3; // Novo filtro 3

            string datafilter1 = dataConvertida.ToString("yyyy/MM/dd HH:mm:ss");
            string datafilter2 = classInfAdicionais.filtro2Inf;
            string datafilter3 = classInfAdicionais.filtro3Inf; // Novo valor para filtro 3

            // Ajustando a string de filtros para incluir o novo filtro
            var filtro = "filter[1][attribute]=" + filter1 + "&filter[1][gt]=" + datafilter1 +
                         "&filter[2][attribute]=" + filter2 + "&filter[2][gt]=" + datafilter2 +
                         "&filter[3][attribute]=" + filter3 + "&filter[3][null]=" + datafilter3 + // Novo filtro
                         "&order=updated_at&dir=asc";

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
            string oauthSignature = GenerateSignature(url, consumerKey, consumerSecret, accessToken, tokenSecret, oauthTimestamp, oauthNonce, filter1, datafilter1, filter2, datafilter2, filter3, datafilter3);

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
            //Console.WriteLine("Cabeçalho de Autorização:");
           //Console.WriteLine(authorizationHeader);
           // Console.WriteLine("URL Final: " + url);

            // Executar a requisição
            var response = client.Execute(request);

            if (response.IsSuccessful)
            {
               // Console.WriteLine("Resposta da API:");
               // Console.WriteLine(response.Content);

                List<ClassRecebPed> listaPedidos = new List<ClassRecebPed>();
                var jObject = JObject.Parse(response.Content);

                // Iterar sobre as propriedades dinamicamente
                foreach (var property in jObject.Properties())
                {
                    string entityId = property.Name;
                    var orderData = property.Value;

                    ClassRecebPed order = orderData.ToObject<ClassRecebPed>();

                    listaPedidos.Add(order);
                }

                QTDRegistro = listaPedidos.Count();
                Result = listaPedidos;

            }
            else
            {
                //Console.WriteLine($"Erro: {response.StatusCode}");
                //Console.WriteLine($"Conteúdo de Resposta: {response.Content}");
            }

            // Funções auxiliares para gerar timestamp, nonce e assinatura
            static string GenerateTimestamp()
            {
                return ((int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString();
            }

            static string GenerateNonce()
            {
                return Guid.NewGuid().ToString("N");
            }

            static string GenerateSignature(string url, string consumerKey, string consumerSecret, string accessToken, string tokenSecret, string timestamp, string nonce, string filter1, string datafilter1, string filter2, string datafilter2, string filter3, string datafilter3)
            {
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
            { "filter[2][gt]", datafilter2 },
            { "filter[3][attribute]", filter3 },
            { "filter[3][null]", datafilter3 },
            { "order", "updated_at" },
            { "dir", "asc" },
        };

                string baseString = CreateBaseString("GET", url, parameters);
              //  Console.WriteLine($"Base String: {baseString}");

                string key = $"{Uri.EscapeDataString(consumerSecret)}&{Uri.EscapeDataString(tokenSecret)}";

                using (var hmacsha1 = new HMACSHA1(Encoding.ASCII.GetBytes(key)))
                {
                    byte[] hashBytes = hmacsha1.ComputeHash(Encoding.ASCII.GetBytes(baseString));
                    return Convert.ToBase64String(hashBytes);
                }
            }

            static string CreateBaseString(string method, string url, SortedDictionary<string, string> parameters)
            {
                var parameterString = string.Join("&", parameters.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
                return $"{method.ToUpper()}&{Uri.EscapeDataString(url.Split('?')[0])}&{Uri.EscapeDataString(parameterString)}";
            }
        }

    }
}

