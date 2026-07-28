using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ResizeImage")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ResizeImage")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ResizeImage")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO ResizeImage")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO ResizeImage")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO ResizeImage")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ResizeImage : IStepTask
    {
        [Input(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Json { get; set; }

        [Input(PropertyType.String, "Tarefa")]
        [Options("Resize", "Resize", "Resize", "Resize")]
        [Options("saveFile", "saveFile", "saveFile", "saveFile")]
        [Options("ResizesaveFile", "ResizesaveFile", "ResizesaveFile", "ResizesaveFile")]
        [Translate(Idiom.English, "Tarefa")]
        [Translate(Idiom.Portuguese, "Tarefa")]
        [Translate(Idiom.Spanish, "Tarefa")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Tarefa { get; set; }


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

        [Output(PropertyType.String, "Imagem")]
        [Translate(Idiom.English, "Imagem")]
        [Translate(Idiom.Portuguese, "Imagem")]
        [Translate(Idiom.Spanish, "Imagem")]
        public object Imagem { get; set; }

        [Output(PropertyType.String, "Arquivo")]
        [Translate(Idiom.English, "Arquivo")]
        [Translate(Idiom.Portuguese, "Arquivo")]
        [Translate(Idiom.Spanish, "Arquivo")]
        public object Arquivo { get; set; }

        #endregion

        public void Execute(dynamic bo)
        {
            var classAlvo = new ClassAlvo();

            try
            {
                classAlvo = JsonConvert.DeserializeObject<ClassAlvo>(Json);

                string base64Image = classAlvo.foto;

                // Extrair os dados da string Base64
                var baseImagem = base64Image.Split(',')[0];
                var base64Data = base64Image.Split(',')[1];
                var bytes = Convert.FromBase64String(base64Data);


                // Decodificar a string base64 para uma matriz de bytes
                byte[] imageBytes = Convert.FromBase64String(base64Data);

                if (Tarefa == "Resize")
                {
                    // Criar uma instância SKBitmap a partir da matriz de bytes
                    using (var stream = new SKMemoryStream(imageBytes))
                    {
                        using (var originalBitmap = SKBitmap.Decode(stream))
                        {
                            // Redimensionar a imagem (por exemplo, reduzir para metade do tamanho)
                            int newWidth = originalBitmap.Width / 10;
                            int newHeight = originalBitmap.Height / 10;

                            using (var resizedBitmap = originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), SKBitmapResizeMethod.Lanczos3))
                            {
                                // Converter a imagem redimensionada de volta para base64
                                byte[] resizedImageBytes;
                                using (var resizedStream = new SKDynamicMemoryWStream())
                                {
                                    resizedBitmap.Encode(resizedStream, SKEncodedImageFormat.Png, 100); // Use o formato desejado
                                    var skData = resizedStream.DetachAsData();
                                    resizedImageBytes = skData.ToArray();
                                }
                                string resizedBase64 = baseImagem + "," + Convert.ToBase64String(resizedImageBytes);
                                classAlvo.foto = resizedBase64;
                                Imagem = resizedBase64;
                            }
                        }
                    }
                    TemRegistro = true;
                    Success = true;
                }
                else if (Tarefa == "saveFile")
                {
                    // Especifique o caminho onde você deseja salvar a imagem
                    //string imagePath = classAlvo.path+"foto_"+classAlvo.terreno+"_"+classAlvo.sequencia+".jpg";
                    string imagePath = classAlvo.path + classAlvo.inicioArquivo + "_" + classAlvo.terreno + "_" + classAlvo.sequencia +"." +  classAlvo.extensao;
                    try
                    {
                        // Salvar os bytes da imagem em um arquivo na pasta do servidor
                        File.WriteAllBytes(imagePath, imageBytes);

                        Arquivo =  imagePath;
                        TemRegistro = true;
                        Success = true;
                    }
                    catch (Exception ex)
                    {
                        TemRegistro = false;
                        Success = false;
                        Message = ex.Message;
                    }
                }
                else if (Tarefa == "ResizesaveFile")
                {
                    // Criar uma instância SKBitmap a partir da matriz de bytes
                    using (var stream = new SKMemoryStream(imageBytes))
                    {
                        using (var originalBitmap = SKBitmap.Decode(stream))
                        {
                            int maxWidth = 1200;
                            int maxHeight = 800;

                            // Determinar as novas dimensões mantendo a proporção
                            int newWidth = originalBitmap.Width;
                            int newHeight = originalBitmap.Height;

                            if (originalBitmap.Width > maxWidth || originalBitmap.Height > maxHeight)
                            {
                                float ratioX = (float)maxWidth / originalBitmap.Width;
                                float ratioY = (float)maxHeight / originalBitmap.Height;
                                float ratio = Math.Min(ratioX, ratioY);

                                newWidth = (int)(originalBitmap.Width * ratio);
                                newHeight = (int)(originalBitmap.Height * ratio);
                            }

                            using (var resizedBitmap = originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), SKBitmapResizeMethod.Lanczos3))
                            {
                                byte[] resizedImageBytes;
                                int quality = 100; // Começa com qualidade máxima
                                long imageSize;
                                string resizedBase64;

                                do
                                {
                                    using (var resizedStream = new SKDynamicMemoryWStream())
                                    {
                                        // Codificar a imagem redimensionada em formato PNG com a qualidade definida
                                        resizedBitmap.Encode(resizedStream, SKEncodedImageFormat.Jpeg, quality);
                                        var skData = resizedStream.DetachAsData();
                                        resizedImageBytes = skData.ToArray();
                                        imageSize = resizedImageBytes.Length;
                                    }

                                    // Converter para Base64 e calcular o tamanho
                                    resizedBase64 = baseImagem + "," + Convert.ToBase64String(resizedImageBytes);

                                    if (imageSize <= 120 * 1024) // Verifica se o tamanho está abaixo de 120KB
                                        break;

                                    quality -= 10; // Reduz a qualidade em 10% a cada iteração
                                } while (quality > 0);

                                classAlvo.foto = resizedBase64;
                                Imagem = resizedBase64;

                                // Especifique o caminho onde você deseja salvar a imagem
                                string imagePath = classAlvo.path + classAlvo.inicioArquivo + "_" + classAlvo.terreno + "_" + classAlvo.sequencia + "." + classAlvo.extensao;
                                try
                                {
                                    // Salvar os bytes da imagem redimensionada em um arquivo na pasta do servidor
                                    File.WriteAllBytes(imagePath, resizedImageBytes);

                                    Arquivo = imagePath;
                                    TemRegistro = true;
                                    Success = true;
                                }
                                catch (Exception ex)
                                {
                                    TemRegistro = false;
                                    Success = false;
                                    Message = ex.Message;
                                }
                            }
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