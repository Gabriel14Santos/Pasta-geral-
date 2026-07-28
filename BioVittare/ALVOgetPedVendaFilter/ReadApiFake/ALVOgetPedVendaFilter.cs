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
    [Description(Idiom.English, "Reading api ALVO PedVendaFilter")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendoapi ALVO PedVendaFilter")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api ALVO PedVendaFilter")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api ALVO PedVendaFilter")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api ALVO PedVendaFilter")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api ALVO PedVendaFilter")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ALVOgetPedVendaFilter : IStepTask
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

        [Input(PropertyType.String, "Filtro2")]
        [Translate(Idiom.English, "Filtro2")]
        [Translate(Idiom.Portuguese, "Filtro2")]
        [Translate(Idiom.Spanish, "Filtro2")]
        public string Filtro2 { get; set; }

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        public string Token { get; set; }

        [Input(PropertyType.String, "Projeto")]
        [Translate(Idiom.English, "Projeto")]
        [Translate(Idiom.Portuguese, "Projeto")]
        [Translate(Idiom.Spanish, "Projeto")]
        // Obrigatório em tela ou não...
        public string Projeto { get; set; }

        //[Input(PropertyType.String, "Base")]
        //[Options("Marcato", "Marcato", "Marcato", "Marcato")]
        //[Options("Marcato_Teste", "Marcato_Teste", "Marcato_Teste", "Marcato_Teste")]
        //[Options("VM", "VM", "VM", "VM")]
        //[Options("VM_Teste", "VM_Teste", "VM_Teste", "VM_Teste")]

        //[Translate(Idiom.English, "Base")]
        //[Translate(Idiom.Portuguese, "Base")]
        //[Translate(Idiom.Spanish, "Base")]
        //[beew4y.BPA.Essential.Required]
        //public string Base { get; set; }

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
            DateTime dataConvertida = DateTime.Parse("2025-10-08 13:33:36");
            dataConvertida = dataConvertida.AddHours(3);

            string datafilter1 = dataConvertida.ToString("yyyy/MM/dd HH:mm:ss");


            var httpClientHandler = new HttpClientHandler();
            //var filtro = "filter[1][attribute]=" + classInfAdicionais.filtro1 + "&filter[1][gt]=" + datafilter1 + "&filter[2][attribute]=" + classInfAdicionais.filtro2 + "&filter[2][eq]=" + classInfAdicionais.filtro2Inf + "&order=updated_at&dir=asc";
            var filtro = "[1][attribute]=updated_at&filter[1][gt]=" + datafilter1 + "&filter[2][attribute]=" + "status" + "&filter[2][eq]=processing&order=updated_at&dir=asc";

            //            var URLTeste = "https://biovittare2.cammino.digital/rest/V1/" + "/orders?searchCriteria" + filtro;
            var URLTeste = "https://biovittare2.cammino.digital//rest/V1/orders?searchCriteria[filterGroups][0][filters][0][field]=updated_at&searchCriteria[filterGroups][0][filters][0][conditionType]=gteq&order=updated_at&searchCriteria[filterGroups][2][filters][0][field]=total_paid&searchCriteria[filterGroups][2][filters][0][value]=0&searchCriteria[filterGroups][2][filters][0][conditionType]=gt&dir=asc&searchCriteria[filterGroups][0][filters][0][value]=2025-10-08%2017%3A00'";
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>

            {
                return true;
            };

            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);


                    var result = client.GetAsync(URLTeste).Result;
                    var retornoteste = result.StatusCode;
                    var content = result.Content.ReadAsStringAsync().Result;

                    Result = new ExpandoObject();
                       Result = JsonConvert.DeserializeObject<ExpandoObject>(content);
                    //Result = JsonConvert.DeserializeObject<List<ExpandoObject>>(content);
                    Message = NumPedido;

                    string str = JsonConvert.SerializeObject(Result);
                    // Console.WriteLine("Aqui >>>>>>>> " + str);
                    dynamic obj = JsonConvert.DeserializeObject(str);

                    var qtd = obj.Count;

                    if (Result != null)
                    {
                        if (Result != null && qtd > 0)
                        {
                            TemRegistro = true;
                        }
                        else
                        {
                            //if (Url.Contains("Cep/"))
                            //{
                            //    Conexao conexao = new Conexao(Base);
                            //    SqlCommand cmd = new SqlCommand();
                            //    cmd.Connection = conexao.conectar();
                            //    cmd.CommandText = "insert user_controle_beeway (PedVendaNum, Origem, Processo, DataEntrada, DataLiberada, Observacao)"
                            //            + " select @Projeto, @Origem, @Processo, getdate(), dateadd(MINUTE, 60, GETDATE(),'')";
                            //    cmd.Parameters.Add("@Projeto", SqlDbType.VarChar);
                            //    cmd.Parameters["@Projeto"].Value = Projeto;
                            //    cmd.Parameters.Add("@Origem", SqlDbType.VarChar);
                            //    cmd.Parameters["@Origem"].Value = "3CAD";
                            //    cmd.Parameters.Add("@Processo", SqlDbType.VarChar);
                            //    cmd.Parameters["@Processo"].Value = "Busca Projeto";
                            //    SqlDataReader retorno = cmd.ExecuteReader();
                            //    conexao.desconectar();
                            //}
                            Message = "Não possui Pedido com as Opções selecionadas";
                            TemRegistro = false;
                        }

                    }
                    else
                    {
                        TemRegistro = false;
                        Message = "Não possui Pedido com as Opções selecionadas";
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
