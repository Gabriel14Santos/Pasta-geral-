//using ALVOgetPedVendaFilter2;
using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using ConexaoBC;
using System;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using System.Net.Http.Headers;
using System.Xml.Schema;
using System.Drawing;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using System.Security.Cryptography.X509Certificates;
using System.Globalization;
using System.Collections.Generic;
using System.Text.Json;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [@Description(Idiom.English, "Inserting api PushPedTotalExpressCorreios")] //Objetivo do plugin em ingles
    [@Description(Idiom.Portuguese, "Inserindo api PushPedTotalExpressCorreios")] //Objetivo do plugin em portugues
    [@Description(Idiom.Spanish, "Inserirndo apiPushPedTotalExpressCorreios")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api PushPedTotalExpressCorreios")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api PushPedTotalExpressCorreios")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api PushPedTotalExpressCorreios")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PushPedTotalExpressCorreios : IStepTask
    {
        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]

        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "Usuario")]
        [Translate(Idiom.English, "Usuario")]
        [Translate(Idiom.Portuguese, "Usuario")]
        [Translate(Idiom.Spanish, "Usuario")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Usuario { get; set; }

        [Input(PropertyType.String, "Key")]
        [Translate(Idiom.English, "Key")]
        [Translate(Idiom.Portuguese, "Key")]
        [Translate(Idiom.Spanish, "Key")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Key { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public string Base { get; set; }

        [Input(PropertyType.String, "Tipo")]
        [Options("Correios", "Correios", "Correios", "Correios")]
        [Options("TotalExpress", "TotalExpress", "TotalExpress", "TotalExpress")]
        [Translate(Idiom.English, "Tipo")]
        [Translate(Idiom.Portuguese, "Tipo")]
        [Translate(Idiom.Spanish, "Tipo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(5)]
        public string Tipo { get; set; }



        [Input(PropertyType.String, "JsonInfAdicionais")]
        [Translate(Idiom.English, "JsonInfAdicionais")]
        [Translate(Idiom.Portuguese, "JsonInfAdicionais")]
        [Translate(Idiom.Spanish, "JsonInfAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(5)]
        public string JsonInfAdicionais { get; set; }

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

        [Output(PropertyType.Int32, "StatusApi")]
        [Translate(Idiom.English, "StatusApi")]
        [Translate(Idiom.Portuguese, "StatusApi")]
        [Translate(Idiom.Spanish, "StatusApi")]
        public int StatusApi { get; set; } = 0;

        [Output(PropertyType.Boolean, "SuccessSQL")]
        [Translate(Idiom.English, "SuccessSQL")]
        [Translate(Idiom.Portuguese, "SuccessSQL")]
        [Translate(Idiom.Spanish, "SuccessSQL")] 
        public bool SuccessSQL { get; set; } = true;

        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }
        #endregion

        public void Execute(dynamic bo)
        {
            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };

            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    if (Tipo == "TotalExpress")
                    {
                        client.Timeout = TimeSpan.FromMinutes(5);

                        if (!string.IsNullOrEmpty(Usuario) && !string.IsNullOrEmpty(Key))
                        {
                            string credentials = $"{Usuario}:{Key}";
                            string base64Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));

                            // Log de formação de JSON e envio de POST
                            LogProcesso.AdicionarLog("Envio de Post", "Formação de credenciais para autenticação TotalExpress: " + credentials);

                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Credentials);
                        }
                        else
                        {
                            throw new Exception("Usuário e/ou Key não podem estar vazios.");
                        }
                    }

                    string json = JsonInfAdicionais;
                    string ModeloCorreios = "";
                    string EmpCodCorreios = "";
                    string SerieCorreios = "";
                    string SERIETOTAL = "";
                    string NFNUMTOTAL = "";

                    if (Tipo == "Correios")
                    {
                        client.Timeout = TimeSpan.FromMinutes(5);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Key);

                        // Log de formação de JSON para Correios
                        LogProcesso.AdicionarLog("Envio de Post", "Formação de JSON para Correios");

                        var jsonObject = JObject.Parse(json);
                        ModeloCorreios = jsonObject["Modelo"]?.ToString();
                        EmpCodCorreios = jsonObject["EmpresaFil"]?.ToString();
                        SerieCorreios = jsonObject["Serie"]?.ToString();
                        jsonObject.Remove("Modelo");
                        jsonObject.Remove("EmpresaFil");
                        jsonObject.Remove("Serie");

                        json = jsonObject.ToString();
                        LogProcesso.AdicionarLog("Envio de Post", "Formação de JSON para Correios ja Formatado " + json);
                    }
                    
                    else
                    {
                        var jsonObject = JObject.Parse(json);

                        // Extração de nfeNumero e nfeSerie
                        var nfe = jsonObject["encomendas"]?[0]?["docFiscal"]?["nfe"]?[0];
                        NFNUMTOTAL = nfe?["nfeNumero"]?.ToString();
                        SERIETOTAL = nfe?["nfeSerie"]?.ToString();

                        if (nfe != null)
                        {
                            nfe["nfeNumero"] = 1;
                            nfe["nfeSerie"] = 1;
                        }

                        json = jsonObject.ToString();
                        LogProcesso.AdicionarLog("Envio de Post", "Formação de JSON para TotalExpress ja Formatado " + json);
                    }

                    dynamic JsonDeserializado = JsonConvert.DeserializeObject<dynamic>(JsonInfAdicionais);
                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                    // Log de envio do POST
                    LogProcesso.AdicionarLog("Envio de Post", "Envio do JSON para a API Tipo : " + Tipo);

                    var result = client.PostAsync(Dominio, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;
                    int retornoCOD = (int)result.StatusCode;

                    if (result.IsSuccessStatusCode)
                    {
                        TemRegistro = true;
                        Success = true;
                        Result = result;
                        StatusApi = retornoCOD;

                        // Log de sucesso no POST
                        LogProcesso.AdicionarLog("Resposta de Post", "Resposta bem-sucedida do servidor. Result.Content: " + content);

                        // Criação da conexão com o banco
                        Conexao conexao = new Conexao(Base);
                        SqlCommand cmd = new SqlCommand();
                        // Registro de inserção no banco
                        cmd.Connection = conexao.conectar();
                          cmd.CommandText = @"
                        INSERT INTO User_Registro_Envio (Tipo, Numero, Destinatario, Doc_Destinatario, Modelo, Serie, NumeroDocumento, Awb_TotalExpress, CodigoBarras_TotalExpress, RastreioCorreios, PedCorreios, StatusCorreios) 
                        VALUES (@Tipo, @Numero, @Destinatario, @Doc_Destinatario, @Modelo, @Serie, @NumeroDocumento, @Awb_TotalExpress, @CodigoBarras_TotalExpress, @RastreioCorreios, @PedCorreios, @StatusCorreios);";



                        // Se o Tipo for "Correios", vamos continuar com a segunda execução (envio do recibo)
                        if (Tipo == "Correios")
                        {
                            string StatusCorreios = "";
                            LogProcesso.AdicionarLog("Inicio da Segunda Chamada Post Correios" , "Preparação para Envio");
                            RetornoCorreios JsonRetorno = JsonConvert.DeserializeObject<RetornoCorreios>(content);

                            PrePostagemRequest jsonRecibo = new PrePostagemRequest
                            {
                                idsPrePostagem = new List<string> { JsonRetorno.Id },
                                tipoRotulo = "P",
                                formatoRotulo = "ET"
                            };
                            LogProcesso.AdicionarLog("Segunda Chamada Post Correios", "Json Pronto" + jsonRecibo);

                            string jsonReciboContent = JsonConvert.SerializeObject(jsonRecibo);
                            var stringContentRecibo = new StringContent(jsonReciboContent, Encoding.UTF8, "application/json");

                            string URL = Base == "Alvo_ERP_Teste" ? "https://apihom.correios.com.br/prepostagem/v1/prepostagens/rotulo/assincrono/pdf" : "";

                            // Log de envio do segundo POST
                            LogProcesso.AdicionarLog("Envio de Post", "Envio do segundo POST para gerar o rótulo.");

                            var resultRecibo = client.PostAsync(URL, stringContentRecibo).Result;
                            var contentRecibo = resultRecibo.Content.ReadAsStringAsync().Result;

                            if (resultRecibo.IsSuccessStatusCode)
                            {
                                // Log de sucesso no segundo POST
                                var jsonDoc = JsonDocument.Parse(contentRecibo);
                                string idRecibo = jsonDoc.RootElement.GetProperty("idRecibo").GetString();

                                LogProcesso.AdicionarLog("Resposta de Post", "Rótulo gerado com sucesso.");
                                ClassCorreios JsonDados = JsonConvert.DeserializeObject<ClassCorreios>(JsonInfAdicionais);


                                cmd.Parameters.AddWithValue("@Tipo", Tipo);
                                cmd.Parameters.AddWithValue("@Numero", DBNull.Value);
                                cmd.Parameters.AddWithValue("@Destinatario", JsonDados.Destinatario.Nome);
                                cmd.Parameters.AddWithValue("@Doc_Destinatario", JsonDados.Destinatario.CpfCnpj);
                                cmd.Parameters.AddWithValue("@Modelo", ModeloCorreios);
                                cmd.Parameters.AddWithValue("@Serie", SerieCorreios);
                                cmd.Parameters.AddWithValue("@NumeroDocumento", JsonDados.NumeroNotaFiscal);
                                cmd.Parameters.AddWithValue("@Awb_TotalExpress", DBNull.Value);
                                cmd.Parameters.AddWithValue("@CodigoBarras_TotalExpress", DBNull.Value);
                                cmd.Parameters.AddWithValue("@RastreioCorreios", JsonRetorno.codigoObjeto);
                                cmd.Parameters.AddWithValue("@PedCorreios", JsonRetorno.Id);
                                cmd.Parameters.AddWithValue("@StatusCorreios", idRecibo);

                                try
                                {
                                    // Log de inserção no banco
                                    LogProcesso.AdicionarLog("Banco de Dados", "Inserção de dados no banco realizada com sucesso.");
                                    int rowsAffected = cmd.ExecuteNonQuery();
                                }
                                catch (Exception ex)
                                {
                                    Success = true;
                                    Message = ex.Message;
                                    SuccessSQL = false;
                                }
                                finally
                                {
                                    conexao.desconectar();
                                }

                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = @"
                                UPDATE U_NOTA_FISCAL
                                SET USERCodCorreios = @rastreio, 
                                    USERPedCorreios = @pedido, 
                                    USERstatusCorreios = @status
                                WHERE CTRLDFMODFORM = @modelo
                                  AND NFNUM = @numero
                                  AND CTRLDFSERIE = @Serie
                                  AND EmpCod = @EmpCod";
                                
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@pedido", JsonRetorno.Id);
                                cmd.Parameters.AddWithValue("@rastreio", JsonRetorno.codigoObjeto);
                                cmd.Parameters.AddWithValue("@status", idRecibo);
                                cmd.Parameters.AddWithValue("@modelo", ModeloCorreios);
                                cmd.Parameters.AddWithValue("@numero", JsonDados.NumeroNotaFiscal.ToString().PadLeft(10, '0'));
                                cmd.Parameters.AddWithValue("@Serie", SerieCorreios);
                                cmd.Parameters.AddWithValue("@EmpCod", EmpCodCorreios);
                                try
                                {
                                    LogProcesso.AdicionarLog("Banco de Dados", "UPdate Correios .");
                                    // Executa o comando e verifica quantas linhas foram afetadas
                                    int rowsAffected = cmd.ExecuteNonQuery();

                                    if (rowsAffected > 0)
                                    {
                                        LogProcesso.AdicionarLog("Banco de Dados Update Correios", "Inserção de dados no banco realizada com sucesso.");
                                        Success = true;
                                        Message = "Atualização realizada com sucesso.";
                                        SuccessSQL = true;
                                    }
                                    else
                                    {

                                        LogProcesso.AdicionarLog("Banco de Dados Update Correios", $@"Nenhum registro foi atualizado. UPDATE U_NOTA_FISCAL SET USERCodCorreios = {JsonRetorno.codigoObjeto}, USERPedCorreios = {JsonRetorno.Id}, USERstatusCorreios = {StatusCorreios} WHERE CTRLDFMODFORM = {ModeloCorreios} AND CTRLDFSERIE = {SerieCorreios}  NFNUM = {JsonDados.NumeroNotaFiscal.ToString().PadLeft(10, '0')} AND EmpCod = {EmpCodCorreios}");
                                        Success = false;
                                        Message = $@"Nenhum registro foi atualizado. 
                                          UPDATE U_NOTA_FISCAL 
                                          SET USERCodCorreios = {JsonRetorno.codigoObjeto}, 
                                              USERPedCorreios = {JsonRetorno.Id}, 
                                              USERstatusCorreios = {StatusCorreios}  
                                            WHERE CTRLDFMODFORM = {ModeloCorreios} 
                                            AND NFNUM = {JsonDados.NumeroNotaFiscal.ToString().PadLeft(10, '0')} 
                                            AND EmpCod = {EmpCodCorreios}";
                                                    SuccessSQL = false;
                                    }
                                }
                                catch (Exception ex)
                                {


                                    LogProcesso.AdicionarLog("Banco de Dados Update Correios", $@"Erro na Execução  Analise  -  UPDATE U_NOTA_FISCAL SET USERCodCorreios = {JsonRetorno.codigoObjeto}, USERPedCorreios = {JsonRetorno.Id}, USERstatusCorreios = {StatusCorreios} WHERE CTRLDFMODFORM = {ModeloCorreios} AND CTRLDFSERIE = {SerieCorreios}  NFNUM = {JsonDados.NumeroNotaFiscal.ToString().PadLeft(10, '0')} AND EmpCod = {EmpCodCorreios}");

                                    Success = false;
                                    Message = "Erro ao atualizar registro: " + ex.Message + $@" 
                                       Dados do UPDATE: 
                                       UPDATE U_NOTA_FISCAL 
                                       SET USERCodCorreios = {JsonRetorno.codigoObjeto}, 
                                           USERPedCorreios = {JsonRetorno.Id}, 
                                           USERstatusCorreios = {StatusCorreios}  
                                       WHERE CTRLDFMODFORM = {ModeloCorreios} 
                                         AND NFNUM = {JsonDados.NumeroNotaFiscal.ToString().PadLeft(10, '0')} 
                                         AND EmpCod = {EmpCodCorreios}";
                                            SuccessSQL = false;
                                }
                                finally
                                {
                                    conexao.desconectar();
                                }

                            }
                            else
                            {
                                int retornoCODRecibo = (int)resultRecibo.StatusCode; 

                                StatusApi = retornoCODRecibo;
                                TemRegistro = true;
                                Success = false;
                                Result = resultRecibo;
                                Message = contentRecibo;
                                LogExec = LogProcesso;
                                // Log de erro no POST
                                LogProcesso.AdicionarLog($@"Erro de Post Recibo- Tipo {Tipo} ", @$"Erro ao enviar o POST Recbibo Correios. Código: {retornoCODRecibo} | Result {Result}  " );
                                //// Log de erro no segundo POST
                                //LogProcesso.AdicionarLog("Resposta de Post", "Erro no segundo POST: " + resultRecibo.StatusCode);
                            }
                        }
                            
                        else
                        {
                            // Similar processamento para "TotalExpress"
                            var RetornoToralexpress = JsonConvert.DeserializeObject<RetornoToralExpress>(content);
                            ClassTotalExpress JsonDados = JsonConvert.DeserializeObject<ClassTotalExpress>(JsonInfAdicionais);

                            cmd.Parameters.AddWithValue("@Tipo", Tipo);
                            cmd.Parameters.AddWithValue("@Numero", JsonDados.encomendas[0].pedido);
                            cmd.Parameters.AddWithValue("@Destinatario", JsonDados.encomendas[0].destinatario.nome);
                            cmd.Parameters.AddWithValue("@Doc_Destinatario", JsonDados.encomendas[0].destinatario.cpfcnpj);
                            cmd.Parameters.AddWithValue("@Modelo", "NF-e");
                            cmd.Parameters.AddWithValue("@Serie", SERIETOTAL);
                            cmd.Parameters.AddWithValue("@NumeroDocumento", NFNUMTOTAL);
                            cmd.Parameters.AddWithValue("@Awb_TotalExpress", RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].Awb);
                            cmd.Parameters.AddWithValue("@CodigoBarras_TotalExpress", RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].CodigoBarras);
                            cmd.Parameters.AddWithValue("@RastreioCorreios", DBNull.Value);
                            cmd.Parameters.AddWithValue("@PedCorreios", DBNull.Value);
                            cmd.Parameters.AddWithValue("@StatusCorreios", DBNull.Value);

                            try
                            {
                                // Log de inserção no banco para TotalExpress
                                LogProcesso.AdicionarLog("Banco de Dados - Insert Total", "Inserção de dados no banco realizada com sucesso.");
                                int rowsAffected = cmd.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                LogProcesso.AdicionarLog("Banco de Dados - Insert Total", $@"Inserção de dados no Erro Dados. Numero - {JsonDados.encomendas[0].pedido}, Destinatario - {JsonDados.encomendas[0].destinatario.nome}, Doc_Destinatario - {JsonDados.encomendas[0].destinatario.cpfcnpj}, Modelo - NF-e, Serie - {SERIETOTAL}, NumeroDocumento - {NFNUMTOTAL}, Awb_TotalExpress - {RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].Awb}, CodigoBarras_TotalExpress - {RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].CodigoBarras}, RastreioCorreios - {DBNull.Value}, PedCorreios - {DBNull.Value}, StatusCorreios - {DBNull.Value}");
                                Success = true;
                                Message = ex.Message;
                                SuccessSQL = false;
                            }
                            finally
                            {
                                conexao.desconectar();
                            }
                  
                            string[] partes = JsonDados.encomendas[0].pedido.Split('_');

                            // Pegando a primeira parte, que é o código da empresa
                            string codEmpresa = partes[0];
                            cmd.Connection = conexao.conectar();
                            cmd.CommandText = "UPDATE U_NOTA_FISCAL SET USERCodTotalExpress = @pedido WHERE CTRLDFMODFORM = 'NF-e' AND NFNUM = @numero AND CTRLDFSERIE = @Serie AND EmpCod = @EmpCod;";

                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@pedido", RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].Awb);
                            cmd.Parameters.AddWithValue("@numero", NFNUMTOTAL.ToString().PadLeft(10, '0'));
                            cmd.Parameters.AddWithValue("@Serie", SERIETOTAL);
                            cmd.Parameters.AddWithValue("@EmpCod", codEmpresa);

                            try
                            {
                                // Executa o comando e verifica quantas linhas foram afetadas
                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    LogProcesso.AdicionarLog("Banco de Dados - Update  Total", "Inserção de dados no banco realizada com sucesso.");
                                    Success = true;
                                    Message = "Atualização realizada com sucesso.";
                                    SuccessSQL = true;
                                }
                                else
                                {
                                    LogProcesso.AdicionarLog("Banco de Dados - Update  Total", $@"Não houve atualização- Analise os Dados. UPDATE Executado: UPDATE U_NOTA_FISCAL SET USERCodTotalExpress = {RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].Awb}WHERE CTRLDFMODFORM = 'NF-e'AND NFNUM = {NFNUMTOTAL.ToString().PadLeft(10, '0')}AND CTRLDFSERIE = {SERIETOTAL}AND EmpCod = {codEmpresa}");
                                    Success = true;
                                    Message = $@"Nenhum registro foi atualizado. Verifique se os dados informados estão corretos.|  UPDATE Executado: UPDATE U_NOTA_FISCAL SET USERCodTotalExpress = {RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].Awb}WHERE CTRLDFMODFORM = 'NF-e'AND NFNUM = {NFNUMTOTAL.ToString().PadLeft(10, '0')}AND CTRLDFSERIE = {SERIETOTAL}AND EmpCod = {codEmpresa}";
                                    SuccessSQL = false;
                                }
                            }
                            catch (Exception ex)
                            {
                                LogProcesso.AdicionarLog("Banco de Dados - Update  Total", $@"Erro Na Execução - Analise os Dados. UPDATE Executado: UPDATE U_NOTA_FISCAL SET USERCodTotalExpress = {RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].Awb}WHERE CTRLDFMODFORM = 'NF-e'AND NFNUM = {NFNUMTOTAL.ToString().PadLeft(10, '0')}AND CTRLDFSERIE = {SERIETOTAL}AND EmpCod = {codEmpresa}");
                                Success = true;
                                Message = $@" Erro ao atualizar registro: {ex.Message} | UPDATE Tentado: UPDATE U_NOTA_FISCAL SET USERCodTotalExpress = {RetornoToralexpress.Retorno.Encomendas[0].Volumes[0].Awb} WHERE CTRLDFMODFORM = 'NF-e' AND NFNUM = {NFNUMTOTAL.ToString().PadLeft(10, '0')} AND CTRLDFSERIE = {SERIETOTAL} AND EmpCod = {codEmpresa}";
                                SuccessSQL = false;
                            }
                            finally
                            {
                                conexao.desconectar();
                            }

                            LogExec = LogProcesso;
                        }
                    }
                    else
                    {
                        StatusApi = retornoCOD;
                        TemRegistro = false;
                        Success = true;
                        Result = result;
                        Message = content;
                        LogExec = LogProcesso;
                        // Log de erro no POST
                        LogProcesso.AdicionarLog($@"Erro de Post - Tipo {Tipo} ", @$"Erro ao enviar o POST. Código: {retornoCOD} | Result {Result}"  );
                    }
                    LogExec = LogProcesso;
                }

                LogProcesso.AdicionarLog($@"Saida Final  ", @$" Dados de Retorno SuccessSQL {SuccessSQL} StatusApi {StatusApi}  TemRegistro {TemRegistro}  Mensagem {Message} Sucesso{Success}   " );
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;

                // Log de erro geral
                LogProcesso.AdicionarLog("Erro Geral", "Erro na execução: " + ex.Message);
                LogExec = LogProcesso;
            }
            finally
            {
                LogExec = LogProcesso;
                // //Exemplo de saída do log final para verificação
                //Console.WriteLine("Logs da execução:");
                //foreach (var logItem in LogProcesso.ItensLog)
                //{
                //    Console.WriteLine($"Id: {logItem.Id}, Processo: {logItem.Processo}, Descrição: {logItem.Descrição}");
                //}
            }
        }

    }
}

