using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using Consultas1;
using PostAtualizaStatus;
using Newtonsoft.Json;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PostDeletaReservaCT")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostDeletaReservaCT")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostDeletaReservaCT")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostDeletaReservaCT")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostDeletaReservaCT")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostDeletaReservaCT")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostDeletaReservaCT : IStepTask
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
                // Deserializa o JSON para a classe ClassJson
                classJson = JsonConvert.DeserializeObject<ClassJson>(Json);
                List<object> listObject = new List<object>();
                listObject.Clear();

                // Converte a data do formato ISO para o formato desejado
                DateTime dataStat;
                if (DateTime.TryParse(classJson.DATASTAT, out dataStat))
                {
                    // Formata a data no formato desejado
                    string formattedDataStat = dataStat.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    listObject.Add(classJson.Empresa);
                    listObject.Add(classJson.NUMERO);
                    listObject.Add(formattedDataStat);
                }
                else
                {
                    throw new ArgumentException("DataStat inválida ou não pôde ser convertida.");
                }

                // Classe Consultas
                Consultas consultas = new Consultas(Base, listObject);
                Result = $"Status do Delete: {(consultas.ExecDelete ? "Executado" : "Não Executado")} | Resultado: {consultas.Resultados}";
                listObject.Clear();

                Success = true;

            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }
    }
}