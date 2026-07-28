using beew4y.BPA.Essential;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using ALVOgetPedVendaFilter2;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Data.SqlClient;
using System.Data;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api ALVO DeletePedVenda")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendoapi ALVO DeletePedVenda")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api ALVO DeletePedVenda")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api ALVO DeletePedVenda")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api ALVO DeletePedVenda")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api ALVO DeletePedVenda")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ALVOgetDeletePedVenda : IStepTask
    {
        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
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


        [Input(PropertyType.String, "Filtro1")]
        [Translate(Idiom.English, "Filtro1")]
        [Translate(Idiom.Portuguese, "Filtro1")]
        [Translate(Idiom.Spanish, "Filtro1")]
        [beew4y.BPA.Essential.Required]
        // Obrigatório em tela ou não...
        public string Filtro1 { get; set; }

        [Input(PropertyType.String, "NumPedido")]
        [Translate(Idiom.English, "NumPedido")]
        [Translate(Idiom.Portuguese, "NumPedido")]
        [Translate(Idiom.Spanish, "NumPedido")]
        [beew4y.BPA.Essential.Required]
        // Obrigatório em tela ou não...
        public string NumPedido { get; set; }

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        public string Token { get; set; }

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

        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;
        #endregion

        public void Execute(dynamic bo)

        {
            var httpClientHandler = new HttpClientHandler();
            var URLTeste = Dominio + Url + Filtro1 + NumPedido;
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>

            {
                return true;
            };
            try
            {
                // using (var client = new HttpClient())
                using (var client = new HttpClient(httpClientHandler))
                {
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);
                    //Authorization = new AuthenticationHeaderValue("Bearer", Token);

                    var result = client.GetAsync(URLTeste).Result;
                    var content = result.Content.ReadAsStringAsync().Result;
                    if (result.IsSuccessStatusCode)
                    {
                        TemRegistro = true;
                    }
                    else
                    {
                        TemRegistro = false;
                        Success = false;
                        dynamic testex = JsonConvert.DeserializeObject(content);
                        Message = testex.FriendlyInnerExceptionMessage;
                        if (Message == null)
                        {
                            Message = testex.Message;
                        }
                    }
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
