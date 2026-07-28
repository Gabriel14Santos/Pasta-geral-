using beew4y.BPA.Essential;
using Newtonsoft.Json;
using ClassAlvo;
using System;
using InserirFotoUpLoad;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PostInserirFoto")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostInserirFoto")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostInserirFoto")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostInserirFoto")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostInserirFoto")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostInserirFoto")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostInserirFoto : IStepTask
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
            try
            {
                var Dados = JsonConvert.DeserializeObject<Jsoninfo>(JsonDados);
                string formUrl = $"{Url}?numeroOS={Dados.NumeroOS}&descricao={Dados.Descricao}&sequencia={Dados.sequencia}&codigoEmpresa={Dados.codigoEmpresa}";

                var uploader = new ImageUploader
                {
                    Token = Token
                };

                string filePath = Dados.PathArquivo;

                var (success, message) = uploader.UploadImageAsync(filePath, formUrl).Result;

                Success = success;
                Message = message;
                TemRegistro = true; // Dependendo da lógica, ajuste conforme necessário

                if (success)
                {
                    Result = "Upload successful.";
                }
                else
                {
                    Result = "Upload failed.";
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = $"Erro: {ex.Message}";
                TemRegistro = false;
                Result = null;
            }
        }
    }
}