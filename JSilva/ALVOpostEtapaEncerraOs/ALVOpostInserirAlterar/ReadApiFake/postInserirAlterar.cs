using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using PostPedVenda2;
using Newtonsoft.Json.Serialization;
using System.Runtime.InteropServices;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO postInserirAlterar")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO postInserirAlterar")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO postInserirAlterar")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postInserirAlterar")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postInserirAlterar")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postInserirAlterar")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class postInserirAlterar : IStepTask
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
            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    client.Timeout = TimeSpan.FromMinutes(5);
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);

                    var Dados = JsonConvert.DeserializeObject<jsonRetorno>(JsonDados);
                    ClassAlvo classAlvo = new ClassAlvo();
                    classAlvo.Numero = Dados.Numero;
                    if (Dados.Tipo == "GerouOrdem")
                    {
                        classAlvo.pedVendaUserFieldsObject = new pedVendaUserFieldsObject();
                        classAlvo.pedVendaUserFieldsObject.UserGerouOrdServ = Dados.Info;
                    }
                    var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });
                 
                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                    var result = client.PostAsync(Url, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;
                    Result = result;
                    TemRegistro = true;
                    Success = false;
                    dynamic testex = JsonConvert.DeserializeObject(content);
                    Message = testex.FriendlyInnerExceptionMessage;
                    if (Message != null)
                    {
                        Message = testex.Message;
                    }
                    else
                    {
                        Success = true;
                        TemRegistro = false;
                    }
                    Console.WriteLine("Mensagem" + Message);
                }
            }

            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }
        internal class JsonString
        {
        }
    }
}
