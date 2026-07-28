using System;
using RestSharp;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using ConexaoBC;
using System.Data.SqlClient;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using Newtonsoft.Json;
using PatchProduto;
using beew4y.BPA.Essential;
using System.Text.RegularExpressions;
using System.Web;
using System.Linq.Expressions;

namespace GetProdMagenta
{
    public class GetMagentaProd
    {
        public ResultadoProcessoProduto BuscarProdutoPorsku(string dominio, string urlBase, string consumerKey, string consumerSecret, string accessToken, string tokenSecret, string sku, string Base, string Token, string Dominio)
        {
            var resultado = new ResultadoProcessoProduto();

            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            try
            {


             
                    var filtro = $"filter[1][attribute]=sku&filter[1][in]={sku}";
                    var url = $"{dominio}{urlBase}{filtro}";

                    var client = new RestClient(url);
                    var request = new RestRequest(url, Method.Get);

                    // Gerar oauth_timestamp e oauth_nonce
                    string oauthTimestamp = GenerateTimestamp();
                    string oauthNonce = GenerateNonce();

                    // Gerar a assinatura OAuth
                    string oauthSignature = GenerateSignature(url, consumerKey, consumerSecret, accessToken, tokenSecret, oauthTimestamp, oauthNonce, "sku", sku);

                    string authorizationHeader =
                        $"OAuth oauth_consumer_key=\"{consumerKey}\", " +
                        $"oauth_token=\"{accessToken}\", " +
                        $"oauth_signature_method=\"HMAC-SHA1\", " +
                        $"oauth_timestamp=\"{oauthTimestamp}\", " +
                        $"oauth_nonce=\"{oauthNonce}\", " +
                        $"oauth_version=\"1.0\", " +
                        $"oauth_signature=\"{Uri.EscapeDataString(oauthSignature)}\"";

                    request.AddHeader("Authorization", authorizationHeader);

                    var responseGetMangento = client.Execute(request);

                    var productData = new Dictionary<string, ClassRecebProd>();

                    if (responseGetMangento.IsSuccessStatusCode)
                    {
                        try
                        {
                            productData = JsonConvert.DeserializeObject<Dictionary<string, ClassRecebProd>>(responseGetMangento.Content);

                        }
                        catch
                        {
                            resultado.Erro = true;
                            resultado.MensagemErro = $@"Lista do Magento retornou vazia , fasenod a busca com o Sku:{sku}";
                            return resultado;
                        }

                    }
                    else
                    {
                        int StatusCodMagento = (int)responseGetMangento.StatusCode;

                        resultado.Erro = true;
                        resultado.MensagemErro = $@"Erro no Get magento Cod de erro: {StatusCodMagento} ";
                        return resultado;
                    }

                    ClassRecebProd DadosProduto = new ClassRecebProd();

                    foreach (var item in productData)
                    {
                        // faz tratamenot completo dos dados do get Magento , transformando os valores HTMK ja em string para poder ser utlizado.

                        string codProduto = item.Key; // Chave (código do produto)
                        DadosProduto = item.Value; // Dados do produto

                        // Verifica e processa a descrição
                        if (!string.IsNullOrEmpty(DadosProduto.description))
                        {
                            DadosProduto.description = Regex.Replace(DadosProduto.description, "<.*?>", String.Empty); // Remove tags HTML
                            DadosProduto.description = HttpUtility.HtmlDecode(DadosProduto.description); // Decodifica os caracteres HTML
                        }

                        // Verifica e processa a short description
                        if (!string.IsNullOrEmpty(DadosProduto.short_description))
                        {
                            DadosProduto.short_description = Regex.Replace(DadosProduto.short_description, "<.*?>", String.Empty); // Remove tags HTML
                            DadosProduto.short_description = HttpUtility.HtmlDecode(DadosProduto.short_description); // Decodifica os caracteres HTML
                        }

                        // Verifica e processa a composição
                        if (!string.IsNullOrEmpty(DadosProduto.composition))
                        {
                            DadosProduto.composition = Regex.Replace(DadosProduto.composition, "<.*?>", String.Empty); // Remove tags HTML
                            DadosProduto.composition = HttpUtility.HtmlDecode(DadosProduto.composition); // Decodifica os caracteres HTML
                        }

                        // Verifica e processa as palavras-chave (meta keywords)
                        if (!string.IsNullOrEmpty(DadosProduto.meta_keyword))
                        {
                            DadosProduto.meta_keyword = Regex.Replace(DadosProduto.meta_keyword, "<.*?>", String.Empty); // Remove tags HTML
                            DadosProduto.meta_keyword = HttpUtility.HtmlDecode(DadosProduto.meta_keyword); // Decodifica os caracteres HTML
                        }

                        // Verifica e processa a referência
                        if (!string.IsNullOrEmpty(DadosProduto.reference))
                        {
                            DadosProduto.reference = Regex.Replace(DadosProduto.reference, "<.*?>", String.Empty); // Remove tags HTML
                            DadosProduto.reference = HttpUtility.HtmlDecode(DadosProduto.reference); // Decodifica os caracteres HTML
                        }

                        // Verifica e processa a descrição para o marketplace
                        if (!string.IsNullOrEmpty(DadosProduto.descricao_mkp))
                        {
                            DadosProduto.descricao_mkp = Regex.Replace(DadosProduto.descricao_mkp, "<.*?>", String.Empty); // Remove tags HTML
                            DadosProduto.descricao_mkp = HttpUtility.HtmlDecode(DadosProduto.descricao_mkp); // Decodifica os caracteres HTML
                        }

                        // Verifica e processa a descrição para o warnings
                        if (!string.IsNullOrEmpty(DadosProduto.warnings))
                        {
                            DadosProduto.warnings = Regex.Replace(DadosProduto.warnings, "<.*?>", String.Empty); // Remove tags HTML
                            DadosProduto.warnings = HttpUtility.HtmlDecode(DadosProduto.warnings); // Decodifica os caracteres HTML
                        }



                    }

                    if (responseGetMangento.IsSuccessful)
                    {

                        // inicia  tratamento de dados para gerar Copia do pedido


                        var httpClientHandler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
                        };

                        using (var alvo = new HttpClient(httpClientHandler))
                        {
                            alvo.Timeout = TimeSpan.FromMinutes(5);

                            // Adiciona o token, caso exista
                            if (!string.IsNullOrEmpty(Token))
                                alvo.DefaultRequestHeaders.Add("Riosoft-Token", Token);


                            // Definição de Grupos 
                            // Variável com o nível do item
                            string ProdNivelCadastro = string.Empty;
                            string ProdutoBaseCopia = string.Empty;

                            // Verifica o tipo do produto e define os valores correspondentes
                            switch (DadosProduto.tipo_produto)
                            {
                                case "471":
                                    ProdNivelCadastro = "001.001.002";
                                    ProdutoBaseCopia = "001.001.002.00019";
                                    break;
                                case "472":
                                    ProdNivelCadastro = "001.003.001";
                                    ProdutoBaseCopia = "001.003.001.01071";
                                    break;
                                case "473":
                                    ProdNivelCadastro = "001.003.002";
                                    ProdutoBaseCopia = "001.003.002.00198";
                                    break;
                                case "474":
                                    ProdNivelCadastro = "001.001.001";
                                    ProdutoBaseCopia = "001.001.001.00006";
                                    break;
                                default:
                                    resultado.Erro = true;
                                    resultado.MensagemErro = $@"Tipo de produto não reconhecido. Cod Tipo_Produto Magento {DadosProduto.tipo_produto} SKU do item {sku}";
                                    return resultado;

                            }


                            // Construção da URL para o GET
                            string UrlBuscaCod = $"Produto/GerarCodigoEstruturado?nivel={ProdNivelCadastro}";

                            // Executa o GET na URL
                            try
                            { // Inicio 

                                var result = alvo.GetAsync(Dominio + UrlBuscaCod).Result;

                                if (result.IsSuccessStatusCode)
                                {
                                    // Lê o conteúdo retornado
                                    var content = result.Content.ReadAsStringAsync().Result;

                                    string codigoEstruturado = content?.Trim('"') ?? string.Empty;

                                    if (!string.IsNullOrEmpty(codigoEstruturado))
                                    {


                                        // Aqui você irá montar o JSON para o POST
                                        string NomeProduto = DadosProduto.name;  // Variável para o nome do produto

                                        var jsonPost = new
                                        {
                                            TodosLocArmaz = "Não",
                                            CopiaFichaTecnica = "Não",
                                            CopiaProcessos = "Não",
                                            CopiaEntidades = "Não",
                                            CopiaDatas = "Não",
                                            CopiaPrecos = "Não",
                                            CopiaDescricaoTecnica = "Não",
                                            CopiaAplicacoes = "Não",
                                            CopiaAnaliseQuimica = "Não",
                                            CopiaReferenciaComercial = "Não",
                                            Codigo = codigoEstruturado,
                                            CodigoAlternativo1 = sku,
                                            Nome = NomeProduto,
                                            CodigoLocArmaz = "001",
                                            CodigoLocArmazSugerido = "001",
                                            Nivel = ProdNivelCadastro,
                                            Grupo = "F",
                                            ListaCodigoProdutoOriginal = new string[]
                                            { ProdutoBaseCopia},// Exemplo do código original
                                            CodigoLocArmazObject = new
                                            {
                                                Codigo = "001",
                                                Nome = "DEPOSITO",
                                                Reduzido = "104",
                                                Alternativo = "104",
                                                UserFilterProperties = new { }
                                            }
                                        };

                                        // Serializa o objeto para JSON
                                        string jsonContent = JsonConvert.SerializeObject(jsonPost);

                                        // Cria o conteúdo do POST
                                        var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                                        // Construção da URL para o POST
                                        string postUrl = $"{Dominio}Produto/GerarCopiaProduto";

                                        // Envia o POST
                                        var postResult = alvo.PostAsync(postUrl, stringContent).Result;

                                        if (postResult.IsSuccessStatusCode)
                                        {

                                            cmd.Connection = conexao.conectar();
                                            cmd.CommandText = @"
                                            SELECT ClasFiscCod 
                                            FROM Clas_fiscal 
                                            WHERE CLASFISCCODNBM = @CodNCM
                                                        ";

                                            // Adicionar o parâmetro à consulta para evitar SQL Injection
                                            cmd.Parameters.AddWithValue("@CodNCM", DadosProduto.ncm); // Substitua 'codNCM' pelo valor correto

                                            // Inicializar a string de saída
                                            string ClasFiscCod = "0000001"; // Valor padrão caso não haja retorno

                                            // Executar a consulta SQL
                                            using (SqlDataReader reader = cmd.ExecuteReader())
                                            {
                                                if (reader.Read()) // Verifica se há um registro retornado
                                                {
                                                    ClasFiscCod = reader["ClasFiscCod"].ToString();
                                                }
                                            }

                                            // Fechar a conexão
                                            conexao.desconectar();

                                            // Abrir conexão com o banco
                                            cmd.Connection = conexao.conectar();

                                            // Configurar o comando SQL com o UPDATE
                                            cmd.CommandText = @"
                                                    UPDATE PRODUTO
                                                    SET 
                                                    ProdCodAlt = @CodAlt,
                                                    ProdCodBar = @CodBarras,
                                                    ProdNome = @Nome,
                                                    ProdNomeAlt1 = @NomeAlt1,
                                                    ClasFiscCod = @ClasFisc
                                                     WHERE 
                                                    ProdCodEstr = @CodEstruturado
                                                     ";

                                            // Adicionar os parâmetros ao comando para evitar SQL Injection
                                            cmd.Parameters.AddWithValue("@CodAlt", DadosProduto.sku);
                                            cmd.Parameters.AddWithValue("@CodBarras", DadosProduto.ean ?? DadosProduto.sku); // Usa EAN ou SKU caso EAN seja nulo
                                            cmd.Parameters.AddWithValue("@Nome", DadosProduto.name);
                                            cmd.Parameters.AddWithValue("@NomeAlt1", DadosProduto.sku);
                                            cmd.Parameters.AddWithValue("@ClasFisc", ClasFiscCod); // Variável assumida previamente configurada
                                            cmd.Parameters.AddWithValue("@CodEstruturado", codigoEstruturado); // Código estruturado passado externamente

                                            // Executar o comando e verificar o número de linhas afetadas
                                            int linhasAfetadas = cmd.ExecuteNonQuery();

                                            // Fechar a conexão
                                            conexao.desconectar();

                                        resultado.CodigoEstruturado = codigoEstruturado;
                                            return resultado;


                                        }
                                        else
                                        {

                                            resultado.Erro = true;
                                            resultado.MensagemErro = $"Erro na requisição POST -  Copia de produto: {postResult.StatusCode} - {postResult.ReasonPhrase}";

                                            return resultado;
                                        }
                                    }
                                    else
                                    {
                                        resultado.Erro = true;
                                        resultado.MensagemErro = $"Nenhum código estruturado encontrado. Get de busca {UrlBuscaCod}";
                                        return resultado;
                                    }
                                }
                                else
                                {

                                    resultado.Erro = true;
                                    resultado.MensagemErro = $"Erro na requisição GET: {result.StatusCode} - {result.ReasonPhrase}  Url de Busca {UrlBuscaCod}  ";
                                    return resultado;

                                }
                            }



                            catch (Exception ex)
                            {
                                resultado.Erro = true;
                                resultado.MensagemErro = $@"Erro Copis do produto para inclusão - Erro {ex.Message}";
                                resultado.MensagemErro += $"\nStack Trace: {ex.StackTrace}";
                                return resultado;
                            }
                        }
                    }
                    else
                    {
                        //Redundancia
                        resultado.Erro = true;
                        resultado.MensagemErro = $@"Resposta inicial não foi bem-sucedida.";

                        return resultado;
                    }
               

            }
            catch (Exception ex)
            {
                resultado.Erro = true;
                resultado.MensagemErro = $"Erro crítico no processo: {ex.Message}"; // Inclui a mensagem do erro
                                                                                    // Caso queira incluir o StackTrace, pode adicionar a linha abaixo
                resultado.MensagemErro += $"\nStack Trace: {ex.StackTrace}";
                return resultado;
            }


        }


        // Métodos auxiliares para geração de timestamp, nonce e assinatura OAuth


        private static string GenerateTimestamp()
        {
            return ((int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString();
        }

        private static string GenerateNonce()
        {
            return Guid.NewGuid().ToString("N");
        }

        private static string GenerateSignature(string url, string consumerKey, string consumerSecret, string accessToken, string tokenSecret, string timestamp, string nonce, string filterAttribute, string filterValue)
        {
            var parameters = new SortedDictionary<string, string>
        {
            { "oauth_consumer_key", consumerKey },
            { "oauth_nonce", nonce },
            { "oauth_signature_method", "HMAC-SHA1" },
            { "oauth_timestamp", timestamp },
            { "oauth_token", accessToken },
            { "oauth_version", "1.0" },
            { $"filter[1][attribute]", filterAttribute },
            { $"filter[1][in]", filterValue },
        };

            string baseString = CreateBaseString("GET", url, parameters);
            string key = $"{Uri.EscapeDataString(consumerSecret)}&{Uri.EscapeDataString(tokenSecret)}";

            using (var hmacsha1 = new HMACSHA1(Encoding.ASCII.GetBytes(key)))
            {
                byte[] hashBytes = hmacsha1.ComputeHash(Encoding.ASCII.GetBytes(baseString));
                return Convert.ToBase64String(hashBytes);
            }
        }

        private static string CreateBaseString(string method, string url, SortedDictionary<string, string> parameters)
        {
            var parameterString = string.Join("&", parameters.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
            return $"{method.ToUpper()}&{Uri.EscapeDataString(url.Split('?')[0])}&{Uri.EscapeDataString(parameterString)}";
        }
    }
}

