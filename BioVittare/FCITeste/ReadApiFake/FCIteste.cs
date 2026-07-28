using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using Consultas1;
using PostAtualizaStatus;
using Newtonsoft.Json;
using PostPedVenda2;
using System.Data.SqlClient;
using System.Data;

using System.IO;
using System.Linq;
using System.Text;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO FCITeste")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO FCITeste")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO FCITeste")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO FCITeste")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO FCITeste")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO FCITeste")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class FCIteste : IStepTask
    {

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Base { get; set; }

        [Input(PropertyType.String, "DateExecucao")]
        [Translate(Idiom.English, "DateExecucao")]
        [Translate(Idiom.Portuguese, "DateExecucao")]
        [Translate(Idiom.Spanish, "DateExecucao")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string DateExecucao { get; set; }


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


        [Output(PropertyType.Object, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Result")]
        [Translate(Idiom.Spanish, "Result")]
        public object Result { get; set; }


        [Output(PropertyType.Boolean, "HaItens")]
        [Translate(Idiom.English, "HaItens")]
        [Translate(Idiom.Portuguese, "HaItens")]
        [Translate(Idiom.Spanish, "HaItens")]
        public bool HaItens { get; set; } = true;

        #endregion
        public void Execute(dynamic bo)
        {
            try
            {
                var processador = new Consultas1.Consultas();

                processador.BasePath = @"C:\FluxoFCI";

                if (string.IsNullOrEmpty(processador.BasePath))
                    throw new Exception("BasePath não foi informado.");

                processador.Executar();

                Success = true;
                Message = "Processo executado com sucesso.";
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }
    }
}