using beew4y.BPA.Essential;
using Newtonsoft.Json;
using AlterOS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using PostPedVenda2;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PostEtapaEncerraOs")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostEtapaEncerraOs")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostEtapaEncerraOs")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostEtapaEncerraOs")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostEtapaEncerraOs")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostEtapaEncerraOs")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostEtapaEncerraOs : IStepTask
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

        [Input(PropertyType.String, "Processo")]
        [Options("Etapa", "Etapa", "Etapa", "Etapa")]
        [Options("Encerramento ", "Encerramento", "Encerramento", "Encerramento")]
        [Translate(Idiom.English, "Processo")]
        [Translate(Idiom.Portuguese, "Processo")]
        [Translate(Idiom.Spanish, "Processo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Processo { get; set; }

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

                    var Dados = JsonConvert.DeserializeObject<Jsoninfo>(JsonDados);
                    ClassAlvo classAlvo = new ClassAlvo();

                    classAlvo.EtapaOrdServChildList = new List<LiEtapaOrdServChildList>();
                    var etapa = new LiEtapaOrdServChildList
                    {
                        CodigoEmpresaFilial = Dados.EmpCod,
                        NumeroOrdServ = Dados.Numero,
                        CodigoUsuario = Dados.CodigoUsuario,
                        CodigoTipoEtapa = Dados.CodigoTipoEtapa,
                        CodigoTipoEtapaProxima = Dados.CodigoTipoEtapaProxima,
                        DataHoraInicial = Dados.DataHoraInicial,
                        DataHoraFim = Dados.DataHoraFim,
                        Tempo = Dados.DataHoraFim,
                        CodigoLocArmaz = Dados.CodigoLocArmaz
                    };
                    classAlvo.EtapaOrdServChildList.Add(etapa);

                    classAlvo.CodigoEmpresaFilial = Dados.EmpCod;
                    classAlvo.Numero = Dados.Numero;
                    classAlvo.CodigoEntidade = Dados.CodigoEntidade;
                    classAlvo.CodigoFuncionario = Dados.CodigoFuncionario;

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
                    string RetornoUpdate = "";
                    if (Processo == "Encerramento")
                    {
                        Conexao conexao = new Conexao(Base);
                        SqlCommand cmd = new SqlCommand();

                        cmd.Connection = conexao.conectar();
                        cmd.CommandText = "update ORD_SERV "
                            + "set OrdServDataEncer = @DataEncerramento"
                        + " where OrdServNum = @OrdNum"
                        + " And EmpCod = @EmpCod";
                        cmd.Parameters.Add("@DataEncerramento", SqlDbType.VarChar);
                        cmd.Parameters["@DataEncerramento"].Value = Dados.DataHoraFim;
                        cmd.Parameters.Add("@OrdNum", SqlDbType.VarChar);
                        cmd.Parameters["@OrdNum"].Value = Dados.Numero;
                        cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                        cmd.Parameters["@EmpCod"].Value = Dados.EmpCod;
                        SqlDataReader retorno = cmd.ExecuteReader();

                        RetornoUpdate = retorno.ToString();
                        conexao.desconectar();
                    }
                    if (Message != null)
                    {
                        Message = testex.Message;
                        if (Processo == "Encerramento")
                        {
                            Message = Message + RetornoUpdate;
                        }
                    }
                    else
                    {
                        Success = true;
                        TemRegistro = false;
                        if (Processo == "Encerramento")
                        {
                            Message = RetornoUpdate;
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