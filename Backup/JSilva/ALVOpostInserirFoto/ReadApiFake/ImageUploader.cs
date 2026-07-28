using System;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;

namespace InserirFotoUpLoad
{
    public class ImageUploader
    {
        public string Token { get; set; }

        public async Task<(bool success, string message)> UploadImageAsync(string filePath, string url)
        {
            if (!File.Exists(filePath))
            {
                return (false, $"Arquivo não encontrado: {filePath}");
            }

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    client.Timeout = TimeSpan.FromMinutes(5);

                    if (!string.IsNullOrEmpty(Token))
                    {
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);
                    }

                    using (var form = new MultipartFormDataContent())
                    {
                        using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                        {
                            var fileContent = new StreamContent(fileStream);
                            fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                            {
                                Name = "file",
                                FileName = Path.GetFileName(filePath)
                            };
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                            form.Add(fileContent);

                            var response = await client.PostAsync(url, form);
                            var content = await response.Content.ReadAsStringAsync();

                            if (response.IsSuccessStatusCode)
                            {
                                return (true, "Upload successful.");
                            }
                            else
                            {
                                return (false, $"Erro na resposta do servidor: {content}");
                            }
                        }
                    }
                }
            }
            catch (HttpRequestException httpEx)
            {
                return (false, $"Erro HTTP: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Erro geral: {ex.Message}");
            }
        }
    }
}