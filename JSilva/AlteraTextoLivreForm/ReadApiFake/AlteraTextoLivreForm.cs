using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using PostAtualizaStatus;
using Newtonsoft.Json;
using PostPedVenda2;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Diagnostics.Contracts;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Data;
using System.Collections;



namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO AlteraTextoLivreForm")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO AlteraTextoLivreForm")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO AlteraTextoLivreForm")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO AlteraTextoLivreForm")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO AlteraTextoLivreForm")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO AlteraTextoLivreForm")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class AlteraTextoLivreForm : IStepTask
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


        [Input(PropertyType.String, "JsonContrato")]
        [Translate(Idiom.English, "JsonContrato")]
        [Translate(Idiom.Portuguese, "JsonContrato")]
        [Translate(Idiom.Spanish, "JsonContrato")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string JsonContrato { get; set; }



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
        public string Message { get; set; }

        [Output(PropertyType.String, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Result")]
        [Translate(Idiom.Spanish, "Result")]
        public string Result { get; set; }

        [Output(PropertyType.Boolean, "PossuiErro")]
        [Translate(Idiom.English, "PossuiErro")]
        [Translate(Idiom.Portuguese, "PossuiErro")]
        [Translate(Idiom.Spanish, "PossuiErro")]
        public bool PossuiErro { get; set; } = false;

        //[Output(PropertyType.Object, "ListInclusao")]
        //[Translate(Idiom.English, "ListInclusao")]
        //[Translate(Idiom.Portuguese, "ListInclusao")]
        //[Translate(Idiom.Spanish, "ListInclusao")]
        //public object ListInclusao { get; set; }

        [Output(PropertyType.Object, "DadosCompl")]
        [Translate(Idiom.English, "DadosCompl")]
        [Translate(Idiom.Portuguese, "DadosCompl")]
        [Translate(Idiom.Spanish, "DadosCompl")]
        public object DadosCompl { get; set; }


        [Output(PropertyType.Object, "LogExec")]
        [Translate(Idiom.English, "LogExec")]
        [Translate(Idiom.Portuguese, "LogExec")]
        [Translate(Idiom.Spanish, "LogExec")]
        public object LogExec { get; set; }

        #endregion




        public void Execute(dynamic bo)
        {
            LogSaidaProcesso LogProcesso = new LogSaidaProcesso();
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();

            try
            {
                JsonEntrada dados = JsonConvert.DeserializeObject<JsonEntrada>(JsonContrato);

                try
                {

                    LogProcesso.AdicionarLog("Execução de insert",
                    $@"Início do processo com inclusão de segurança de dados do Item_PedVenda na U_PedVenda.");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"INSERT INTO U_PED_VENDA(EMPCOD, PEDVENDANUM)  
                                    SELECT P.EMPCOD, P.PEDVENDANUM  
                                    FROM PED_VENDA P  
                                    LEFT JOIN U_PED_VENDA U  
                                        ON P.EmpCod = U.EMPCOD  
                                        AND P.PedVendaNum = U.PedVendaNum  
                                    WHERE U.PedVendaNum IS NULL;";

                    cmd.ExecuteNonQuery();
                }



                catch (Exception ex) // Captura erros na configuração da conexão/comando
                {
                    string mensagemErro = "Erro na execução do insert de Contrato em U_PedVenda.";

                    LogProcesso.AdicionarLog(mensagemErro, ex.Message);
                    LogExec = LogProcesso;

                    throw new Exception("Erro no processo de inserção de contrato.", ex); // Mantém a rastreabilidade da exceção original
                }
                finally
                {
                    conexao.desconectar();
                }


                try
                {

                    LogProcesso.AdicionarLog("Execução de insert",
                    $@"Início do processo com inclusão de segurança de dados do Contrato na U_ITEM_PED_VENDA.");
                    LogExec = LogProcesso;

                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"
                                     INSERT INTO U_ITEM_PED_VENDA(EMPCOD, PEDVENDANUM,ITPEDVENDASEQ)  
                                     SELECT I.EMPCOD, I.PEDVENDANUM , I.ITPEDVENDASEQ 
                                     FROM ITEM_PED_VENDA I 
                                     LEFT JOIN U_ITEM_PED_VENDA U  
                                         ON I.EmpCod = U.EMPCOD   
                                                        AND I.PEDVENDANUM = U.PEDVENDANUM 
					                                    AND I.ITPEDVENDASEQ = U.ITPEDVENDASEQ
					                                    WHERE U.PEDVENDANUM IS NULL";

                    cmd.ExecuteNonQuery();
                }

                catch (Exception ex) // Captura erros na configuração da conexão/comando
                {
                    string mensagemErro = "Erro na execução do insert de pedido em U_ITEM_PED_VENDA.";

                    LogProcesso.AdicionarLog(mensagemErro, ex.Message);
                    LogExec = LogProcesso;

                    throw new Exception("Erro no processo de inserção de pedido.", ex); // Mantém a rastreabilidade da exceção original
                }
                finally
                {
                    conexao.desconectar();
                }

                try
                {
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    string dataInicialStr = dados.DataInicial;
                    string dataFinalStr = dados.DataFinal;

                    // Substitui "00" do dia por "01" para evitar erro no ParseExact
                    if (dataInicialStr.StartsWith("00/"))
                        dataInicialStr = "01/" + dataInicialStr.Substring(3);

                    if (dataFinalStr.StartsWith("00/"))
                        dataFinalStr = "01/" + dataFinalStr.Substring(3);

                    DateTime dataInicial = DateTime.ParseExact(dataInicialStr, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    DateTime dataFinal = DateTime.ParseExact(dataFinalStr, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                    DateTime dataIni = new DateTime(dataInicial.Year, dataInicial.Month, 1, 0, 0, 0); // 1º dia do mês à 00:00:00
                    DateTime dataFin = new DateTime(dataFinal.Year, dataFinal.Month, DateTime.DaysInMonth(dataFinal.Year, dataFinal.Month), 23, 59, 59, 999); // Último dia do mês às 23:59:59.999

                    // Exemplo: montar os parâmetros para o SQL
                    string contrato = dados.Contrato.PadLeft(9, '0'); // Ex: '000001182'


                    string dataIniSql = dataIni.ToString("yyyy-MM-dd");
                    string dataFinSql = dataFin.ToString("yyyy-MM-dd");



                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = $@" 	
                         Select 
                         T.PedVendaNum AS NUMERO ,
                         T.PEDVENDATEXTO AS TXTANTIGO


                         From ITEM_PED_VENDA I
                         INNER JOIN PED_VENDA P on P.EmpCod = I.EmpCod and P.PedVendaNum = I.PedVendaNum 
                         INNER JOIN U_PED_VENDA PU on P.EmpCod = PU.EmpCod and P.PedVendaNum = PU.PedVendaNum 
                         INNER JOIN TEXTO_PED_VENDA T on P.EmpCod = T.EmpCod And P.PedVendaNum = T.PedVendaNum
                         Where
                         I.EmpCod = '1.01'
                         And I.ItPedVendaProcNum = @Contrato
                         And PedVendaData >= @DataIni
                         And PedVendaData <= @DataFin ";

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Contrato", contrato);
                    cmd.Parameters.AddWithValue("@DataIni", dataIniSql);
                    cmd.Parameters.AddWithValue("@DataFin", dataFinSql);

                    List<TextoPedido> listaPedidos = new List<TextoPedido>();
                    string DadosSaida = "";

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {

                        //definição de data de processo 

                        DateTime dataExecucao = DateTime.Today; // ou DateTime.Now.Date, se quiser incluir a hora como 00:00:00




                        while (reader.Read())
                        {
                            string textoBase = reader["TXTANTIGO"]?.ToString() ?? string.Empty;
                            string pedNum = reader["NUMERO"]?.ToString();

                            listaPedidos.Add(new TextoPedido
                            {
                                TextoBase = textoBase,
                                PedNum = pedNum
                            });
                        }

                    }
                    foreach (var item in listaPedidos)
                    {
                        string textoBase = item.TextoBase;
                        string pedNum = item.PedNum;

                        string novoTexto = dados.FuncTexto == "concatenar"
                            ? textoBase + " - " + dados.TextoLivre
                            : dados.TextoLivre;

                        if (dados.FuncTexto == "concatenar")
                        {
                            try
                            {
                                LogProcesso.AdicionarLog("Execução de UPDATE para Tratamento de Texto Livre",
                                    "Iniciando execução | Tabela: TEXTO_PED_VENDA | Operação: concatenar");

                                LogExec = LogProcesso;
                                cmd.Connection = conexao.conectar();

                                cmd.CommandText = @"
                                UPDATE TEXTO_PED_VENDA
                                SET PedVendaTexto = @NovoTexto 
                                WHERE 
                                    EmpCod = '1.01' AND 
                                    PedVendaNum = @Pedvenda";


                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@NovoTexto", novoTexto);
                                cmd.Parameters.AddWithValue("@Pedvenda", pedNum);

                                LogProcesso.AdicionarLog("Parâmetros atribuídos ao UPDATE",
                                    $@"@NovoTexto: {novoTexto} | @Pedvenda: {pedNum} | @EmpCod: 1.01");

                                LogExec = LogProcesso;
                                cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog("UPDATE executado com sucesso",
                                    $@"Registro atualizado com sucesso | Tabela: TEXTO_PED_VENDA | @Pedvenda: {pedNum} | @EmpCod: 1.01");
                            }
                            catch (Exception ex)
                            {
                                PossuiErro = true;

                                LogProcesso.AdicionarLog("Erro ao executar UPDATE",
                                    $@"Falha na execução do UPDATE | Erro: {ex.Message} | Tabela: TEXTO_PED_VENDA | @Pedvenda: {pedNum} | @EmpCod: 1.01");

                                LogExec = LogProcesso;
                            }
                            finally
                            {
                                conexao.desconectar();
                            }
                        }
                        else
                        {
                            try
                            {
                                LogProcesso.AdicionarLog("Execução de UPDATE para Tratamento de Texto Livre",
                                    "Iniciando execução | Tabela: TEXTO_PED_VENDA | Operação: substituir");

                                LogExec = LogProcesso;
                                cmd.Connection = conexao.conectar();

                                cmd.CommandText = @"
                                    UPDATE TEXTO_PED_VENDA
                                    SET PedVendaTexto = @NovoTexto 
                                    WHERE 
                                        EmpCod = '1.01' AND 
                                        PedVendaNum = @Pedvenda";

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@NovoTexto", novoTexto);
                                cmd.Parameters.AddWithValue("@Pedvenda", pedNum);

                                LogProcesso.AdicionarLog("Parâmetros atribuídos ao UPDATE",
                                    $@"@NovoTexto: {novoTexto} | @Pedvenda: {pedNum} | @EmpCod: 1.01");

                                LogExec = LogProcesso;
                                cmd.ExecuteNonQuery();

                                LogProcesso.AdicionarLog("UPDATE executado com sucesso",
                                    $@"Registro atualizado com sucesso | Tabela: TEXTO_PED_VENDA | @Pedvenda: {pedNum} | @EmpCod: 1.01");
                            }
                            catch (Exception ex)
                            {
                                PossuiErro = true;

                                LogProcesso.AdicionarLog("Erro ao executar UPDATE",
                                    $@"Falha na execução do UPDATE | Erro: {ex.Message} | Tabela: TEXTO_PED_VENDA | @Pedvenda: {pedNum} | @EmpCod: 1.01");

                                LogExec = LogProcesso;
                            }
                            finally
                            {
                                conexao.desconectar();
                            }
                        }

                        DadosSaida += $"Numero Pedido: {pedNum} <br><br>" +
                                      $"Texto Antigo: {textoBase} <br>" +
                                      $"Novo Texto: {novoTexto} <br><br>";

                        try
                        {
                            LogProcesso.AdicionarLog("Execução de UPDATE para registrar alteração no pedido",
                                "Iniciando execução | Tabela: U_PED_VENDA | Operação: Atualização de dados de alteração");

                            LogExec = LogProcesso;
                            cmd.Connection = conexao.conectar();

                            cmd.CommandText = @"
                            UPDATE U_PED_VENDA
                            SET USERBPAIdAlteracaoTL = @BPAid,
                                USERalteraTextoLivre = @AlterUsu
                            WHERE 
                                EMPCOD = '1.01' AND 
                                PEDVENDANUM = @Pedvenda";

                            cmd.Parameters.Clear();

                            cmd.Parameters.AddWithValue("@BPAid", dados.BPAId);
                            cmd.Parameters.AddWithValue("@AlterUsu", dados.NameUsu + " - Contrato " + dados.Contrato + " - DataINI " + dataIni.ToString("dd/MM/yyyy") + " - DataFIM " + dataFin.ToString("dd/MM/yyyy") + " - Data Execução " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                            cmd.Parameters.AddWithValue("@Pedvenda", pedNum);

                            LogProcesso.AdicionarLog("Parâmetros atribuídos ao UPDATE",
                                $@"@BPAid: {dados.BPAId} | @AlterUsu: {dados.NameUsu} - Contrato {dados.Contrato} - DataINI {dataIni:dd/MM/yyyy} - DataFIM {dataFin:dd/MM/yyyy} - Execução: {DateTime.Now:dd/MM/yyyy HH:mm} | @Pedvenda: {pedNum} | @EmpCod: 1.01");

                            LogExec = LogProcesso;
                            cmd.ExecuteNonQuery();

                            LogProcesso.AdicionarLog("UPDATE executado com sucesso",
                                $@"Registro atualizado com sucesso | Tabela: U_PED_VENDA | Pedido: {pedNum} | Empresa: 1.01");
                        }
                        catch (Exception ex)
                        {
                            PossuiErro = true;

                            LogProcesso.AdicionarLog("Erro ao executar UPDATE",
                                $@"Falha na execução do UPDATE | Erro: {ex.Message} | Tabela: U_PED_VENDA | Pedido: {pedNum} | Empresa: 1.01");

                            LogExec = LogProcesso;
                        }
                        finally
                        {
                            conexao.desconectar();
                        }
                    }
                    DadosCompl = DadosSaida;
                    

                }


                
            catch (Exception ex)
            {
                var msgErro = $"Erro na execução do Update : {ex.Message}";
                LogProcesso.AdicionarLog("Erro na atualização Campo texto livre ", msgErro);

                LogExec = LogProcesso;
                PossuiErro = true;
                Success = false;
                Message = msgErro;

                // Relança a exceção para ser tratada pelo try principal
                throw;
            }
            finally
            {
                conexao.desconectar();
            }
        

            }
            catch (Exception ex)
            {
                LogProcesso.AdicionarLog("Erro Crítico", $"Erro fatal no processo: {ex.Message}");
                LogExec = LogProcesso;
                PossuiErro = true;
                Success = false;
                Message = $"Erro crítico - Detalhes: {ex.Message}";
            }
            finally
            {
                conexao.desconectar();
            }

        }
    }
}

