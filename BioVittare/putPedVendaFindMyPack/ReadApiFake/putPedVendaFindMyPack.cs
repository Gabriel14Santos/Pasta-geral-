//using ALVOgetPedVendaFilter2;
using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using ConexaoBC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.ComponentModel;
using GetProdMagenta;
using System.ComponentModel.Design;
using System.Text.RegularExpressions;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [@Description(Idiom.English, "Inserting api FindMyPack postPedVenda")] //Objetivo do plugin em ingles
    [@Description(Idiom.Portuguese, "Inserindo api FindMyPack postPedVenda")] //Objetivo do plugin em portugues
    [@Description(Idiom.Spanish, "Inserirndo api FindMyPack postPedVenda")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api FindMyPack postPedVenda")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api FindMyPack postPedVenda")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api FindMyPack postPedVenda")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class putPedVendaFindMyPack : IStepTask
    {
        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]

        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        // Obrigatório em tela ou não...
        [beew4y.BPA.Essential.Order(1)]
        public string Url { get; set; }

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Token { get; set; }

        [Input(PropertyType.String, "Key")]
        [Translate(Idiom.English, "Key")]
        [Translate(Idiom.Portuguese, "Key")]
        [Translate(Idiom.Spanish, "Key")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Key { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public string Base { get; set; }



        [Input(PropertyType.String, "JsonInfAdicionais")]
        [Translate(Idiom.English, "JsonInfAdicionais")]
        [Translate(Idiom.Portuguese, "JsonInfAdicionais")]
        [Translate(Idiom.Spanish, "JsonInfAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(5)]
        public string JsonInfAdicionais { get; set; }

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
            var classPedSite = new ClassPedSite();
            var classInfAdicionais = new ClassInfAdicionais();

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
                        client.DefaultRequestHeaders.Add("token", Token);
                    client.DefaultRequestHeaders.Add("key", Key);

                    dynamic JsonDeserializado = JsonConvert.DeserializeObject<dynamic>(JsonInfAdicionais);

                    var json = JsonInfAdicionais;

                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                    var result = client.PostAsync(Dominio + Url, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;

                    if (result.IsSuccessStatusCode)
                    {
                        TemRegistro = true;
                        Success = true;
                        dynamic retornoCOD = JsonConvert.DeserializeObject(content);
                        string retornoFindMyPack = retornoCOD.ob_id;
                        Result = result;

                        Conexao conexao = new Conexao(Base);
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText = @$" UPDATE U_NOTA_FISCAL
                        SET USERCodFindMyPack = @CodFindMyPack
                        FROM U_NOTA_FISCAL A
                        INNER JOIN NOTA_FISCAL T3 ON A.EMPCOD = T3.EMPCOD AND A.CTRLDFMODFORM = T3.CTRLDFMODFORM AND A.CTRLDFSERIE = T3.CTRLDFSERIE AND A.NFNUM = T3.NFNUM
                        LEFT JOIN NOTA_FISCAL_ELETRONICA_TRANS T4 ON T4.EmpCod = T3.EmpCod AND T4.CtrlDFModForm = T3.CtrlDFModForm AND T4.CtrlDFSerie = T3.CtrlDFSerie AND T4.NFNum = T3.NFNum AND T4.NFETransCodStatRet = 100 
                        LEFT JOIN nfe_trans_arq_xml T5 ON T4.EmpCod = T5.EmpCod AND T4.CtrlDFModForm = T5.CtrlDFModForm AND T4.CtrlDFSerie = T5.CtrlDFSerie AND T4.NFNum = T5.NFNum 
                        WHERE A.NFNUM = @NOTA AND A.CTRLDFSERIE = @SERIE and ISNULL(A.USERCodFindMyPack,'') = '' AND
                        ((LEFT(@CHAVE,5) = '99999' AND T3.CtrlDFModForm = 'REC')
                        OR
                        (LEFT(@CHAVE,5) <> '99999' AND T3.CtrlDFModForm = 'NF-E' AND T4.NFETransChvAcesso = @CHAVE)) ";
                        cmd.Parameters.Add("@CodFindMyPack", SqlDbType.VarChar);
                        cmd.Parameters["@CodFindMyPack"].Value = retornoFindMyPack;
                        cmd.Parameters.Add("@NOTA", SqlDbType.VarChar);
                        cmd.Parameters["@NOTA"].Value = JsonDeserializado.ob_notafiscal_numero.Value;
                        cmd.Parameters.Add("@SERIE", SqlDbType.VarChar);
                        cmd.Parameters["@SERIE"].Value = JsonDeserializado.ob_notafiscal_serie.Value;
                        cmd.Parameters.Add("@CHAVE", SqlDbType.VarChar);
                        cmd.Parameters["@CHAVE"].Value = JsonDeserializado.ob_notafiscal_id.Value;

                        int statusCode = (int)result.StatusCode;
                        string mensagemErro = $@"Erro na inclusão da Entidade - Erro {Message} Cod {statusCode}";

                        try
                        {
                            // Executar a stored procedure
                            SqlDataReader retorno = cmd.ExecuteReader();
                            conexao.desconectar();
                        }
                        catch (Exception ex)
                        {
                            // Tratar erro caso a execução falhe
                            Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                 Dados :
                                 Pedido Magento : {classInfAdicionais.CODIGO_GERAL}
                                 Mensagem: { mensagemErro}
                                 Origiem : Entidade
                                 Tipo : INSERE";
                        }
                    }
                    else
                    {

                        TemRegistro = false;
                        Success = false;
                        dynamic testex = JsonConvert.DeserializeObject(content);

                        Message = testex.FriendlyInnerExceptionMessage;

                        if (Message == null)
                        {
                            Message = testex.message;

                        }
                        int statusCode = (int)result.StatusCode;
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



