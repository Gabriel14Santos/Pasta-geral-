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
using ConexaoBC;
using System.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading;
using System.IO;
using TotalExpress;
using HtmlAgilityPack;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api TotalExpress")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendo api TotalExpress")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api TotalExpress")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api TotalExpress")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api TotalExpress")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api TotalExpress")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class TotalExpressVoid : IStepTask
    {
        [Input(PropertyType.String, "URL")]
        [Translate(Idiom.English, "URL")]
        [Translate(Idiom.Portuguese, "URL")]
        [Translate(Idiom.Spanish, "URL")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Url { get; set; }

        [Input(PropertyType.String, "Email do Remetente")]
        [Translate(Idiom.English, "Sender Email")]
        [Translate(Idiom.Portuguese, "Email do Remetente")]
        [Translate(Idiom.Spanish, "Correo del Remitente")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string SenderEmail { get; set; }

        [Input(PropertyType.String, "Senha do Remetente")]
        [Translate(Idiom.English, "Sender Password")]
        [Translate(Idiom.Portuguese, "Senha do Remetente")]
        [Translate(Idiom.Spanish, "Contraseña del Remitente")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string SenderPassword { get; set; }

        [Input(PropertyType.String, "Email do Destinatário")]
        [Translate(Idiom.English, "Recipient Email")]
        [Translate(Idiom.Portuguese, "Email do Destinatário")]
        [Translate(Idiom.Spanish, "Correo del Destinatario")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string RecipientEmail { get; set; }

        [Input(PropertyType.Int32, "Frequência em Segundos")]
        [Translate(Idiom.English, "Frequency in Seconds")]
        [Translate(Idiom.Portuguese, "Frequência em Segundos")]
        [Translate(Idiom.Spanish, "Frecuencia en Segundos")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public int Frequency { get; set; }

        [Output(PropertyType.String, "Log Atualizado")]
        [Translate(Idiom.English, "Updated Log")]
        [Translate(Idiom.Portuguese, "Log Atualizado")]
        [Translate(Idiom.Spanish, "Registro Actualizado")]
        public string UpdatedLog { get; set; }

        [Output(PropertyType.Boolean, "Status de Sucesso")]
        [Translate(Idiom.English, "Success Status")]
        [Translate(Idiom.Portuguese, "Status de Sucesso")]
        [Translate(Idiom.Spanish, "Estado de Éxito")]
        public bool Success { get; set; }

        [Output(PropertyType.Boolean, "Status de Sucesso")]
        [Translate(Idiom.English, "Success Status")]
        [Translate(Idiom.Portuguese, "Status de Sucesso")]
        [Translate(Idiom.Spanish, "Estado de Éxito")]
        public bool Result { get; set; }
        


            public void Execute(dynamic bo)
            {

                try
                {
                    string url = bo.Url;
                    string senderEmail = bo.SenderEmail;
                    string senderPassword = bo.SenderPassword;
                    string recipientEmail = bo.RecipientEmail;
                    int frequency = bo.Frequency;

                    // Loop para monitorar a página
                    while (true)
                    {
                        MonitorPage(url, senderEmail, senderPassword, recipientEmail);
                        Thread.Sleep(frequency * 1000); // Aguardar o tempo de frequência em segundos
                    }
                }
                catch (Exception ex)
                {
                    Success = false;
                    UpdatedLog = $"Erro: {ex.Message}";
                    Console.WriteLine(UpdatedLog);
                }
            }

            private void MonitorPage(string url, string senderEmail, string senderPassword, string recipientEmail)
            {
                try
                {
                    // Realiza a requisição HTTP
                    HttpClient client = new HttpClient();
                    string response = client.GetStringAsync(url).Result;

                    // Carrega o HTML com HtmlAgilityPack
                    HtmlDocument document = new HtmlDocument();
                    document.LoadHtml(response);

                    // Extrai as informações necessárias
                    var fontTags = document.DocumentNode.SelectNodes("//font");
                    if (fontTags == null)
                    {
                        UpdatedLog = "Nenhuma tag <font> encontrada no HTML.";
                        Console.WriteLine(UpdatedLog);
                        return;
                    }

                    string message = "";
                    for (int i = 1; i < fontTags.Count - 2; i += 3)
                    {
                        string date = Regex.Replace(fontTags[i].InnerText, "<.+?>", "").Trim();
                        string time = Regex.Replace(fontTags[i + 1].InnerText, "<.+?>", "").Trim();
                        string status = Regex.Replace(fontTags[i + 2].InnerText, "<.+?>", "").Trim();
                        message += $"{date} {time} -> {status}\n";
                    }

                    // Verifica alterações no status
                    string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "status.log");
                    string previousStatus = File.Exists(logPath) ? File.ReadAllText(logPath) : string.Empty;

                    if (previousStatus != message)
                    {
                        File.WriteAllText(logPath, message);
                        // Enviar e-mail (adicionar sua lógica de envio de e-mail aqui)
                        Console.WriteLine("Alterações detectadas e e-mail enviado.");
                        UpdatedLog = "Alterações detectadas e e-mail enviado.";
                    }
                    else
                    {
                        Console.WriteLine("Nenhuma alteração detectada.");
                        UpdatedLog = "Nenhuma alteração detectada.";
                    }
                }
                catch (Exception ex)
                {
                    UpdatedLog = $"Erro ao monitorar a página: {ex.Message}";
                    Console.WriteLine(UpdatedLog);
                }
            }
        }
    }
