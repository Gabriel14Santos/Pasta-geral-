using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using Consultas1;
using PostAtualizaStatus;
using Newtonsoft.Json;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PostRetornaDescricaoOrcamento")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostRetornaDescricaoOrcamento")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostRetornaDescricaoOrcamento")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostRetornaDescricaoOrcamento")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostRetornaDescricaoOrcamento")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostRetornaDescricaoOrcamento")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostRetornaDescricaoOrcamento : IStepTask
    {
        [Input(PropertyType.String, "Base")]
        [Options("J_Silva", "J_Silva", "J_Silva", "J_Silva")]
        [Options("J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }

        [Input(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Json { get; set; }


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

        #endregion
        [Output(PropertyType.String, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Result")]
        [Translate(Idiom.Spanish, "Result")]
        public string Result { get; set; } = string.Empty;

        public void Execute(dynamic bo)
        {

            var classJson = new ClassJson();

            try

            {         


                classJson = JsonConvert.DeserializeObject<ClassJson>(Json);
                List<object> listObject = new List<object>();
                listObject.Clear();

                //Classe Consultas 
                listObject.Add(classJson.Empresa);
                listObject.Add(classJson.Numero);

                Consultas consultas = new Consultas(Base, listObject);
                Result = consultas.Resultados;

                listObject.Clear();

                if (Result != "false")
                {
                    Success = true;

                }
                else 
                {
                    Success = false;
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