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
using System.Collections;
using System.Diagnostics;
using System.Net.Http.Headers;

namespace GetProdMagenta
{
    public class GetMagentaProd
    {


        public ResultadoProcessoProduto BuscarProdutoPorsku(string DominioAlvo , string dominio, string urlBase, string Token, string sku, string IdProd, string SaborID, string Base, string RioSoftToken, string Dominio)
        {
            var resultado = new ResultadoProcessoProduto();
            resultado.Lote = false;

            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            ClassRecebProd DadosProduto = new ClassRecebProd();
            String Sabor = "";

            try
            {
                var classInfAdicionais = new ClassInfAdicionais();


                var filtro = $"[filter_groups][0][filters][0][field]=entity_id&searchCriteria[filter_groups][0][filters][0][value]={IdProd}&searchCriteria[filter_groups][0][filters][0][condition_type]=eq";
                var url = $"{dominio}{urlBase}{filtro}";

                var httpClientHandler1 = new HttpClientHandler();
                httpClientHandler1.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                using (var client = new HttpClient(httpClientHandler1))
                {
                    client.Timeout = TimeSpan.FromMinutes(3);

                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

                    var result = client.GetAsync(url).Result;
                    var retornoteste = result.StatusCode;
                    var content = result.Content.ReadAsStringAsync().Result;

                    var productData = new List<Item>(); // inicializa fora do IF

                    if (result.IsSuccessStatusCode)
                    {
                        try
                        {
                            var productResponse = JsonConvert.DeserializeObject<MagentoProductResponse>(content);

                            // Garante que a lista não venha nula
                            if (productResponse != null && productResponse.items != null)
                                productData = productResponse.items;
                        }
                        catch
                        {
                            resultado.Erro = true;

                            int statusCodMagento = (int)result.StatusCode;
                            resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                            Operação: Erro no Retorno Get por entity_id Magento.
                            Mensagem: O retorno do Magento veio vazio ou em formato inválido. Código de retorno: {statusCodMagento}.
                            Realizando a busca novamente com o entity_id: {IdProd}
                            Tipo: API";

                            return resultado;
                        }
                    }
                    else
                    {
                        int statusCodMagento = (int)result.StatusCode;

                        resultado.Erro = true;
                        resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                        Operação: Erro no Retorno Get por SKU Magento.
                        Mensagem: Erro ao realizar a requisição GET no Magento. Código de erro: {statusCodMagento}.
                        Tipo: API";
                        return resultado;
                    }



                    if (result.IsSuccessStatusCode)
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
                            if (!string.IsNullOrEmpty(RioSoftToken))
                                alvo.DefaultRequestHeaders.Add("Riosoft-Token", RioSoftToken);


                            // Definição de Grupos 
                            // Variável com o nível do item
                            string ProdNivelCadastro = string.Empty;
                            string ProdutoBaseCopia = string.Empty;


                            //Busca de dados do Custon 
                            DadosProduto.tipo_produto = BuscarAtributoPorReflection(productData[0].custom_attributes.Cast<object>(), "tipo_produto");


                            switch (DadosProduto.tipo_produto)
                            {
                                case "248":
                                    ProdNivelCadastro = "001.001.001";
                                    ProdutoBaseCopia = "001.001.001.00006";
                                    resultado.Lote = true;
                                    break;
                                case "249":
                                    ProdNivelCadastro = "001.001.002";
                                    ProdutoBaseCopia = "001.001.002.00019";
                                    resultado.Lote = true;
                                    break;
                                case "250":
                                    ProdNivelCadastro = "001.003.001";
                                    ProdutoBaseCopia = "001.003.001.01071";
                                    resultado.Lote = false;
                                    break;
                                case "251":
                                    ProdNivelCadastro = "001.003.002";
                                    ProdutoBaseCopia = "001.003.002.00198";
                                    resultado.Lote = true;
                                    break;
                                case "393":
                                    ProdNivelCadastro = "001.001.004";
                                    ProdutoBaseCopia = "001.001.004.001";
                                    resultado.Lote = false;
                                    break;
                                default:
                                    resultado.Erro = true;
                                    resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                                                             Operação: Definição de Tipo de Produto via tipo_produto .
                                                                         Mensagem: Tipo de produto não reconhecido. Código do tipo de produto no Magento: {DadosProduto.tipo_produto}. SKU do item: {sku}..
                                                          Tipo: API";

                                    return resultado;

                            }


                            // Construção da URL para o GET
                            string UrlBuscaCod = $"Produto/GerarCodigoEstruturado?nivel={ProdNivelCadastro}";

                            // Executa o GET na URL
                            try
                            { // Inicio 
                                
                                var result1 = alvo.GetAsync(DominioAlvo + UrlBuscaCod).Result;


                                if (result1.IsSuccessStatusCode)
                                {
                                    // Lê o conteúdo retornado
                                    var content1 = result1.Content.ReadAsStringAsync().Result;

                                    string codigoEstruturado = content1?.Trim('"') ?? string.Empty;

                                    if (!string.IsNullOrEmpty(codigoEstruturado))
                                    {


                                        string NomeProduto;
                                        string NomeProdutoAlt;
                                        string DadosProdutoName = productData[0].name; // Nome do produto


                                        int maxNomeProduto = 80;
                                        int maxNomeProdutoAlt = 255;

                                        if (productData[0].options != null && productData[0].options.Count > 0 && !string.IsNullOrEmpty(SaborID))
                                        {
                                            foreach (var opt in productData[0].options)
                                            {
                                                var valEncontrado = opt.values?
                                                    .FirstOrDefault(v => v.option_type_id.ToString() == SaborID);

                                                if (valEncontrado != null)
                                                {
                                                    Sabor = valEncontrado.title?.ToString();
                                                    break; // Encontrou, sai do loop externo
                                                }
                                            }
                                        }
                                        // Calcular o comprimento de " - " + Sabor
                                        int comprimentoSabor = !string.IsNullOrEmpty(Sabor) ? Sabor.Length + 3 : 0; // O " - " tem 3 caracteres

                                        // Para NomeProduto (máximo de 80 caracteres)
                                        int maxDadosProdutoName = maxNomeProduto - comprimentoSabor;



                                            if (DadosProdutoName.Length > maxDadosProdutoName)
                                            {
                                                // Corta o nome se ultrapassar o limite
                                                NomeProduto = DadosProdutoName.Substring(0, maxDadosProdutoName);
                                            }
                                            else
                                            {
                                                // Mantém o nome original se estiver dentro do limite
                                                NomeProduto = DadosProdutoName;
                                            }

                                            // Adiciona o sabor se existir
                                            if (!string.IsNullOrEmpty(Sabor))
                                            {
                                                NomeProduto += " - " + Sabor;
                                            }

                                            






                                            // Para NomeProdutoAlt (máximo de 255 caracteres)
                                            int maxDadosProdutoNameAlt = maxNomeProdutoAlt - comprimentoSabor;

                                            if (DadosProdutoName.Length > maxDadosProdutoNameAlt)
                                            {
                                                // Corta o nome se ultrapassar o limite
                                                NomeProdutoAlt = DadosProdutoName.Substring(0, maxDadosProdutoNameAlt);
                                            }
                                            else
                                            {
                                                // Mantém o nome original se estiver dentro do limite
                                                NomeProdutoAlt = DadosProdutoName;
                                            }

                                            // Adiciona o sabor se existir
                                            if (!string.IsNullOrEmpty(Sabor))
                                            {
                                                NomeProdutoAlt += " - " + Sabor;
                                            }

                                            //// Exibe os resultados para verificação
                                            //Console.WriteLine($"NomeProduto: {NomeProduto}");
                                            //Console.WriteLine($"NomeProdutoAlt: {NomeProdutoAlt}");



                                            var jsonPost = new
                                            {
                                                Codigo = codigoEstruturado,
                                                Nivel = ProdNivelCadastro,
                                                CodigoAlternativo1 = sku,
                                                Nome = NomeProduto,
                                                TodosLocArmaz = "Não",
                                                CodigoLocArmaz = "001",
                                                CopiaFichaTecnica = "Não",
                                                CopiaProcessos = "Não",
                                                CopiaEntidades = "Não",
                                                CopiaDatas = "Não",
                                                CopiaPrecos = "Não",
                                                CopiaDescricaoTecnica = "Não",
                                                CopiaAplicacoes = "Não",
                                                CopiaAnaliseQuimica = "Não",
                                                CopiaReferenciaComercial = "Não",
                                                ListaCodigoProdutoOriginal = new string[]
                                                { ProdutoBaseCopia},// Exemplo do código original


                                            };

                                            // Serializa o objeto para JSON
                                            string jsonContent = JsonConvert.SerializeObject(jsonPost);

                                            // Cria o conteúdo do POST
                                            var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                                            // Construção da URL para o POST
                                            string postUrl = $"{DominioAlvo}Produto/GerarCopiaProdutoV2";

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
                                               DadosProduto.ncm = BuscarAtributoPorReflection(productData[0].custom_attributes.Cast<object>(), "ncm");
                                            cmd.Parameters.AddWithValue("@CodNCM", DadosProduto.ncm);
                                          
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
                                                /*
                                                DadosProduto

                                                Peso  - weight 
                                                PRODCOMPBRUTO
                                                PRODPESOLIQ

                                                Altura
                                                PRODALTBRUTA
                                                PRODALTLIQ

                                                largura 
                                                PRODLARGBRUTA
                                                PRODLARGLIQ

                                                comprimento
                                                PRODCOMPBRUTO
                                                PRODCOMPLIQ

                                                */

                                                // Inicialização dos campos numéricos relacionados ao produto
                                                decimal prodPeso = 0m;
                                                decimal prodComp = 0m;
                                                decimal prodLarg = 0m;
                                                decimal prodAlt = 0m;

                                            // Conversões seguras a partir das strings recebidas


                                            DadosProduto.weight = productData[0].weight.ToString();

                                            DadosProduto.altura = BuscarAtributoPorReflection(productData[0].custom_attributes.Cast<object>(), "volume_altura");
                                            decimal.TryParse(DadosProduto.altura, out prodComp);

                                            DadosProduto.largura = BuscarAtributoPorReflection(productData[0].custom_attributes.Cast<object>(), "volume_largura");
                                            decimal.TryParse(DadosProduto.largura, out prodLarg);

                                            DadosProduto.comprimento = BuscarAtributoPorReflection(productData[0].custom_attributes.Cast<object>(), "volume_comprimento");
                                            decimal.TryParse(DadosProduto.comprimento, out prodAlt);

                                            DadosProduto.cod_ps = BuscarAtributoPorReflection(productData[0].custom_attributes.Cast<object>(), "cod_ps") ?? "";
                                            DadosProduto.ean = BuscarAtributoPorReflection(productData[0].custom_attributes.Cast<object>(), "ean") ?? "";

                                            if (decimal.TryParse(DadosProduto.weight, out prodPeso))
                                                    prodPeso = prodPeso;

                                                if (decimal.TryParse(DadosProduto.altura, out prodAlt))
                                                    prodAlt = prodAlt / 100;

                                                if (decimal.TryParse(DadosProduto.largura, out prodLarg))
                                                    prodLarg = prodLarg / 100;

                                                if (decimal.TryParse(DadosProduto.comprimento, out prodComp))
                                                    prodComp = prodComp / 100;


                                                if (!string.IsNullOrEmpty(DadosProduto.ean))
                                                {
                                                    cmd.CommandText = @"
                                                                                UPDATE PRODUTO
                                                                                SET 
                                                                                ProdCodAlt = @CodAlt,
                                                                                ProdCodAlt1 = @CodAlt1,
                                                                                ProdCodBar = @CodBarras,
                                                                                ProdNome = @Nome,
                                                                                ProdNomeAlt1 = @NomeAlt1,
                                                                                ClasFiscCod = @ClasFisc,
                                                                                PRODCOMPBRUTO = @Peso,
                                                                                PRODPESOLIQ = @Peso,
                                                                                PRODALTBRUTA = @Altura,
                                                                                PRODALTLIQ = @Altura,
                                                                                PRODLARGBRUTA = @largura,
                                                                                PRODLARGLIQ = @largura,
                                                                                PRODCOMPBRUTO = @Comp,
                                                                                PRODCOMPLIQ = @Comp

                                                                                 WHERE 
                                                                                ProdCodEstr = @CodEstruturado
                                                                                 ";

                                                    // Adicionar os parâmetros ao comando para evitar SQL Injection
                                                    cmd.Parameters.AddWithValue("@CodAlt", sku);
                                                    cmd.Parameters.AddWithValue("@CodAlt1", string.IsNullOrEmpty(DadosProduto.cod_ps) ? sku : DadosProduto.cod_ps);
                                                    cmd.Parameters.AddWithValue("@CodBarras", DadosProduto.ean); // Usa EAN ou SKU caso EAN seja nulo
                                                    cmd.Parameters.AddWithValue("@Nome", NomeProduto);
                                                    cmd.Parameters.AddWithValue("@NomeAlt1", NomeProdutoAlt);
                                                    cmd.Parameters.AddWithValue("@ClasFisc", ClasFiscCod); // Variável assumida previamente configurada
                                                    cmd.Parameters.AddWithValue("@CodEstruturado", codigoEstruturado); // Código estruturado passado externamente
                                                                                                                       // Novos campos 25/06  
                                                    cmd.Parameters.AddWithValue("@Peso", prodPeso);
                                                    cmd.Parameters.AddWithValue("@Altura", prodAlt);
                                                    cmd.Parameters.AddWithValue("@largura", prodLarg);
                                                    cmd.Parameters.AddWithValue("@Comp", prodComp);
                                                }
                                                else
                                                {
                                                    cmd.CommandText = @"
                                                                                UPDATE PRODUTO
                                                                                SET 
                                                                                ProdCodAlt = @CodAlt,
                                                                                ProdCodAlt1 = @CodAlt1,
                                                                                ProdNome = @Nome,
                                                                                ProdNomeAlt1 = @NomeAlt1,
                                                                                ClasFiscCod = @ClasFisc,
                                                                                PRODPESOBRUTO = @Peso,
                                                                                PRODPESOLIQ = @Peso,
                                                                                PRODALTBRUTA = @Altura,
                                                                                PRODALTLIQ = @Altura,
                                                                                PRODLARGBRUTA = @largura,
                                                                                PRODLARGLIQ = @largura,
                                                                                PRODCOMPBRUTO = @Comp,
                                                                                PRODCOMPLIQ = @Comp

                                                                                 WHERE 
                                                                                ProdCodEstr = @CodEstruturado
                                                                                 ";

                                                    // Adicionar os parâmetros ao comando para evitar SQL Injection
                                                    cmd.Parameters.AddWithValue("@CodAlt", sku);
                                                    cmd.Parameters.AddWithValue("@CodAlt1", string.IsNullOrEmpty(DadosProduto.cod_ps) ? sku : DadosProduto.cod_ps);
                                                    cmd.Parameters.AddWithValue("@Nome", NomeProduto);
                                                    cmd.Parameters.AddWithValue("@NomeAlt1", NomeProdutoAlt);
                                                    cmd.Parameters.AddWithValue("@ClasFisc", ClasFiscCod); // Variável assumida previamente configurada
                                                    cmd.Parameters.AddWithValue("@CodEstruturado", codigoEstruturado); // Código estruturado passado externamente
                                                                                                                       // Novos campos 25/06  
                                                    cmd.Parameters.AddWithValue("@Peso", prodPeso);
                                                    cmd.Parameters.AddWithValue("@Altura", prodAlt);
                                                    cmd.Parameters.AddWithValue("@largura", prodLarg);
                                                    cmd.Parameters.AddWithValue("@Comp", prodComp);
                                                }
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
                                                resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                                                                                          Operação: Copia do Produto Base  Via Api Produto/GerarCopiaProduto
                                                                                                      Mensagem: Erro na requisição POST : Código do Status: {postResult.StatusCode} - {postResult.ReasonPhrase} | Produto Sku {sku}.
                                                                                       Tipo: API";
                                                return resultado;
                                            }
                                        }
                                        else
                                        {
                                            resultado.Erro = true;
                                            resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                                                                                 Operação: Busca de Cod Estruturado Via Api Produto/GerarCodigoEstruturado.
                                                                                             Mensagem: Nenhum código estruturado encontrado. Requisição GET de busca: {UrlBuscaCod}.
                                                                              Tipo: API";
                                            return resultado;
                                        }
                                    }
                                    else
                                    {

                                        resultado.Erro = true;
                                        resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                                                                             Operação: Busca de Cod Estruturado Via Api Produto/GerarCodigoEstruturado.
                                                                                         Mensagem: Erro na requisição GET: {result.StatusCode} - {result.ReasonPhrase}. URL de busca: {UrlBuscaCod}.
                                                                          Tipo: API";
                                        return resultado;

                                    }
                                }
                            



                            catch (Exception ex)
                            {
                                resultado.Erro = true;
                                resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                                                                             Operação: Erro Critico na Erro ao copiar o produto - Saida Catch.
                                                                                         Mensagem: Erro ao copiar o produto para inclusão - Erro: {ex.Message} \nDetalhamento do erro(Stack Trace): {ex.StackTrace}
                                                                                         Tipo: API";


                                return resultado;
                            }

                            //>>> AQI 
                        }
                    }
                    else
                    {
                        //Redundancia
                        resultado.Erro = true;
                        int StatusCodMagento = (int)result.StatusCode;
                        resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
                                                                             Operação: Erro no Retorno Get magento.
                                                                                         Mensagem: Resposta inicial não foi bem-sucedida. Código de erro: {StatusCodMagento}.
                                                                          Tipo: API";

                        return resultado;
                    }




                }
                return resultado;
            }
            catch (Exception ex)
            {

                resultado.Erro = true;
                resultado.MensagemErro = $@"Plugin PostPedVenda / Class GetMagentaProd
				                          Operação: Erro Critico  - Saida Catch.
                                          Mensagem: Erro crítico no processo: {ex.Message} -- Detalhamento do erro (Stack Trace): {ex.StackTrace}.
					                      Tipo: API";

                return resultado;
            }
        }

        public string BuscarAtributoPorReflection(IEnumerable<object> customAttributes, string atributo)
        {
            foreach (var obj in customAttributes)
            {
                var type = obj.GetType();
                var propCode = type.GetProperty("attribute_code") ?? type.GetProperty("AttributeCode") ?? type.GetProperty("attributeCode");
                if (propCode == null) continue;

                var code = propCode.GetValue(obj)?.ToString();
                if (string.Equals(code, atributo, StringComparison.OrdinalIgnoreCase))
                {
                    var propValue = type.GetProperty("value") ?? type.GetProperty("Value");
                    return propValue?.GetValue(obj)?.ToString();
                }
            }
            return null;
        }

    }
}

