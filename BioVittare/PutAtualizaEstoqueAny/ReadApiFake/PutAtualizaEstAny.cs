using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PutAtualizaEstoqueSite;
using PutAtualizaEstoqueSite2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
    [Description(Idiom.English, "Updating api PutAtualizaEstoqueAny")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Atualizando api PutAtualizaEstoqueAny")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Atualizando api PutAtualizaEstoqueAny")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api Any PutAtualizaEstoque")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api Any PutAtualizaEstoque")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api Any PutAtualizaEstoque")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PutAtualizaEstAny : IStepTask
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
        [Order(2)]
        [beew4y.BPA.Essential.Required]
        // Obrigatório em tela ou não...
        public string Url { get; set; }

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [Order(3)]
        public string Token { get; set; }

        [Input(PropertyType.String, "Banco")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Banco")]
        [Translate(Idiom.Portuguese, "Banco")]
        [Translate(Idiom.Spanish, "Banco")]
        [Order(5)]
        public string Banco { get; set; }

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

        [Output(PropertyType.Boolean, "ReturnCode")]
        [Translate(Idiom.English, "ReturnCode")]
        [Translate(Idiom.Portuguese, "CodRetorno")]
        [Translate(Idiom.Spanish, "CodRetorno")]
        public object ReturnCode { get; set; }


        [Output(PropertyType.String, "WrongMessage")]
        [Translate(Idiom.English, "WrongMessage")]
        [Translate(Idiom.Portuguese, "MensagemErro")]
        [Translate(Idiom.Spanish, "MensagemErro")]
        public string WrongMessage { get; set; } = string.Empty;


        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;
        #endregion

        public void Execute(dynamic bo)
        {
            Conexao conexao = new Conexao(Banco);
            SqlCommand cmd = new SqlCommand();
            string retorno;
            //ExecuteProcedure executeprocedure = new ExecuteProcedure();

            ClassJson classjson = new ClassJson();
            ClassMadeira classmadeira = new ClassMadeira();

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };
            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("gumgaToken", Token);
                    string Json = "";
                    cmd.Connection = conexao.conectar();
                    //Original
                    cmd.CommandText = "Select A.ProdCodSite, A.ProdCodSKU, A.Quantidade, B.USERAnyMarketID from USER_SALDO_ATUAL A"
                       + " INNER JOIN  U_PRODUTO b on a.ProdCodEstr = b.ProdCodEstr "
                       + " where a.enviar = 1 and b.USERAnyMarketID is not null and prodcodsku = '171001'";
                    SqlDataReader retorno2 = cmd.ExecuteReader();


                    //classjson.Body = new List<Body>();
                    List<ClassAny> itens = new List<ClassAny>();

                    while (retorno2.Read())
                    {
                        ClassAny item = new ClassAny();
                        item.id = (retorno2["USERAnyMarketID"].ToString());
                        item.partnerId = (retorno2["ProdCodSKU"].ToString());
                        item.quantity = float.Parse(retorno2["Quantidade"].ToString());
                        item.cost = 1;
                        itens.Add(item);
                    }

                    Json = JsonConvert.SerializeObject(itens, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });
                    retorno = Json;
                    conexao.desconectar();
                    //Executa a procedure para Preparar os processos

                    var newLists = ChunkList(itens, 1); // { {1, 2, 3}, {4, 5} }


                    foreach (var list in newLists)
                    {
                        List<ClassAny> listaUpdate = new List<ClassAny>();

                        listaUpdate = list;

                        Json = JsonConvert.SerializeObject(listaUpdate, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        });

                        var stringContent = new StringContent(Json, Encoding.UTF8, "application/json");
                        var result = client.PutAsync(Dominio + Url, stringContent).Result;
                        ReturnCode = result.StatusCode;
                        var content = result.Content.ReadAsStringAsync().Result;
                        dynamic obj = JsonConvert.DeserializeObject(content);
                        var retornoteste = result.IsSuccessStatusCode;
                        if (obj != null)
                        {
                            Result = obj.access_token;
                        }

                        if (result.IsSuccessStatusCode)
                        {
                            TemRegistro = true;
                        }
                        else
                        {
                            TemRegistro = false;
                            dynamic teste2 = JsonConvert.DeserializeObject(content);
                            WrongMessage = teste2.message;
                        }

                    }

                }
                static List<List<T>> ChunkList<T>(IEnumerable<T> data, int size)
                {
                    return data
                        .Select((x, i) => new { Index = i, Value = x })
                        .GroupBy(x => x.Index / size)
                        .Select(x => x.Select(v => v.Value).ToList())
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                Success = false;
                WrongMessage = ex.Message;
            }
        }
    }
}
