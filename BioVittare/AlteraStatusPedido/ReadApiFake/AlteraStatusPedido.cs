using beew4y.BPA.Essential;
using System;
using RestSharp;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using GetPedVendaAnyMarket2;
using Newtonsoft.Json;
using System.Dynamic;
using Newtonsoft.Json.Linq;
using ConexaoBC;
using System.Data.SqlClient;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "AlteraStatusPedido")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "AlteraStatusPedido")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "AlteraStatusPedido")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "AlteraStatusPedido")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "AlteraStatusPedido")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "AlteraStatusPedido")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class AlteraStatusPedido : IStepTask
    {


        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }

        [Input(PropertyType.String, "DadosEntrada")]
        [Translate(Idiom.English, "DadosEntrada")]
        [Translate(Idiom.Portuguese, "DadosEntrada")]
        [Translate(Idiom.Spanish, "DadosEntrada")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string DadosEntrada { get; set; }

        [Input(PropertyType.String, "SerieDestino")]
        [Translate(Idiom.English, "SerieDestino")]
        [Translate(Idiom.Portuguese, "SerieDestino")]
        [Translate(Idiom.Spanish, "SerieDestino")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string SerieDestino { get; set; }




        #region Outputs

        [Output(PropertyType.Boolean, "QTDRegistro")]
        [Translate(Idiom.English, "QTDRegistro")]
        [Translate(Idiom.Portuguese, "QTDRegistro")]
        [Translate(Idiom.Spanish, "QTDRegistro")]
        public Int64 QTDRegistro { get; set; } = 0;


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

        [Output(PropertyType.Boolean, "ReturnCode")]
        [Translate(Idiom.English, "ReturnCode")]
        [Translate(Idiom.Portuguese, "CodRetorno")]
        [Translate(Idiom.Spanish, "CodRetorno")]
        public object ReturnCode { get; set; } = string.Empty;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;


        [Output(PropertyType.Boolean, "AtualizouJB")]
        [Translate(Idiom.English, "AtualizouJB")]
        [Translate(Idiom.Portuguese, "AtualizouJB")]
        [Translate(Idiom.Spanish, "AtualizouJB")]
        public bool AtualizouJB { get; set; } = true;

        [Output(PropertyType.Boolean, "AtualizouRP")]
        [Translate(Idiom.English, "AtualizouRP")]
        [Translate(Idiom.Portuguese, "AtualizouRP")]
        [Translate(Idiom.Spanish, "AtualizouRP")]
        public bool AtualizouRP { get; set; } = true;



        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }
        #endregion
        public void Execute(dynamic bo)
        {


            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();

            // Inicializando a conexão
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();

            //Inicio Variavel 
            string dadosBusca = "";
            List<ResultadoPedido> resultado;


            string DadosparaUpdateRP = "";
            string DadosparaUpdateJB = "";

            try
            {
                try
                {

                    LogProcesso.AdicionarLog("Inicio de execução.",
                           $@"Tratamento do dado de entrada");
                    LogExec = LogProcesso;


                    //Prepara Dados
                    var dadosEntradaRaw = DadosEntrada
                        .Replace("{", "")
                        .Replace("}", "")
                        .Replace("\\n", "\n")
                        .Trim();

                    //Quebra dados 
                    List<string> dadosEntrada = dadosEntradaRaw
                        .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .ToList();


                    //CriaLista de Saida 
                    resultado = dadosEntrada
                    .Select(x => new ResultadoPedido
                    { Dado = x }).ToList();

                    foreach (var item in resultado)
                    {
                        item.Status = "99";
                    }


                    //Prepara String para o Select 
                    dadosBusca = string.Join(",", dadosEntrada.Select(x => $"'{x}'"));

                }
                catch (Exception ex)
                {
                    Success = false;
                    Message = $"Erro na atribuição dos dados de entrada. Erro crítico: {ex.Message}";

                    LogProcesso.AdicionarLog(
                        "Catch - Tratamento do dado de entrada.",
                        $@"Erro crítico no processo: {Message}"
                    );

                    LogExec = LogProcesso;

                    throw; // Repassa a exceção para o catch principal
                }




                LogProcesso.AdicionarLog("Inicio de execução.",
                  $@"Definição de Fluxo Base Status");
                LogExec = LogProcesso;


                // Altera para 2 - Inclsã F Certa 
                if (SerieDestino == "02InclusaoFCerta" && !string.IsNullOrWhiteSpace(dadosBusca))
                {

                    LogProcesso.AdicionarLog("Entrou em 02InclusaoFCerta .",
                           $@"Tratamento da Strig para Select ");
                    LogExec = LogProcesso;
                    try
                    {
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText =
                                $@" SELECT
                                    P.EMPCOD,
                                    P.PEDVENDANUM,
                                    E.ENTNOME,
                                    P.STATPEDVENDACOD,
                                    P.PEDVENDANUMPEDENT
                                FROM
                                    PED_VENDA P
                                    INNER JOIN ENTIDADE E ON E.ENTCOD = P.ENTCOD 
                                WHERE
                                    PEDVENDANUMPEDENT IN ({dadosBusca});";

                        cmd.Parameters.Clear();
                        //cmd.Parameters.AddWithValue("@dados", dadosBusca);


                        LogProcesso.AdicionarLog("Execução.", $@"Atribuição de Dados ao Classe de envio de  pedido");
                        LogExec = LogProcesso;

                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            var dadoEntrada = reader["PEDVENDANUMPEDENT"].ToString();

                            var item = resultado.FirstOrDefault(x => x.Dado == dadoEntrada);
                            if (item != null)
                            {
                                item.Empresa = reader["EMPCOD"].ToString();
                                item.Pedido = reader["PEDVENDANUM"].ToString();
                                item.Cliente = reader["ENTNOME"].ToString();
                                item.Status = reader["STATPEDVENDACOD"].ToString();
                            }
                        }

                        //var classInfAdicionais = new ClassInfAdicionais();
                        //classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(DadosEntrada);
                        LogProcesso.AdicionarLog("Sainda  de Select .",
                            $@"lista {resultado}");
                        LogExec = LogProcesso;

                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        Message = $"Erro na Busca - {ex.Message}";

                        LogProcesso.AdicionarLog(
                            "Catch - Saida de erro  -  Busca  - 02InclusaoFCerta .",
                            $@"Erro no processo: {Message}"
                        );

                        LogExec = LogProcesso;

                        throw; // Repassa a exceção para o catch principal
                    }
                    finally
                    {
                        conexao.desconectar();
                    }


                    try
                    {
                        LogProcesso.AdicionarLog
                        ("Entrada Update  - 02InclusaoFCerta .", $@"Entrou no fluxo");
                        LogExec = LogProcesso;

                        var pedidosRP = new List<string>();
                        var pedidosJB = new List<string>();

                        var statusValidos = new HashSet<string> { "01" }; //{ "01", "02", "04", "05" };

                        foreach (var item in resultado)
                        {
                            // Status não informado
                            if (string.IsNullOrWhiteSpace(item.Status))
                            {
                                item.EntrouAtulizacao = false;
                                item.Motivo = "Status não informado";
                                continue;
                            }

                            // Status válidos para atualização
                            if (statusValidos.Contains(item.Status))
                            {
                                if (!string.IsNullOrWhiteSpace(item.Pedido))
                                {
                                    item.EntrouAtulizacao = true;
                                    item.Motivo = string.Empty;

                                    if (item.Empresa == "1.01")
                                    {
                                        pedidosRP.Add(item.Pedido);
                                    }
                                    else if (item.Empresa == "1.02")
                                    {
                                        pedidosJB.Add(item.Pedido);
                                    }
                                }
                                else
                                {
                                    item.EntrouAtulizacao = false;
                                    item.Motivo = "Pedido não informado";
                                }

                                continue;
                            }

                            // Status fora da regra de atualização
                            item.EntrouAtulizacao = false;

                            switch (item.Status)
                            {
                                case "07":
                                case "08":
                                    item.Motivo = "Pedido já faturado ou pronto para faturar";
                                    break;

                                case "03":
                                case "06":
                                    item.Motivo = "Pedido com pendência";
                                    break;

                                case "99":
                                    item.Motivo = "Pedido não encontrado no Alvo";
                                    break;

                                default:
                                    item.Motivo = "Pedido fora da regra para atualização";
                                    break;
                            }
                        }

                        DadosparaUpdateRP = string.Join(",", pedidosRP.Select(x => $"'{x}'"));

                        DadosparaUpdateJB = string.Join(",", pedidosJB.Select(x => $"'{x}'"));

                        LogProcesso.AdicionarLog(
                                   "Apos a atribuição da variavel DadosparaUpdateRP.",
                                   $"Pedidos para atualizar: {DadosparaUpdateRP}"
                               );

                        LogExec = LogProcesso;

                        LogProcesso.AdicionarLog(
                              "Apos a atribuição da variavel DadosparaUpdateJB.",
                              $"Pedidos para atualizar: {DadosparaUpdateJB}"
                          );

                        LogExec = LogProcesso;
                   

                        try
                        {
                            if (!string.IsNullOrWhiteSpace(DadosparaUpdateRP))
                            {
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = @$"
                                    UPDATE PED_VENDA
                                       SET STATPEDVENDACOD = '02'
                                     WHERE EMPCOD = '1.01'
                                       AND PEDVENDANUM IN ({DadosparaUpdateRP})";

                                cmd.Parameters.Clear();
                                //cmd.Parameters.AddWithValue("@numero", DadosparaUpdateRP);

                                int linhasAfetadas = cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog(
                                    "Atualização dos campos da nota fiscal.",
                                    $"Update RP executado com sucesso. Linhas afetadas: {linhasAfetadas}"
                                );

                                LogExec = LogProcesso;
                            }
                        }
                        catch (Exception ex)
                        {
                            AtualizouRP = false;

                            LogProcesso.AdicionarLog(
                                "Erro na atualização RP.",
                                $@"Erro no UPDATE RP: {ex.Message}"
                            );

                            LogExec = LogProcesso;


                        }
                        finally
                        {
                            conexao.desconectar();
                        }

                        try
                        {
                            if (!string.IsNullOrWhiteSpace(DadosparaUpdateJB))
                            {
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = $@"
                                    UPDATE PED_VENDA
                                       SET STATPEDVENDACOD = '02'
                                     WHERE EMPCOD = '1.02'
                                       AND PEDVENDANUM IN ({DadosparaUpdateJB})";

                                cmd.Parameters.Clear();
                                //cmd.Parameters.AddWithValue("@numero", DadosparaUpdateJB);

                                int linhasAfetadas = cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog(
                                    "Atualização dos campos da nota fiscal.",
                                    $"Update JB executado com sucesso. Linhas afetadas: {linhasAfetadas}"
                                );

                                LogExec = LogProcesso;
                            }
                        }
                        catch (Exception ex)
                        {
                            AtualizouRP = false;

                            LogProcesso.AdicionarLog(
                                "Erro na atualização JB.",
                                $@"Erro no UPDATE JB: {ex.Message}"
                            );

                            LogExec = LogProcesso;


                        }
                        finally
                        {
                            conexao.desconectar();
                        }

                        Result = resultado;

                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        Message = $"Erro no Atualização  - {ex.Message}";

                        LogProcesso.AdicionarLog(
                            "Catch - Saida de erro  -  Atualização  - 02InclusaoFCerta .",
                            $@"Erro no processo: {Message}"
                        );

                        LogExec = LogProcesso;

                        throw; // Repassa a exceção para o catch principal
                    }
                }
                // Altera para 4 - Enviado Producao 
                if (SerieDestino == "04EnviadoProducao" && !string.IsNullOrWhiteSpace(dadosBusca))
                {

                    LogProcesso.AdicionarLog("Entrou em 04EnviadoProducao.",
                           $@"Tratamento da Strig para Select ");
                    LogExec = LogProcesso;
                    try
                    {
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText =
                                $@" SELECT
                                    P.EMPCOD,
                                    P.PEDVENDANUM,
                                    E.ENTNOME,
                                    P.STATPEDVENDACOD,
                                    P.PEDVENDANUMPEDENT
                                FROM
                                    PED_VENDA P
                                    INNER JOIN ENTIDADE E ON E.ENTCOD = P.ENTCOD 
                                WHERE
                                    PEDVENDANUMPEDENT IN ({dadosBusca});";

                        cmd.Parameters.Clear();
                        //cmd.Parameters.AddWithValue("@dados", dadosBusca);


                        LogProcesso.AdicionarLog("Execução.", $@"Atribuição de Dados ao Classe de envio de  pedido");
                        LogExec = LogProcesso;

                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            var dadoEntrada = reader["PEDVENDANUMPEDENT"].ToString();

                            var item = resultado.FirstOrDefault(x => x.Dado == dadoEntrada);
                            if (item != null)
                            {
                                item.Empresa = reader["EMPCOD"].ToString();
                                item.Pedido = reader["PEDVENDANUM"].ToString();
                                item.Cliente = reader["ENTNOME"].ToString();
                                item.Status = reader["STATPEDVENDACOD"].ToString();
                            }
                        }

                        //var classInfAdicionais = new ClassInfAdicionais();
                        //classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(DadosEntrada);
                        LogProcesso.AdicionarLog("Sainda  de Select .",
                            $@"lista {resultado}");
                        LogExec = LogProcesso;

                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        Message = $"Erro na Busca - {ex.Message}";

                        LogProcesso.AdicionarLog(
                            "Catch - Saida de erro  -  Busca  - 04EnviadoProducao.",
                            $@"Erro no processo: {Message}"
                        );

                        LogExec = LogProcesso;

                        throw; // Repassa a exceção para o catch principal
                    }
                    finally
                    {
                        conexao.desconectar();
                    }


                    try
                    {
                        LogProcesso.AdicionarLog
                        ("Entrada Update  - 04EnviadoProducao .", $@"Entrou no fluxo");
                        LogExec = LogProcesso;

                        var pedidosRP = new List<string>();
                        var pedidosJB = new List<string>();

                        var statusValidos = new HashSet<string> { "01" , "02" }; //{ "01", "02", "04", "05" };

                        foreach (var item in resultado)
                        {
                            // Status não informado
                            if (string.IsNullOrWhiteSpace(item.Status))
                            {
                                item.EntrouAtulizacao = false;
                                item.Motivo = "Status não informado";
                                continue;
                            }

                            // Status válidos para atualização
                            if (statusValidos.Contains(item.Status))
                            {
                                if (!string.IsNullOrWhiteSpace(item.Pedido))
                                {
                                    item.EntrouAtulizacao = true;
                                    item.Motivo = string.Empty;

                                    if (item.Empresa == "1.01")
                                    {
                                        pedidosRP.Add(item.Pedido);
                                    }
                                    else if (item.Empresa == "1.02")
                                    {
                                        pedidosJB.Add(item.Pedido);
                                    }
                                }
                                else
                                {
                                    item.EntrouAtulizacao = false;
                                    item.Motivo = "Pedido não informado";
                                }

                                continue;
                            }

                            // Status fora da regra de atualização
                            item.EntrouAtulizacao = false;

                            switch (item.Status)
                            {
                                case "07":
                                case "08":
                                    item.Motivo = "Pedido já faturado ou pronto para faturar";
                                    break;

                                case "03":
                                case "06":
                                    item.Motivo = "Pedido com pendência";
                                    break;

                                case "99":
                                    item.Motivo = "Pedido não encontrado no Alvo";
                                    break;

                                default:
                                    item.Motivo = "Pedido fora da regra para atualização";
                                    break;
                            }
                        }

                        DadosparaUpdateRP = string.Join(",", pedidosRP.Select(x => $"'{x}'"));

                        DadosparaUpdateJB = string.Join(",", pedidosJB.Select(x => $"'{x}'"));

                        try
                        {
                            if (!string.IsNullOrWhiteSpace(DadosparaUpdateRP))
                            {
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = @$"
                                    UPDATE PED_VENDA
                                       SET STATPEDVENDACOD = '04'
                                     WHERE EMPCOD = '1.01'
                                       AND PEDVENDANUM IN ({DadosparaUpdateRP})";

                                cmd.Parameters.Clear();
                                //cmd.Parameters.AddWithValue("@numero", DadosparaUpdateRP);

                                int linhasAfetadas = cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog(
                                    "Atualização dos campos da nota fiscal.",
                                    $"Update RP executado com sucesso. Linhas afetadas: {linhasAfetadas}"
                                );

                                LogExec = LogProcesso;
                            }
                        }
                        catch (Exception ex)
                        {
                            AtualizouRP = false;

                            LogProcesso.AdicionarLog(
                                "Erro na atualização RP.",
                                $@"Erro no UPDATE RP: {ex.Message}"
                            );

                            LogExec = LogProcesso;


                        }
                        finally
                        {
                            conexao.desconectar();
                        }

                        try
                        {
                            if (!string.IsNullOrWhiteSpace(DadosparaUpdateJB))
                            {
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = $@"
                                    UPDATE PED_VENDA
                                       SET STATPEDVENDACOD = '04'
                                     WHERE EMPCOD = '1.02'
                                       AND PEDVENDANUM IN ({DadosparaUpdateJB})";

                                cmd.Parameters.Clear();
                                //cmd.Parameters.AddWithValue("@numero", DadosparaUpdateJB);

                                int linhasAfetadas = cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog(
                                    "Atualização dos campos da nota fiscal.",
                                    $"Update JB executado com sucesso. Linhas afetadas: {linhasAfetadas}"
                                );

                                LogExec = LogProcesso;
                            }
                        }
                        catch (Exception ex)
                        {
                            AtualizouRP = false;

                            LogProcesso.AdicionarLog(
                                "Erro na atualização JB.",
                                $@"Erro no UPDATE JB: {ex.Message}"
                            );

                            LogExec = LogProcesso;


                        }
                        finally
                        {
                            conexao.desconectar();
                        }

                        Result = resultado;

                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        Message = $"Erro no Atualização  - {ex.Message}";

                        LogProcesso.AdicionarLog(
                            "Catch - Saida de erro  -  Atualização  - 04EnviadoProducao .",
                            $@"Erro no processo: {Message}"
                        );

                        LogExec = LogProcesso;

                        throw; // Repassa a exceção para o catch principal
                    }
                }
                // Altera para 05 – Liberado p/ Expedição
                if (SerieDestino == "05LiberadoPExpedicao" && !string.IsNullOrWhiteSpace(dadosBusca))
                {

                    LogProcesso.AdicionarLog("Entrou em 05LiberadoPExpedicao.",
                           $@"Tratamento da Strig para Select ");
                    LogExec = LogProcesso;
                    try
                    {
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText =
                                $@" SELECT
                                    P.EMPCOD,
                                    P.PEDVENDANUM,
                                    E.ENTNOME,
                                    P.STATPEDVENDACOD,
                                    P.PEDVENDANUMPEDENT
                                FROM
                                    PED_VENDA P
                                    INNER JOIN ENTIDADE E ON E.ENTCOD = P.ENTCOD 
                                WHERE
                                    PEDVENDANUMPEDENT IN ({dadosBusca});";

                        cmd.Parameters.Clear();
                        //cmd.Parameters.AddWithValue("@dados", dadosBusca);


                        LogProcesso.AdicionarLog("Execução.", $@"Atribuição de Dados ao Classe de envio de  pedido");
                        LogExec = LogProcesso;

                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            var dadoEntrada = reader["PEDVENDANUMPEDENT"].ToString();

                            var item = resultado.FirstOrDefault(x => x.Dado == dadoEntrada);
                            if (item != null)
                            {
                                item.Empresa = reader["EMPCOD"].ToString();
                                item.Pedido = reader["PEDVENDANUM"].ToString();
                                item.Cliente = reader["ENTNOME"].ToString();
                                item.Status = reader["STATPEDVENDACOD"].ToString();
                            }
                        }

                        //var classInfAdicionais = new ClassInfAdicionais();
                        //classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(DadosEntrada);
                        LogProcesso.AdicionarLog("Sainda  de Select .",
                            $@"lista {resultado}");
                        LogExec = LogProcesso;

                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        Message = $"Erro na Busca - {ex.Message}";

                        LogProcesso.AdicionarLog(
                            "Catch - Saida de erro  -  Busca  - 05LiberadoPExpedicao.",
                            $@"Erro no processo: {Message}"
                        );

                        LogExec = LogProcesso;

                        throw; // Repassa a exceção para o catch principal
                    }
                    finally
                    {
                        conexao.desconectar();
                    }


                    try
                    {
                        LogProcesso.AdicionarLog
                        ("Entrada Update  - 05LiberadoPExpedicao.", $@"Entrou no fluxo");
                        LogExec = LogProcesso;

                        var pedidosRP = new List<string>();
                        var pedidosJB = new List<string>();

                        var statusValidos = new HashSet<string> { "04" }; //{ "01", "02", "04", "05" };

                        foreach (var item in resultado)
                        {
                            // Status não informado
                            if (string.IsNullOrWhiteSpace(item.Status))
                            {
                                item.EntrouAtulizacao = false;
                                item.Motivo = "Status não informado";
                                continue;
                            }

                            // Status válidos para atualização
                            if (statusValidos.Contains(item.Status))
                            {
                                if (!string.IsNullOrWhiteSpace(item.Pedido))
                                {
                                    item.EntrouAtulizacao = true;
                                    item.Motivo = string.Empty;

                                    if (item.Empresa == "1.01")
                                    {
                                        pedidosRP.Add(item.Pedido);
                                    }
                                    else if (item.Empresa == "1.02")
                                    {
                                        pedidosJB.Add(item.Pedido);
                                    }
                                }
                                else
                                {
                                    item.EntrouAtulizacao = false;
                                    item.Motivo = "Pedido não informado";
                                }

                                continue;
                            }

                            // Status fora da regra de atualização
                            item.EntrouAtulizacao = false;

                            switch (item.Status)
                            {
                                case "07":
                                case "08":
                                    item.Motivo = "Pedido já faturado ou pronto para faturar";
                                    break;

                                case "03":
                                case "06":
                                    item.Motivo = "Pedido com pendência";
                                    break;

                                case "99":
                                    item.Motivo = "Pedido não encontrado no Alvo";
                                    break;

                                default:
                                    item.Motivo = "Pedido fora da regra para atualização";
                                    break;
                            }
                        }

                        DadosparaUpdateRP = string.Join(",", pedidosRP.Select(x => $"'{x}'"));

                        DadosparaUpdateJB = string.Join(",", pedidosJB.Select(x => $"'{x}'"));

                        try
                        {
                            if (!string.IsNullOrWhiteSpace(DadosparaUpdateRP))
                            {
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = @$"
                                    UPDATE PED_VENDA
                                       SET STATPEDVENDACOD = '05'
                                     WHERE EMPCOD = '1.01'
                                       AND PEDVENDANUM IN ({DadosparaUpdateRP})";

                                cmd.Parameters.Clear();
                                //cmd.Parameters.AddWithValue("@numero", DadosparaUpdateRP);

                                int linhasAfetadas = cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog(
                                    "Atualização dos campos.",
                                    $"Update RP executado com sucesso. Linhas afetadas: {linhasAfetadas}"
                                );

                                LogExec = LogProcesso;
                            }
                        }
                        catch (Exception ex)
                        {
                            AtualizouRP = false;

                            LogProcesso.AdicionarLog(
                                "Erro na atualização RP.",
                                $@"Erro no UPDATE RP: {ex.Message}"
                            );

                            LogExec = LogProcesso;


                        }
                        finally
                        {
                            conexao.desconectar();
                        }

                        try
                        {
                            if (!string.IsNullOrWhiteSpace(DadosparaUpdateJB))
                            {
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = $@"
                                    UPDATE PED_VENDA
                                       SET STATPEDVENDACOD = '05'
                                     WHERE EMPCOD = '1.02'
                                       AND PEDVENDANUM IN ({DadosparaUpdateJB})";

                                cmd.Parameters.Clear();
                                //cmd.Parameters.AddWithValue("@numero", DadosparaUpdateJB);

                                int linhasAfetadas = cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog(
                                    "Atualização dos campos.",
                                    $"Update JB executado com sucesso. Linhas afetadas: {linhasAfetadas}"
                                );

                                LogExec = LogProcesso;
                            }
                        }
                        catch (Exception ex)
                        {
                            AtualizouRP = false;

                            LogProcesso.AdicionarLog(
                                "Erro na atualização JB.",
                                $@"Erro no UPDATE JB: {ex.Message}"
                            );

                            LogExec = LogProcesso;


                        }
                        finally
                        {
                            conexao.desconectar();
                        }

                        Result = resultado;

                    }
                    catch (Exception ex)
                    {
                        Success = false;
                        Message = $"Erro no Atualização  - {ex.Message}";

                        LogProcesso.AdicionarLog(
                            "Catch - Saida de erro  -  Atualização  - 05LiberadoPExpedicao.",
                            $@"Erro no processo: {Message}"
                        );

                        LogExec = LogProcesso;

                        throw; // Repassa a exceção para o catch principal
                    }
                }

                // UTEIS  Demonstra linha que seram atualizadas 
                //foreach (var item in resultado)
                //{
                //    Console.WriteLine("--------------------------------------------------");
                //    Console.WriteLine("Dado: " + item.Dado);
                //    Console.WriteLine("Empresa: " + item.Empresa);
                //    Console.WriteLine("Pedido: " + item.Pedido);
                //    Console.WriteLine("Cliente: " + item.Cliente);
                //    Console.WriteLine("Status: " + item.Status);
                //    Console.WriteLine("EntrouAtulizacao: " + item.EntrouAtulizacao);
                //    Console.WriteLine("Motivo: " + item.Motivo);



                //}
            }

            catch (Exception ex)
            {
                Success = false;
                Message = $"Erro no catch principal. Erro crítico: {ex.Message}";


                LogProcesso.AdicionarLog("Cath Final- Erro Critico.",
                  $@"Erro Critico no processo : {Message} ");
                LogExec = LogProcesso;



            }
                ////Debag ver log em cw 
                //if (LogProcesso != null && LogProcesso.ItensLog != null && LogProcesso.ItensLog.Count > 0)
                //{
                //    foreach (var item in LogProcesso.ItensLog)
                //    {
                //        Console.WriteLine("--------------------------------------------------");
                //        Console.WriteLine("ID: " + item.Id);
                //        Console.WriteLine("Processo: " + item.Processo);
                //        Console.WriteLine("Descrição: " + item.Descrição);
                //    }
                //    Console.WriteLine("");
                //    Console.WriteLine("---------------- Saida Final de Variaveis ----------------");
                //    Console.WriteLine("Secess: " + Success);
                //    Console.WriteLine("Message: " + Message);


                //}
                //else
                //{
                //    Console.WriteLine("Nenhum log registrado no processo.");
                //}
            
        }
    }
}
