using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api PutTokenMagento")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api PutTokenMagento")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserindo api PutTokenMagento")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api PutTokenMagento")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api PutTokenMagento")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api PutTokenMagento")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PutTokenMagento : IStepTask
    {
        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
        [Order(1)]
        [beew4y.BPA.Essential.Required]
        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        // Obrigatório em tela ou não...
        public string Url { get; set; }

        [Input(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        [beew4y.BPA.Essential.Required]
        public string Json { get; set; }

        #region Outputs

        [Output(PropertyType.String, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Resultado")]
        [Translate(Idiom.Spanish, "Resultado")]
        public string Result { get; set; }

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.String, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }

        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;
        #endregion


        public void Execute(dynamic bo)
        {
            var httpClientHandler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true,
                UseCookies = true, 
                AllowAutoRedirect = true 
            };
            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();

            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    ClassToken classToken = JsonConvert.DeserializeObject<ClassToken>(Json);

                    if (classToken == null || string.IsNullOrEmpty(classToken.username) || string.IsNullOrEmpty(classToken.password))
                        throw new Exception("Usuário ou senha não informados no JSON.");

                    var classSendToken = new
                    {
                        username = classToken.username,
                        password = classToken.password
                    };

                    var json = JsonConvert.SerializeObject(classSendToken);

                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
                    );
                    client.DefaultRequestHeaders.Add("Cache-Control", "no-cache");

                    var result = client.PostAsync(Dominio + Url, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;

                    if (result.IsSuccessStatusCode)
                    {
                        TemRegistro = true;
                        if (content.TrimStart().StartsWith("{"))
                        {
                            dynamic obj = JsonConvert.DeserializeObject(content);
                            Result = obj.access_token ?? content;
                        }
                        else
                        {
                            Result = content.Trim('"');
                        }
                    }
                    else
                    {
                        TemRegistro = false;
                        LogProcesso.AdicionarLog("Erro não Sucesso", $"Mensagem: {result.StatusCode} - {content}");
                        LogExec = LogProcesso;
                    }
                }
            }


            catch (Exception ex)
            {
                Success = false;
                LogProcesso.AdicionarLog("Erro de Exceção", ex.Message);
                LogExec = LogProcesso;
            }
        }


    }
}