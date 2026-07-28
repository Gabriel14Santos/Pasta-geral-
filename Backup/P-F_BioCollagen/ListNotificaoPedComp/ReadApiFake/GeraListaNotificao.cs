using ALVOEmpISS2;
using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Newtonsoft.Json;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO GeraListaNotificao")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO GeraListaNotificao")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO GeraListaNotificao")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO GeraListaNotificao")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO GeraListaNotificao")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO GeraListaNotificao")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GeraListaNotificao : IStepTask
    {

        [Input(PropertyType.String, "Base")]
        [Options("P&F_ERP", "P&F_ERP", "P&F_ERP", "P&F_ERP")]
        [Options("P&F_ERP_Teste", "P&F_ERP_Teste", "P&F_ERP_Teste", "P&F_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Base { get; set; }

        [Input(PropertyType.String, "Empresa")]
        [Translate(Idiom.English, "Empresa")]
        [Translate(Idiom.Portuguese, "Empresa")]
        [Translate(Idiom.Spanish, "Empresa")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Empresa { get; set; }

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

        [Output(PropertyType.Boolean, "HaDados")]
        [Translate(Idiom.English, "HaDados")]
        [Translate(Idiom.Portuguese, "HaDados")]
        [Translate(Idiom.Spanish, "HaDados")]
        public bool HaDados { get; set; } = true;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;



        #endregion

        public void Execute(dynamic bo)

        {
            Conexao conexao = new Conexao(Base);
            DateTime dataExecucao = DateTime.Now;
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conexao.conectar();

                // Validação para os três primeiros dígitos do Cod , para identificar o grupo de produtos -- Solcitado pelo Valdir - WhatsApp 16/10/2024
                cmd.CommandText = @"                    SELECT 
                        P.PedCompNum,
                        U.USERDataNotificao,
                        U.USERDataCobranca, 
                        E.EntNome,
                        STRING_AGG(W.EntWebEMail, ';') AS EmailDaEntidade
                    FROM 
                        PED_COMP P 
                    INNER JOIN 
                        U_Ped_Comp U ON U.EmpCod = P.EmpCod AND U.PedCompNum = P.PedCompNum
                    INNER JOIN 
                        Entidade E ON P.EntCod = E.EntCod
                    INNER JOIN 
                        ENT_WEB W ON E.EntCod = W.EntCod 
                    INNER JOIN 
                        ITEM_PED_COMP I ON I.PedCompNum = P.PedCompNum
                    WHERE 
                        P.PedCompAprov IN ('Total', 'Parcial') 
                        AND P.PedCompStat IN ('Aberto', 'Pendente')
                        AND (U.USERDataNotificao IS NOT NULL OR U.USERDataNotificao != '')
                        AND P.EmpCod = @EmpCod
                        AND LEFT(I.ProdCodEstr, 3) = '001'    
                        AND (
                            (ISNULL(U.USERDataCobranca, '') = '' AND DATEADD(DAY, 1, CONVERT(DATE, U.USERDataNotificao)) <= CONVERT(DATE, GETDATE()))
                            OR
                            (ISNULL(U.USERDataCobranca, '') <> '' AND DATEADD(DAY, 10, CONVERT(DATE, U.USERDataCobranca)) <= CONVERT(DATE, GETDATE()))
                        )
                    GROUP BY 
                        P.PedCompNum, U.USERDataCobranca, U.USERDataNotificao, E.EntNome";

                // Definir parâmetros do comando
                cmd.Parameters.AddWithValue("@EmpCod", Empresa);

                SqlDataReader retorno = cmd.ExecuteReader();

                // Lista para armazenar os resultados
                List<dynamic> resultadoLista = new List<dynamic>();

                // Lendo os dados do SELECT e adicionando à lista
                while (retorno.Read())
                {
                  

                    // Verificação da USERDataNotificao
                    DateTime? userDataNotificao = retorno["USERDataNotificao"] != DBNull.Value
                        ? Convert.ToDateTime(retorno["USERDataNotificao"])
                        : (DateTime?)null;

                    // Verificação da USERDataCobranca
                    DateTime? userDataCobranca = retorno["USERDataCobranca"] != DBNull.Value
                        ? Convert.ToDateTime(retorno["USERDataCobranca"])
                        : (DateTime?)null;

                    var resultado = new
                    {
                        PedCompNum = retorno["PedCompNum"].ToString(),
                        USERDataNotificao = userDataNotificao.HasValue ? userDataNotificao.Value.ToString("yyyy-MM-dd") : null,
                        USERDataCobranca = userDataCobranca.HasValue ? userDataCobranca.Value.ToString("yyyy-MM-dd") : null,
                        EntNome = retorno["EntNome"].ToString(),
                        EmailDaEntidade = retorno["EmailDaEntidade"].ToString(),

                        PrimeiraNotificacao = userDataNotificao.HasValue &&
                                       (dataExecucao - userDataNotificao.Value).TotalDays >= 1 &&
                                       string.IsNullOrEmpty(retorno["USERDataCobranca"].ToString()),

                        NotificacaoCobranca = userDataCobranca.HasValue &&
                                       ( dataExecucao  - userDataCobranca.Value ) .TotalDays >= 10
                    };

                    // Adicionar à lista apenas se uma das duas validações for verdadeira
                    if (resultado.PrimeiraNotificacao || resultado.NotificacaoCobranca)
                    {
                        resultadoLista.Add(resultado);
                    }
                }
                  

                    // Verifica se há dados na lista
                    HaDados = resultadoLista.Count > 0;
                    Result = JsonConvert.SerializeObject(resultadoLista);

                // Fechar conexão
                conexao.desconectar();

                    // Se há dados, executar o UPDATE
                    if (HaDados)
                    {
                        using (SqlCommand updateCmd = new SqlCommand())
                        {
                            updateCmd.Connection = conexao.conectar();

                            // Montar os PedCompNum para o UPDATE
                            string pedCompNums = string.Join(",", resultadoLista.Select(r => $"'{r.PedCompNum}'"));

                            // Comando de UPDATE para os pedidos que estão na lista
                            updateCmd.CommandText = $@"
              UPDATE U_PED_COMP
              SET USERDataCobranca = @DataExecucao
              WHERE PedCompNum IN ({pedCompNums})
              AND EmpCod = @EmpCod";

                            // Adicionar parâmetros para DataExecucao e EmpCod
                            updateCmd.Parameters.AddWithValue("@DataExecucao", dataExecucao); // Assume que dataExecucao é um DateTime
                            updateCmd.Parameters.AddWithValue("@EmpCod", Empresa); // empCod deve ser uma variável com o código da empresa

                            // Executar o comando de UPDATE
                            updateCmd.ExecuteNonQuery();

                            // Fechar conexão
                            conexao.desconectar();
                        }
                    }
                    else
                    {
                        Message = "Não contem dados para execução";
                    }

                    
                
            }
            catch (Exception ex)
            {
                Success = false;
                Message = "Erro: " + ex.Message;
                Result = null; 
                HaDados = false;
            }
            finally
            {

                conexao.desconectar();
            }
        }
    }
}

