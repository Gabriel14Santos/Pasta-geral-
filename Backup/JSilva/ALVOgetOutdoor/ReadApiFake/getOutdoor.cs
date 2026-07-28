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

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO getOutdoor")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO getOutdoor")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO getOutdoor")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO getOutdoor")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO getOutdoor")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO getOutdoor")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class getOutdoor : IStepTask
    {
        [Input(PropertyType.String, "Base")]
        [Options("J_SILVA", "J_SILVA", "J_SILVA", "J_SILVA")]
        [Options("J_SILVA_TESTE", "J_SILVA_TESTE", "J_SILVA_TESTE", "J_SILVA_TESTE")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(5)]
        public string Base { get; set; }

        #region Outputs

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = true;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;

        [Output(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        public object Json { get; set; }

        #endregion

        public void Execute(dynamic bo)
        {
            try
            {
                ClassAlvo classAlvo = new ClassAlvo();
                List<Itens> itens = new List<Itens>();

                Conexao conexao = new Conexao(Base);
                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conexao.conectar();
                SqlCommand cmdexec = new SqlCommand("USER_OUTDOOR_UTILIZACAO", cmd.Connection);
                cmdexec.CommandType = CommandType.StoredProcedure;
                SqlDataReader retorno = cmdexec.ExecuteReader();
                bool validaRegistro = retorno.HasRows;
                while (retorno.Read())
                {
                    Itens item = new Itens();

                    item.CodEstruturado = retorno["PRODCODESTR"].ToString();
                    item.Descricao = retorno["PRODNOME"].ToString();
                    item.CodAlternativo = retorno["PRODCODALT"].ToString();
                    item.ProxInclusao = (Int32.Parse(retorno["PROX_INCLUSAO"].ToString())) == 0 ? false : true ;
                    item.Dt_Fim_Ult_Inc = DateTime.Parse(retorno["DT_FIM_ULT_INC"].ToString());
                    item.Dt_Ini_Prox_Inc =  DateTime.Parse(retorno["DT_INI_PROX_INC"].ToString());
                    itens.Add(item);
                    classAlvo.Itens = itens;
                }
                conexao.desconectar();

               if (!validaRegistro)
                {
                    TemRegistro = false;
                } else
                {
                    TemRegistro = true;
                    Json = classAlvo;
                    //JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                    //{
                    //    NullValueHandling = NullValueHandling.Ignore
                    //});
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