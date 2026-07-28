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
using System.Text.Json;



namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO BuscaDadosOS")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO BuscaDadosOS")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO BuscaDadosOS")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO BuscaDadosOS")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO BuscaDadosOS")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO BuscaDadosOS")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class BuscaDadosOS : IStepTask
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


        [Input(PropertyType.String, "JsonDadosEntrada")]
        [Translate(Idiom.English, "JsonDadosEntrada")]
        [Translate(Idiom.Portuguese, "JsonDadosEntrada")]
        [Translate(Idiom.Spanish, "JsonDadosEntrada")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string JsonDadosEntrada { get; set; }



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

        [Output(PropertyType.Object, "Dados")]
        [Translate(Idiom.English, "Dados")]
        [Translate(Idiom.Portuguese, "Dados")]
        [Translate(Idiom.Spanish, "Dados")]
        public object Dados { get; set; }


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
                JsonEntrada dados = JsonConvert.DeserializeObject<JsonEntrada>(JsonDadosEntrada);


                try
                {
                    conexao.desconectar();
                    cmd.Connection = conexao.conectar();

                    // Use somente CommandType.Text, pois estamos executando um SELECT.
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = $@"SELECT
                                ISNULL(E.EntNomeFant, E.EntNome) AS NomeCliente,
                                OT.TipoOrdServNome AS Tipo,
                                LC.CCTRLLOCFACEENDERCEP AS CepLoc,
                                LC.TIPOLOGRADABREV 
                                  + ' ' + LC.CCTRLLOCFACEENT 
                                  + ' N. ' + LC.CCTRLLOCFACEENDERNO AS EndLoc,
                                LC.CCTRLLOCFACEENDERBAIR AS BairroLoc,
                                LC.CCTRLLOCFACEENDERCOMP AS CompLoc,
                                C.CidNome AS CidadeLoc,
                                R.RegNome AS RegiaoLoc,
                                P.ProdTipoMidia AS TipoMidia,
                                O.ORDSERVTEXTO AS DescComp,
                                P.ProdCodAlt AS CODALT,
                                F.FuncApelido AS USUBEE,
                                F.TurmaCod AS CODRESP,
                                F.UsuCod AS USUALVO,
                                ISNULL(FT.FotoOrdServSeq, 0) AS SEQFOT
                            FROM ORD_SERV O
                            INNER JOIN ENTIDADE E
                                ON E.EntCod = O.EntCod
                            INNER JOIN TIPO_ORD_SERV OT
                                ON OT.TipoOrdServCod = O.TipoOrdServCod
                            LEFT JOIN CENTRO_CTRL_LOCAL_FACE_PROD PC
                                ON PC.ProdCodEstr = O.ProdCodEstr
                            LEFT JOIN CENTRO_CTRL_LOCAL_FACE LC
                                ON LC.CCtrlCodEstr = PC.CCtrlCodEstr
                            INNER JOIN CENTRO_CTRL_LOCAL CCL
                                ON CCL.CCtrlCodEstr = PC.CCtrlCodEstr
                            LEFT JOIN CIDADE C
                                ON C.CidCod = LC.CidCod
                            LEFT JOIN REGIAO R
                                ON R.RegCodEstr = CCL.RegCodEstr
                            INNER JOIN PRODUTO P
                                ON P.ProdCodEstr = O.ProdCodEstr
                            INNER JOIN FUNCIONARIO F 
                                ON O.FUNCCOD = F.FUNCCOD
                            OUTER APPLY (
                                SELECT TOP 1 FotoOrdServSeq
                                FROM FOTO_ORD_SERV FT
                                WHERE FT.OrdServNum = O.OrdServNum
                                ORDER BY FT.FotoOrdServSeq DESC
                            ) AS FT
                              WHERE O.OrdServNum = @OrdServNum
                              AND O.EmpCod     = @VEmpCod;
                            ";

                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@VEmpCod", dados.EmpresaCod);
                    cmd.Parameters.AddWithValue("@OrdServNum", dados.OrdServNum);

                    OrdemServicoInfo ordemInfo = null;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ordemInfo = new OrdemServicoInfo
                            {
                                NomeCliente = reader["NomeCliente"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                Tipo = reader["Tipo"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                CepLoc = reader["CepLoc"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                EndLoc = reader["EndLoc"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                BairroLoc = reader["BairroLoc"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                CompLoc = reader["CompLoc"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                CidadeLoc = reader["CidadeLoc"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                RegiaoLoc = reader["RegiaoLoc"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                TipoMidia = reader["TipoMidia"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                CodAlt = reader["CodAlt"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                UsuBee = reader["UsuBee"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                CodResp = reader["CodResp"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                UsuAlvo = reader["UsuAlvo"]?.ToString() ?? "Erro 333 - Dados não localizados",
                                DescComp = string.IsNullOrWhiteSpace(reader["DescComp"]?.ToString())
                                    ? "Sem Descrição do serviço informada"
                                    : reader["DescComp"].ToString(),
                                SeqFoto = reader["SEQFOT"]?.ToString() ?? "0",
                            };
                        }
                    }
                    Dados = ordemInfo;

                    //////Demonstra Json
                    //// Criação do wrapper
                    //var wrapper = new { dado = new[] { ordemInfo } };

                    //// Serialização usando System.Text.Json sem ambiguidade
                    //string jsonOutput = System.Text.Json.JsonSerializer.Serialize(wrapper, new System.Text.Json.JsonSerializerOptions
                    //{
                    //    WriteIndented = true
                    //});

                    //// Exibe o resultado
                    //Console.WriteLine(jsonOutput);
                }
                catch (Exception ex)
                {
                    var msgErro = $"Erro na execução do Select: {ex.Message}";
                    LogProcesso.AdicionarLog("Erro na busca de dados de Produtos", msgErro);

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

