using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using ConsultasBanco;
using PostAtualizaStatus;
using Newtonsoft.Json;
using System.Security.Cryptography.X509Certificates;
using PatchProduto;
using System.Net.Http;
using PostPedVenda2;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Threading.Tasks.Dataflow;
using System.Linq;
using System.Text;
using System.Net;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PostGeraDocFin")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostGeraDocFin")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostGeraDocFin")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostGeraDocFin")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostGeraDocFin")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostGeraDocFin")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostGeraDocFin : IStepTask
    {
        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        // Obrigatório em tela ou não...
        [beew4y.BPA.Essential.Order(1)]
        public string Url { get; set; }


        [Input(PropertyType.String, "Base")]
        [Options("J_Silva", "J_Silva", "J_Silva", "J_Silva")]
        [Options("J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste", "J_Silva_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Base { get; set; }

        [Input(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Json { get; set; }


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

        [Output(PropertyType.Boolean, "TemErro")]
        [Translate(Idiom.English, "TemErro")]
        [Translate(Idiom.Portuguese, "TemErro")]
        [Translate(Idiom.Spanish, "TemErro")]
        public bool TemErro { get; set; } = false;

        [Output(PropertyType.Boolean, "SaidaErro")]
        [Translate(Idiom.English, "SaidaErro")]
        [Translate(Idiom.Portuguese, "SaidaErro")]
        [Translate(Idiom.Spanish, "SaidaErro")]
        public string SaidaErro { get; set; } = string.Empty;
        #endregion


        public void Execute(dynamic bo)
        {
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;
            Conexao conexao = new Conexao(Base);

            JsonEntrada jsonEntrada = JsonConvert.DeserializeObject<JsonEntrada>(Json);

            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    client.Timeout = TimeSpan.FromMinutes(5);

                    using (var sqlConnection = conexao.conectar())
                    using (var cmd = new SqlCommand())
                    {
                        cmd.Connection = sqlConnection;

                        // Definindo a data de execução inicial e final
                        DateTime dataAtual = DateTime.Now;
                        DateTime dataInicial = new DateTime(dataAtual.Year, dataAtual.Month, 1).AddMonths(-1);
                        DateTime dataFinal = new DateTime(dataAtual.Year, dataAtual.Month, 1).AddDays(-1);
                        cmd.CommandText = @"
                            SELECT 
                                C.EmpCod, 
                                C.VendCod, 
                                C.VendClasseCod, 
                                C.ParcDocFinDupNum,
                                V.EntCod, 
                                SUM(C.ValorComissao) AS SomaValorComissao, 
                                SUM(C.ValRetComissao) AS SomaValRetComissao
                            FROM 
                                VW_COMISSAO_JSILVA C
                                INNER JOIN Vendedor V ON C.VendCod = V.VendCod
                            WHERE 
                                C.ParcDocFinDataPag >= @dataInicial
                                AND C.ParcDocFinDataPag <= @dataFinal
                                AND C.ValorComissao > 0
                                AND C.EmpCod = '1.03'
                            GROUP BY 
                                C.EmpCod, 
                                C.VendCod, 
                                C.VendClasseCod, 
                                C.ParcDocFinDupNum,
                                V.EntCod";
                        cmd.Parameters.Add("@dataInicial", SqlDbType.Date).Value = dataInicial;
                        cmd.Parameters.Add("@dataFinal", SqlDbType.Date).Value = dataFinal;

                        List<ClassDocALVO> listaClassDocALVO = new List<ClassDocALVO>();

                        using (var retorno = cmd.ExecuteReader())
                        {
                            while (retorno.Read())
                            {
                                // Verifica se já existe um registro correspondente na lista
                                var existente = listaClassDocALVO
                                    .FirstOrDefault(x =>
                                        x.EmpCod == retorno["EmpCod"].ToString() &&
                                        x.VendCod == retorno["VendCod"].ToString() &&
                                        x.VendClasseCod == retorno["VendClasseCod"].ToString() &&
                                        x.EntCod == retorno["EntCod"].ToString());

                                if (existente == null)
                                {
                                    // Se não existir, cria um novo e adiciona à lista
                                    listaClassDocALVO.Add(new ClassDocALVO
                                    {
                                        EmpCod = retorno["EmpCod"].ToString(),
                                        VendCod = retorno["VendCod"].ToString(),
                                        VendClasseCod = retorno["VendClasseCod"].ToString(),
                                        EntCod = retorno["EntCod"].ToString(),
                                        SomaValorComissao = Math.Round(Convert.ToDouble(retorno["SomaValorComissao"]), 2),
                                        SomaValRetComissao = Math.Round(Convert.ToDouble(retorno["SomaValRetComissao"]), 2),
                                        ParcDocFinDupNums = $"{retorno["ParcDocFinDupNum"]}"  // Inicializa com o valor entre aspas simples
                                    });
                                }
                                else
                                {
                                    // Se já existir, atualiza os valores do registro existente
                                    existente.SomaValorComissao += Math.Round(Convert.ToDouble(retorno["SomaValorComissao"]), 2);
                                    existente.SomaValRetComissao += Math.Round(Convert.ToDouble(retorno["SomaValRetComissao"]), 2);

                                    // Atualiza a string com o novo valor de ParcDocFinDupNum, conforme o formato solicitado
                                    // Remove os parênteses e adiciona a vírgula corretamente
                                    if (existente.ParcDocFinDupNums.Length > 0)
                                    {
                                        // Se não for vazio, adiciona a vírgula entre os valores
                                        existente.ParcDocFinDupNums += $",{retorno["ParcDocFinDupNum"]}";
                                    }
                                    else
                                    {
                                        // Caso seja o primeiro valor, apenas inicializa com aspas simples
                                        existente.ParcDocFinDupNums = $"{retorno["ParcDocFinDupNum"]}";
                                    }
                                }
                            }

                        }

                        conexao.desconectar();

                       DateTime dataExecucao = DateTime.Now;


                        string dataExecucaoFormatada = dataExecucao.ToString("yyyy-MM-ddTHH:mm:ss");
                        List<(string ErroMensagem, object DadosDocumento, object Itemforeach)> listaErros = new List<(string, object, object)>();

                        foreach (var docALVO in listaClassDocALVO)
                        {
                            DateTime NovaDataVencimento;
                            string NovaDataVencimentoFomr;

                            // Define a nova data de vencimento
                            if (docALVO.VendClasseCod == "0000010" || docALVO.VendClasseCod == "0000011")
                            {
                                DateTime primeiroDiaProximoMes = new DateTime(dataExecucao.Year, dataExecucao.Month, 1).AddMonths(1);
                                NovaDataVencimento = new DateTime(primeiroDiaProximoMes.Year, primeiroDiaProximoMes.Month, 5);
                                NovaDataVencimentoFomr = NovaDataVencimento.ToString("yyyy-MM-ddTHH:mm:ss");
                            }
                            else
                            {
                                DateTime primeiroDiaProximoMes = new DateTime(dataExecucao.Year, dataExecucao.Month, 1).AddMonths(1);
                                NovaDataVencimento = new DateTime(primeiroDiaProximoMes.Year, primeiroDiaProximoMes.Month, 15);
                                NovaDataVencimentoFomr = NovaDataVencimento.ToString("yyyy-MM-ddTHH:mm:ss");
                            }

                            // Cria a lista de rateios
                            List<ListaGerarRateioDTO> rateios = new List<ListaGerarRateioDTO>();
                                // Adiciona o token Riosoft
                                client.DefaultRequestHeaders.Add("Riosoft-Token", jsonEntrada.Token);

                                rateios.Add(new ListaGerarRateioDTO
                                {
                                    CodigoEmpresaFilial = jsonEntrada.CodigoEmpresaFilial,
                                    CodigoClasseRecDesp = jsonEntrada.CodigoClasseRecDesp,
                                    CodigoCentroCtrl = jsonEntrada.CodigoCentroCtrl,
                                    Percentual = 100.0,
                                    Valor = docALVO.SomaValorComissao
                                });
                            
                            var docFin = new ClassDocFin
                            {
                                CodigoEmpresaFilial = docALVO.EmpCod,
                                Tipo = "PAG",
                                Observacao = $"Comissão referente aos documentos pagos entre o período de {dataInicial:dd/MM/yyyy} a {dataFinal:dd/MM/yyyy}.",
                                Projecao = "Não",
                                CodigoEntidade = docALVO.EntCod,
                                Especie = "COM",
                                Serie = docALVO.VendCod.Substring(docALVO.VendCod.Length - 3),
                                Numero = "CM-" + dataExecucao.ToString("ddMMyy") + "-" + docALVO.VendCod.Substring(docALVO.VendCod.Length - 3),
                                CodigoTipoPagRec = "0000003",
                                DataCompetencia = dataExecucaoFormatada,
                                DataEntrada = dataExecucaoFormatada,
                                DataEmissao = dataExecucaoFormatada,
                                DataEntrega = dataExecucaoFormatada,
                                DataPeriodoApuracao = dataExecucaoFormatada,
                                DataBaseVencimento = dataExecucaoFormatada,
                                ValorDocumento = docALVO.SomaValorComissao,
                                ValorConvertido = docALVO.SomaValorComissao,
                                ValorLiberado = docALVO.SomaValorComissao,
                                ListaGerarParcDocFinDTO = new List<ListaGerarParcDocFinDTO>
                                {
                                    new ListaGerarParcDocFinDTO
                                    {
                                        CodigoEmpresaFilial = docALVO.EmpCod,
                                        Sequencia = 1,
                                        ValorOriginal = docALVO.SomaValorComissao,
                                        Numero = "CM-" + dataExecucao.ToString("ddMMyy") + "-" +  docALVO.VendCod.Substring(docALVO.VendCod.Length - 3) ,
                                        UsuarioAprovacao = "RIOSOFT",
                                        Operacao = "I",
                                        DataHoraAprovacao = dataExecucaoFormatada,
                                        DataEmissao = dataExecucaoFormatada,
                                        DataVencimento = NovaDataVencimentoFomr
                                    }
                                },
                                ListaGerarClasseRecDespDTO = new List<ListaGerarClasseRecDespDTO>
                                        {
                                        new ListaGerarClasseRecDespDTO
                                        {
                                            CodigoEmpresaFilial = docALVO.EmpCod,
                                            CodigoClasseRecDesp =jsonEntrada.CodigoClasseRecDesp,
                                            Valor = docALVO.SomaValorComissao,
                                            ListaGerarRateioDTO = rateios
                                        }
                                      }
                            };

                            //Console.WriteLine($"ClassDocFin: {JsonConvert.SerializeObject(docFin, Formatting.Indented)}");

                            var jsonFinal = JsonConvert.SerializeObject(docFin, new JsonSerializerSettings
                            {
                                NullValueHandling = NullValueHandling.Ignore
                            });

                            string UrlCompleta = Dominio + Url;
                            var stringContent = new StringContent(jsonFinal, Encoding.UTF8, "application/json");

                            // Faz a requisição POST
                            var result = client.PostAsync(UrlCompleta, stringContent).Result;

                            // Lê o conteúdo da resposta
                            var content = result.Content.ReadAsStringAsync().Result;


                            // Verifica o StatusCode
                            if (result.StatusCode == HttpStatusCode.OK) // Status 200
                            {

                                dynamic resposta = JsonConvert.DeserializeObject(content);

                                // Verifica se contém a propriedade "ChaveGerada" 
                                if (resposta.ChaveGerada != null)
                                {
                                    //mudar para Chamada de Proc para Add as Parcelas 
                                    // Console.WriteLine($"Chave Gerada: {resposta.ChaveGerada}");
                                    string NovaChave = resposta.ChaveGerada;
                                    string dataInicialFormatada = dataInicial.ToString("yyyy-MM-dd");
                                    string dataFinalFormatada = dataFinal.ToString("yyyy-MM-dd");


                                    conexao.conectar();

                                    // Configura o comando
                                    cmd.CommandText = "User_InsereAtualiza_UParcDocFin";
                                    cmd.CommandType = CommandType.StoredProcedure;

                                    // Limpa os parâmetros anteriores
                                    cmd.Parameters.Clear();

                                    // Adiciona os parâmetros de entrada
                                    cmd.Parameters.AddWithValue("@EmpCod", docALVO.EmpCod);
                                    cmd.Parameters.AddWithValue("@Datainc", dataInicialFormatada);
                                    cmd.Parameters.AddWithValue("@DataFinal", dataFinalFormatada);
                                    cmd.Parameters.AddWithValue("@NovaChave", NovaChave);
                                    cmd.Parameters.AddWithValue("@VendCod", docALVO.VendCod);

                                    // Adiciona o parâmetro de saída
                                    var erroParam = new SqlParameter("@Erro", SqlDbType.VarChar, 255)
                                    {
                                        Direction = ParameterDirection.Output
                                    };
                                    cmd.Parameters.Add(erroParam);

                                    try
                                    {
                                        // Executa a procedure
                                        cmd.ExecuteNonQuery();

                                        // Captura o valor do parâmetro de saída
                                        string erroMensagem = erroParam.Value?.ToString() ?? string.Empty;

                                        // Valida se houve erro
                                        if (!string.IsNullOrEmpty(erroMensagem))
                                        {
                                            // Adiciona a mensagem de erro e o docALVO na lista
                                            listaErros.Add((erroMensagem, docALVO, docALVO));
                                            TemErro = true;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        // Em caso de exceção, registra o erro
                                        listaErros.Add((ex.Message, docALVO, docALVO));
                                        TemErro = true;
                                    }


                                }
                            }

                             


                            else
                            {
                                // Captura o erro e adiciona à lista de erros junto com os dados de docFin
                                string erroMensagem = $"Erro na requisição para EmpCod: {docALVO.EmpCod}, StatusCode: {(int)result.StatusCode}, Reason: {result.ReasonPhrase}";

                                // Captura a mensagem de erro do conteúdo se disponível
                                dynamic erroResposta = JsonConvert.DeserializeObject(content);

                                if (erroResposta.Mensagem != null)
                                {
                                    erroMensagem += $", Mensagem de erro: {erroResposta.Mensagem}";
                                }

                                // Adiciona a mensagem de erro e o docFin na lista
                                listaErros.Add((erroMensagem, docFin, docALVO));
                                TemErro = true;


                            }

                            // Remove o token dos headers para o próximo loop
                            client.DefaultRequestHeaders.Remove("Riosoft-Token");

                            // Limpa a classe criada para o próximo item
                            docFin = null;

                        }

                        Success = true;

                        if (listaErros.Count > 0)
                        {
                            // Serializa a lista de erros para SaidaErro
                            SaidaErro = JsonConvert.SerializeObject(listaErros.Select(e => new
                            {
                                ErroMensagem = e.ErroMensagem,
                                DadosDocumento = e.DadosDocumento,
                                Itemforeach = e.Itemforeach
                            }), Formatting.Indented);

                            Result = "Processo concluído com erros. Verifique SaidaErro para mais detalhes.";
                        }
                        else
                        {
                            SaidaErro = null; // ou "[]"  lista vazia
                            Result = "Processo concluído sem erros.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
                Result = "Erro Critico";
                TemErro = true;
            }
            finally
            {
                conexao.desconectar();

            }
        }
    }
}
