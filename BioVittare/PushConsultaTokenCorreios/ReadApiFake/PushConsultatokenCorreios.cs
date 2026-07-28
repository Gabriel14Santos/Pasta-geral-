//using ALVOgetPedVendaFilter2;
using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using ConexaoBC;
using System;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using System.Net.Http.Headers;
using System.Xml.Schema;
using System.Drawing;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;
using System.Reflection.Metadata;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [@Description(Idiom.English, "Inserting api PushConsultaTokenCorreios")] //Objetivo do plugin em ingles
    [@Description(Idiom.Portuguese, "Inserindo api PushConsultaTokenCorreios")] //Objetivo do plugin em portugues
    [@Description(Idiom.Spanish, "Inserirndo PushConsultaTokenCorreios")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api PushConsultaTokenCorreios")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api PushConsultaTokenCorreios")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api PushConsultaTokenCorreios")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PushConsultatokenCorreios : IStepTask
    {

        [Input(PropertyType.String, "URL")]
        [Translate(Idiom.English, "URL")]
        [Translate(Idiom.Portuguese, "URL")]
        [Translate(Idiom.Spanish, "URL")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string URL { get; set; }

        [Input(PropertyType.String, "Cartao")]
        [Translate(Idiom.English, "Cartao")]
        [Translate(Idiom.Portuguese, "Cartao")]
        [Translate(Idiom.Spanish, "Cartao")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Cartao { get; set; }
        [Input(PropertyType.String, "Contrato")]
        [Translate(Idiom.English, "Contrato")]
        [Translate(Idiom.Portuguese, "Contrato")]
        [Translate(Idiom.Spanish, "Contrato")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Contrato { get; set; }

        [Input(PropertyType.Int32, "DR")]
        [Translate(Idiom.English, "DR")]
        [Translate(Idiom.Portuguese, "DR")]
        [Translate(Idiom.Spanish, "DR")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public int DR { get; set; }



        [Input(PropertyType.String, "Usuario")]
        [Translate(Idiom.English, "Usuario")]
        [Translate(Idiom.Portuguese, "Usuario")]
        [Translate(Idiom.Spanish, "Usuario")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(5)]
        public string Usuario { get; set; }

        [Input(PropertyType.String, "Key")]
        [Translate(Idiom.English, "Key")]
        [Translate(Idiom.Portuguese, "Key")]
        [Translate(Idiom.Spanish, "Key")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(6)]
        public string Key { get; set; }


        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(7)]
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

        [Output(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        public string Token { get; set; } = string.Empty;


        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }
        #endregion

        public void Execute(dynamic bo)
        {
            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();

            LogProcesso.AdicionarLog("Inicio da Atualização Token", "Geração do httpClientHandler");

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
                    if (!string.IsNullOrEmpty(Usuario) && !string.IsNullOrEmpty(Key))
                    {
                        string credentials = $"{Usuario}:{Key}";
                        string base64Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));

                        // Adicionar o cabeçalho de autenticação
                        //client.DefaultRequestHeaders.Add("Authorization", "Basic " + base64Credentials);

                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Credentials);

                        LogProcesso.AdicionarLog("Inlcusão de Credencial", @$"Dados Key: {Key} e Usuario: {Usuario}");
                    }
                    else
                    {
                        throw new Exception("Usuário e/ou Key não podem estar vazios.");
                    }
                    // Adiciona o cabeçalho correto baseado na variável Base
                    //string URL = "";
                    //if (Base == "Alvo_ERP_Teste")
                    //{
                    //    URL = "https://apihom.correios.com.br/token/v1/autentica/cartaopostagem";
                    //}
                    //else
                    //{
                    //    URL = "";
                    //}

                    LogProcesso.AdicionarLog("Inlcusão de URL ", @$"Dados  BASE: {Base} | URL: {URL} ");
                    ClassCorreios Dados = new ClassCorreios
                    {
                        numero = Cartao,
                        contrato = Contrato,
                        dr = DR
                    };
                    string AtualizaToken = JsonConvert.SerializeObject(Dados);
                    var stringContent = new StringContent(AtualizaToken, Encoding.UTF8, "application/json");
                    LogProcesso.AdicionarLog("Contrutor de Envio", @$"new StringContent({AtualizaToken}, Encoding.UTF8, ""application/json"")");

                    try
                    {
                        LogProcesso.AdicionarLog("Envio de Post", @$"Antes da Chamada");
                        var result = client.PostAsync(URL, stringContent).Result;
                        var content = result.Content.ReadAsStringAsync().Result;
                        LogProcesso.AdicionarLog("Envio de Post", @$"Result Retorno {result}");
                        if (result.IsSuccessStatusCode)
                        {
                            RetornoCorreios DadosToken = JsonConvert.DeserializeObject<RetornoCorreios>(content);

                            Token = DadosToken.Token;
                            Success = true;
                            Result = result;
                            if (Token != "")
                            {
                                TemRegistro = true;
                            }

                            LogProcesso.AdicionarLog("Envio de Post", @$" Retorno Sucesso {content}");
                        }
                        else
                        {

                            int retornoCODRecibo = (int)result.StatusCode;
                            Success = false;
                            TemRegistro = false;
                            Result = result;
                            LogProcesso.AdicionarLog("Retorno de Post", @$" Retorno Erro na Execução  Cod: {retornoCODRecibo}  |  Result : {Result}");
                        }
                    }
                    catch (Exception ex)
                    {

                        
                        LogProcesso.AdicionarLog("Erro de Post", @$" Retorno Erro na Execução Mensagem {ex.Message} >> Dados De Envio << URL: {URL} | Json : {AtualizaToken}  | Key: {Key} Usuario: {Usuario} ");
                        Success = false;
                        TemRegistro = false;
                        Message = ex.Message;   

                    }

                }



            }
            catch (Exception ex)
            {
                LogProcesso.AdicionarLog("Erro Geral", " Erro Gernal na Execução ");

               TemRegistro = false;
                Success = false;
                Message = ex.Message;
            }

            finally
            {
                LogExec = LogProcesso;

                //// Exemplo de saída do log final para verificação
                //Console.WriteLine("Logs da execução:");
                //foreach (var logItem in LogProcesso.ItensLog)
                //{
                //    Console.WriteLine($"Id: {logItem.Id}, Processo: {logItem.Processo}, Descrição: {logItem.Descrição}");
                //}
                
            }
        }
    }
}



