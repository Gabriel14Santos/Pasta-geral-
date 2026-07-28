using beew4y.BPA.Essential;
using System.Net.Http;
using System.Text;
using System;
using System.IO;
using JsonClasAlvo;
using Newtonsoft.Json;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO postInserirFotoOS")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO postInserirFotoOS")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO postInserirFotoOS")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postInserirFotoOS")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postInserirFotoOS")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postInserirFotoOS")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class postInserirFotoOS : IStepTask
    {

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Token { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Url { get; set; }

        [Input(PropertyType.String, "JsonDados")]
        [Translate(Idiom.English, "JsonDados")]
        [Translate(Idiom.Portuguese, "JsonDados")]
        [Translate(Idiom.Spanish, "JsonDados")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string JsonDados { get; set; }

        [Input(PropertyType.String, "PathImage")]
        [Translate(Idiom.English, "PathImage")]
        [Translate(Idiom.Portuguese, "PathImage")]
        [Translate(Idiom.Spanish, "PathImage")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public string PathImage { get; set; }


        [Input(PropertyType.String, "Base")]
        [Options("J_Silva", "J_Silva", "J_Silva", "J_Silva")]
        [Options("J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }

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

            var classJson = new ClassAlvo();
            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    // Adicionar o token ao cabeçalho da requisição
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                    // Adicionar o cabeçalho personalizado "riosoft-token" com o valor do token
                    client.DefaultRequestHeaders.Add("riosoft-token", Token);

                    using (var content = new MultipartFormDataContent())
                    {
                        // Adicionar a imagem ao conteúdo do formulário
                        byte[] imageBytes = File.ReadAllBytes(PathImage);
                        content.Add(new ByteArrayContent(imageBytes), "File", "imagem.jpg");

                        //// Adicionar os dados JSON como parte do conteúdo
                        //StringContent jsonContent = new StringContent(JsonDados, Encoding.UTF8, "application/json");
                        //content.Add(jsonContent, "JsonDados");
                        classJson = JsonConvert.DeserializeObject<ClassAlvo>(JsonDados);

                        String URL = Url
                            + "?numeroOS=" + classJson.numeroOS
                            + "&descricao=" + classJson.descricao
                            + "&sequencia=" + classJson.sequencia
                            + "&codigoEmpresa=" + classJson.codigoEmpresa;

                        // Fazer a requisição POST
                        Result = client.PostAsync(URL, content).Result;

                        // Verificar se a requisição foi bem-sucedida
                        if (Result is HttpResponseMessage httpResponse)
                        {
                            // Verificar se a resposta é bem-sucedida
                            if (httpResponse.IsSuccessStatusCode)
                            {
                                // Ler o conteúdo da resposta
                                string responseContent = httpResponse.Content.ReadAsStringAsync().Result;

                                // Verificar se a resposta contém a mensagem de sucesso
                                if (responseContent.Contains("Imagem salva com sucesso"))
                                {
                                    Success = true;
                                    Message = "Imagem salva com sucesso.";
                                }
                                else
                                {
                                    Success = false;
                                    Message = "Resposta do servidor não contém a mensagem esperada.";
                                }
                            }
                            else
                            {
                                Success = false;
                                Message = "Ocorreu um erro ao fazer o upload da imagem. Status Code: " + httpResponse.StatusCode;
                            }
                        }
                        else
                        {
                            Success = false;
                            Message = "Ocorreu um erro ao fazer o upload da imagem. Resposta inválida.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }
    }
}