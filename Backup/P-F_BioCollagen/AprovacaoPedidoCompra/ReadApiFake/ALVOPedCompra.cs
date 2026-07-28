using ALVOPedCompra2;
using beew4y.BPA.Essential;
using Microsoft.VisualBasic.FileIO;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Collections;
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
    [Description(Idiom.English, "Inserting api ALVO PedCompra")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PedCompra")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PedCompra")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PedCompra")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PedCompra")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PedCompra")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ALVOPedCompra : IStepTask
    {
        [Input(PropertyType.String, "Base")]
        [Options("P&F_ERP", "P&F_ERP", "P&F_ERP", "P&F_ERP")]
        [Options("P&F_ERP_Teste", "P&F_ERP_Teste", "P&F_ERP_Teste", "P&F_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }

        [Input(PropertyType.String, "JsonAdicionais")]
        [Translate(Idiom.English, "JsonAdicionais")]
        [Translate(Idiom.Portuguese, "JsonAdicionais")]
        [Translate(Idiom.Spanish, "JsonAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string JsonAdicionais { get; set; }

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


        [Output(PropertyType.Boolean, "TipoMensagem")]
        [Translate(Idiom.English, "TipoMensagem")]
        [Translate(Idiom.Portuguese, "TipoMensagem")]
        [Translate(Idiom.Spanish, "TipoMensagem")]
        public string TipoMensagem { get; set; } = string.Empty;
        #endregion

        public void Execute(dynamic bo)
        {
            var classinfAdicionais = new ClassInfAdicionais();
            var retornaDados = new RetornoDados();
            int registrosafetados = 0;

            try
            {
                classinfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonAdicionais);

                List<object> listObject = new List<object>();

                listObject.Clear();


                // classinfAdicionais.TIPOENVIO
                // Formas de texto para tipo de Envio:
                // a. INICIO - Inicio do Pedido
                // b. APROVACAO - Aprovação do Pedido
                // b. REPROVACAO - Reprovação do Pedido

                if (classinfAdicionais.TIPOENVIO == "INICIO")
                {
                    // Atualiza os pedidos para Agrupado
                    listObject.Clear();
                    listObject.Add(classinfAdicionais.EMPRESA);
                    listObject.Add(classinfAdicionais.PEDIDO);
                    Consultas consultas = new Consultas(Base, "1_Inicio", listObject);
                    registrosafetados = (int)listObject[0];
                    listObject.Clear();

                    if (registrosafetados > 0)
                    {
                        Success = true;
                    }
                    else
                    {
                        Success = false;
                        Message = "Início do Processo - Não foi possível atualizar o pedido de Compra " + classinfAdicionais.PEDIDO;
                    }
                    listObject.Clear();
                    listObject.Add(classinfAdicionais.USUCOD);
                    consultas = new Consultas(Base, "2_Inicio", listObject);

                    retornaDados.Comprador = (string)listObject[0];
                    retornaDados.Usuario = (string)listObject[1];
                    retornaDados.Email = (string)listObject[2];

                    listObject.Clear();
                    listObject.Add(classinfAdicionais.EMPRESA);
                    listObject.Add(classinfAdicionais.PEDIDO);
                    consultas = new Consultas(Base, "3_Inicio", listObject);

                    retornaDados.Classes = new List<Classes>();
                    foreach(var item in listObject)
                    {
                        dynamic dynamicItem = item;
                        List<Classes> classes = new List<Classes>();
                        Classes classe = new Classes();
                        classe.ClasDescricao = dynamicItem[0];
                        classe.Valor = float.Parse(dynamicItem[1].ToString());
                        retornaDados.Classes.Add(classe);
                    }
                    listObject.Clear();
                    listObject.Add(classinfAdicionais.EMPRESA);
                    listObject.Add(classinfAdicionais.PEDIDO);
                    consultas = new Consultas(Base, "4_Inicio", listObject);

                    retornaDados.Rateios = new List<Rateios>();
                    foreach (var item in listObject)
                    {
                        dynamic dynamicItem = item;
                        List<Rateios> rateios = new List<Rateios>();
                        Rateios rateio = new Rateios();
                        rateio.CentroDescricao = dynamicItem[0];
                        rateio.Valor = float.Parse(dynamicItem[1].ToString());
                        retornaDados.Rateios.Add(rateio);
                    }

                    listObject.Clear();
                    listObject.Add(classinfAdicionais.EMPRESA);
                    listObject.Add(classinfAdicionais.PEDIDO);
                    consultas = new Consultas(Base, "5_Inicio", listObject);

                    retornaDados.Itens = new List<Itens>();
                    foreach (var item in listObject)
                    {
                        dynamic dynamicItem = item;
                        List<Itens> itens = new List<Itens>();
                        Itens item1 = new Itens();
                        item1.Codigo = dynamicItem[0];
                        item1.Grupo = dynamicItem[1];
                        retornaDados.Itens.Add(item1);
                    }
                    listObject.Clear();

                    Result = retornaDados;
                }
                if (classinfAdicionais.TIPOENVIO == "APROVACAO" || classinfAdicionais.TIPOENVIO == "REPROVACAO")
                {
                    // Atualiza os pedidos para Agrupado
                    listObject.Clear();
                    listObject.Add(classinfAdicionais.EMPRESA);
                    listObject.Add(classinfAdicionais.PEDIDO);
                    listObject.Add(classinfAdicionais.SEQAPROVACAO);
                    listObject.Add(classinfAdicionais.APROVADOR);
                    listObject.Add(classinfAdicionais.PROXIMOAPROVADOR);
                    listObject.Add(classinfAdicionais.TIPOENVIO);
                    listObject.Add(classinfAdicionais.MOTIVO);
                    Consultas consultas = new Consultas(Base, "3_Aprova_Reprova", listObject);
                    string sucesso = (string)listObject[0];
                    string mensagem = (string)listObject[1];
                    listObject.Clear();

                    if (registrosafetados > 0)
                    {
                        Success = true;
                    }
                    else
                    {
                        Success = false;
                        Message = "Início do Processo - Não foi possível atualizar o pedido de Compra " + classinfAdicionais.PEDIDO;
                    }
                }

                DateTime dataHoje = DateTime.Now;
                string ano = DateTime.Now.ToString("yyyy");
                string mes = DateTime.Now.ToString("MM");
                string dataIni = ano + "-" + mes + "-01";

            }
            catch (Exception ex)
            {
                TipoMensagem = "Apresentou Exceção no Processo de agrupar os Pedidos!";
                Success = false;
                Message = ex.Message;
            }
        }
    }
}
