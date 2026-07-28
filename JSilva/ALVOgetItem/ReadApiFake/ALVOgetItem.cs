using Newtonsoft.Json.Linq;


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

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api ALVO retorna Item")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendoapi ALVO retorna Item")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api ALVO retorna Item")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api ALVO retorna Item")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api ALVO retorna Item")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api ALVO retorna Item")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ALVOgetItem : IStepTask
    {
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

        [Input(PropertyType.String, "Filtro1")]
        [Translate(Idiom.English, "Filtro1")]
        [Translate(Idiom.Portuguese, "Filtro1")]
        [Translate(Idiom.Spanish, "Filtro1")]
        [beew4y.BPA.Essential.Order(3)]
        public string Filtro1 { get; set; }


        [Input(PropertyType.String, "Codigo")]
        [Translate(Idiom.English, "Codigo")]
        [Translate(Idiom.Portuguese, "Codigo")]
        [Translate(Idiom.Spanish, "Codigo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        // Obrigatório em tela ou não...
        public string Codigo { get; set; }

        [Input(PropertyType.String, "Filtro2")]
        [Translate(Idiom.English, "Filtro2")]
        [Translate(Idiom.Portuguese, "Filtro2")]
        [Translate(Idiom.Spanish, "Filtro2")]
        [beew4y.BPA.Essential.Order(5)]
        public string Filtro2 { get; set; }


        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Order(6)]

        public string Token { get; set; }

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
            var URLTeste = Dominio + Url + Filtro1 + Codigo + Filtro2;
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };

            try
            {
                //Test Jsilva

               // using (var client = new HttpClient())
                using (var client = new HttpClient(httpClientHandler))
                {
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);
                    //Authorization = new AuthenticationHeaderValue("Bearer", Token);

                    var result = client.GetAsync(URLTeste).Result;
                    var content = result.Content.ReadAsStringAsync().Result;

                    string jsonString = result.Content.ReadAsStringAsync().Result;

                    JToken jsonToken = JToken.Parse(jsonString);

                    if (jsonToken.Type == JTokenType.Array)
                    {
                        Result = JsonConvert.DeserializeObject<List<ExpandoObject>>(content);
                    }
                    else
                    {
                        Result = JsonConvert.DeserializeObject<ExpandoObject>(content);
                    }

                    if (Result != null )
                    {
                        if (Result == null )
                        {
                            Message = "Não possui Item com as configurações selecionadas";
                            TemRegistro = false;
                        }
                        else
                        {
                            TemRegistro = true;
                        }

                    }

                 
                    else
                    {
                        TemRegistro = false;
                        Message = "Não possui Item com as configurações selecionadas";
                    }

                    string str = JsonConvert.SerializeObject(Result);
                    Console.WriteLine("Aqui >>>>>>>> " + str);
                }

            }
            catch (Exception ex)
            {
                Success = false;
                Message = URLTeste + " - " + ex.Message;
            }
        }
    }
}
