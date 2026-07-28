using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using PostAtualizaStatus;
using Newtonsoft.Json;
using PostPedVenda2;
using System.Data.SqlClient;
using ClassAdicionarErro;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO PostAtualizaReservaCT")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO PostAtualizaReservaCT")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO PostAtualizaReservaCT")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO PostAtualizaReservaCT")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO PostAtualizaReservaCT")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO PostAtualizaReservaCT")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostAtualizaReservaCT : IStepTask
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
        public bool PossuiErro { get; set; }

    #endregion



    private bool _success;
        public void Execute(dynamic bo)
        {
            List<ClassJson> resultList = new List<ClassJson>();
            List<ClassErro> listaErroExecution = new List<ClassErro>(); // Lista para armazenar erros

            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conexao.conectar();
            
            try
            {
                //inicia validação com sucesso true 
               
                PossuiErro = false;

                cmd.CommandText = @"
                SELECT 
                    lc.empCod, 
                    lc.ProdCodEstr, 
                    MAX(lc.DataFinal) AS DataFinal, 
                    c.ContratoTipoVigencia, 
                    c.ContratoStat, 
                    C.ContratoNum, 
                    lc2.id, 
                    p.prodtipomidia,
                    C.OrcNum, 
                    PV.Pedvendanum
                FROM PROD_LOC_ARMAZ_VALID LC 
                INNER JOIN Contrato C ON LC.ORCNUM = C.OrcNum
                LEFT JOIN U_CONTRATO U ON C.Empcod = U.EmpCod AND C.contratonum = U.contratonum
                INNER JOIN produto p ON lc.prodcodestr = p.prodcodestr
                INNER JOIN parc_pag_contrato pc ON c.empcod = pc.empcod AND c.contratonum = pc.contratonum
                INNER JOIN ped_Venda pv ON pc.empcod = pv.empcod AND pc.pedvendanum = pv.pedvendanum
                INNER JOIN ped_venda_nota_fiscal pnf ON pv.empcod = pnf.empcod AND pv.pedvendanum = pnf.pedvendanum
                INNER JOIN nota_fiscal nf ON pnf.empcod = nf.empcod AND pnf.nfnum = nf.nfnum AND pnf.ctrldfmodform = nf.ctrldfmodform AND pnf.ctrldfserie = nf.ctrldfserie 
                INNER JOIN PROD_LOC_ARMAZ_VALID LC2 ON lc.empcod = lc2.empcod AND lc.ProdCodEstr = lc2.ProdCodEstr
                WHERE 
                    c.ContratoTipoVigencia = 'Indeterminada' 
                    AND c.ContratoPagRec = 'REC'
                    AND CONVERT(date, nf.nfdataemis) BETWEEN DATEFROMPARTS(YEAR(DATEADD(month, -1, GETDATE())), MONTH(DATEADD(month, -1, GETDATE())), 1) 
                    AND EOMONTH(DATEADD(month, -1, GETDATE()))
                    AND ISNULL(u.USERDataAtualizacaoReserv, '') = '' 
                    AND pv.statpedvendacod NOT IN ('14')
                GROUP BY 
                    lc.empCod, 
                    lc.ProdCodEstr, 
                    c.ContratoTipoVigencia, 
                    c.ContratoStat, 
                    C.ContratoNum, 
                    p.prodtipomidia, 
                    lc2.id, 
                    lc2.DataFinal,
                    C.OrcNum, 
                    PV.Pedvendanum
                 HAVING lc2.DataFinal = MAX(lc.DataFinal)";

               using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var listaTemp = new ClassJson
                        {
                            EmpCod = reader["empCod"].ToString(),
                            ProdCodEstr = reader["ProdCodEstr"].ToString(),
                            DataFinal = Convert.ToDateTime(reader["DataFinal"]),
                            ContratoTipoVigencia = reader["ContratoTipoVigencia"].ToString(),
                            ContratoStat = reader["ContratoStat"].ToString(),
                            ContratoNum = reader["ContratoNum"].ToString(),
                            Id = Convert.ToInt32(reader["id"]),
                            prodTipoMidia = reader["prodtipomidia"].ToString(),
                            Orcnum = reader["OrcNum"].ToString(),
                            Pedvendanum = reader["Pedvendanum"].ToString()
                        };

                        resultList.Add(listaTemp);
                    }
                }

                 foreach (var Item in resultList)
                {
                    try
                    {
                        if (Item.prodTipoMidia == "Outdoor" || Item.prodTipoMidia == "Relógio")
                        {
                            try
                            {
                                // Seleção do LOC_ARMAZ_VALID baseado na nova data de fim
                                DateTime novaDataFim = Item.DataFinal.AddDays(14); // DataFinal + 14 dias

                                conexao.desconectar();
                                SqlCommand cmdSelect = new SqlCommand();
                                cmdSelect.Connection = conexao.conectar();
                                cmdSelect.CommandText = @"
                                    SELECT * 
                                    FROM LOC_ARMAZ_VALID 
                                    WHERE LocArmazValidDataFim = @novaDataFim";
                                cmdSelect.Parameters.AddWithValue("@novaDataFim", novaDataFim);

                                using (SqlDataReader readerLocArmaz = cmdSelect.ExecuteReader())
                                {
                                    if (readerLocArmaz.Read())
                                    {
                                        string locArmazCodEstr = readerLocArmaz["LocArmazCodEstr"].ToString();

                                        try
                                        {
                                            // Realiza o insert em PROD_LOC_ARMAZ_VALID

                                            conexao.desconectar();
                                            SqlCommand cmdInsert = new SqlCommand();
                                            cmdInsert.Connection = conexao.conectar();
                                            cmdInsert.CommandText = @"
                                            INSERT INTO [dbo].[PROD_LOC_ARMAZ_VALID]
                                            ([LocArmazCodEstr], [ProdCodEstr], [DataInicial], [DataFinal], [EmpCod], [ORCNUM], [PEDVENDANUM])
                                            VALUES
                                            (@LocArmazCodEstr, @ProdCodEstr, @DataInicial, @DataFinal, @EmpCod, @ORCNUM, @PEDVENDANUM)";
                                            cmdInsert.Parameters.AddWithValue("@LocArmazCodEstr", locArmazCodEstr);
                                            cmdInsert.Parameters.AddWithValue("@ProdCodEstr", Item.ProdCodEstr);
                                            cmdInsert.Parameters.AddWithValue("@DataInicial", Item.DataFinal.AddDays(1));
                                            cmdInsert.Parameters.AddWithValue("@DataFinal", novaDataFim);
                                            cmdInsert.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                            cmdInsert.Parameters.AddWithValue("@ORCNUM", Item.Orcnum);
                                            cmdInsert.Parameters.AddWithValue("@PEDVENDANUM", Item.Pedvendanum);

                                            int rowsAffected = cmdInsert.ExecuteNonQuery();
                                            if (rowsAffected > 0)
                                            {
                                                try
                                                {
                                                    // Sucesso no insert, realiza o update em U_CONTRATO

                                                    conexao.desconectar();
                                                    SqlCommand updateContratoA = new SqlCommand();
                                                    updateContratoA.Connection = conexao.conectar();
                                                    updateContratoA.CommandText = @"UPDATE U_CONTRATO
                                                    SET USERDataAtualizacaoReserv = GETDATE()
                                                    WHERE EmpCod = @EmpCod AND CONTRATONUM = @ContratoNum";
                                                    updateContratoA.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                                    updateContratoA.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);
                                                    updateContratoA.ExecuteNonQuery();
                                                }
                                                catch (Exception ex)
                                                {
                                                    // Captura o erro do update e adiciona à lista de erros usando a classe AdicionarErro
                                                    AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Erro no update após o insert: " + ex.Message);
                                                    PossuiErro = _success;
                                                }
                                                
                                            }
                                            else
                                            {
                                                conexao.desconectar();
                                                SqlCommand updateContratoD = new SqlCommand();
                                                updateContratoD.Connection = conexao.conectar();
                                                updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                                updateContratoD.Parameters.AddWithValue("@MensagemErro", "Falha na primeira inserção.");
                                                updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                                updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                                updateContratoD.ExecuteNonQuery();

                                                AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Falha na primeira inserção.");
                                                PossuiErro = _success;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            conexao.desconectar();
                                            SqlCommand updateContratoD = new SqlCommand();
                                            updateContratoD.Connection = conexao.conectar();
                                            updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                            updateContratoD.Parameters.AddWithValue("@MensagemErro", "Erro ao realizar a primeira inserção: " + ex.Message);
                                            updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                            updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                            updateContratoD.ExecuteNonQuery();

                                            AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Erro ao realizar a primeira inserção: " + ex.Message);
                                            PossuiErro = _success;
                                        }

                                    }
                                    else
                                    {
                                        conexao.desconectar();
                                        SqlCommand updateContratoD = new SqlCommand();
                                        updateContratoD.Connection = conexao.conectar();
                                        updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                        updateContratoD.Parameters.AddWithValue("@MensagemErro", " Nenhum registro encontrado para a segunda data,  Data Inicial  do Local de Armazenagem prevista: " + Item.DataFinal.AddDays(15)); ;
                                        updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                        updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                        updateContratoD.ExecuteNonQuery();
                                        AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Nenhum registro encontrado para a Priemira data.");
                                        PossuiErro = _success;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                conexao.desconectar();
                                SqlCommand updateContratoD = new SqlCommand();
                                updateContratoD.Connection = conexao.conectar();
                                updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                updateContratoD.Parameters.AddWithValue("@MensagemErro", "Erro na primeira seleção do LOC_ARMAZ_VALID: " + ex.Message); ;
                                updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                updateContratoD.ExecuteNonQuery();

                                AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Erro na primeira seleção do LOC_ARMAZ_VALID: " + ex.Message);
                                PossuiErro = _success;
                            }

                            try
                            {
                                // Segunda inserção com nova data de fim segunda insert 
                                DateTime novaDataFimDois = Item.DataFinal.AddDays(28);
                                                                conexao.desconectar();
                                SqlCommand cmdSelectdois = new SqlCommand();
                                cmdSelectdois.Connection = conexao.conectar();
                                cmdSelectdois.CommandText = @"
                                    SELECT * 
                                    FROM LOC_ARMAZ_VALID 
                                    WHERE LocArmazValidDataFim = @novaDataFim";
                                cmdSelectdois.Parameters.AddWithValue("@novaDataFim", novaDataFimDois);

                                using (SqlDataReader readerLocArmazDois = cmdSelectdois.ExecuteReader())
                                {
                                    if (readerLocArmazDois.Read())
                                    {
                                        string locArmazCodEstrDois = readerLocArmazDois["LocArmazCodEstr"].ToString();

                                        try
                                        {
                                            conexao.desconectar();
                                            SqlCommand cmdInsertDois = new SqlCommand();
                                            cmdInsertDois.Connection = conexao.conectar();
                                            cmdInsertDois.CommandText = @"
                                            INSERT INTO [dbo].[PROD_LOC_ARMAZ_VALID]
                                            ([LocArmazCodEstr], [ProdCodEstr], [DataInicial], [DataFinal], [EmpCod], [ORCNUM], [PEDVENDANUM])
                                            VALUES
                                            (@LocArmazCodEstr, @ProdCodEstr, @DataInicial, @DataFinal, @EmpCod, @ORCNUM, @PEDVENDANUM)";
                                            cmdInsertDois.Parameters.AddWithValue("@LocArmazCodEstr", locArmazCodEstrDois);
                                            cmdInsertDois.Parameters.AddWithValue("@ProdCodEstr", Item.ProdCodEstr);
                                            cmdInsertDois.Parameters.AddWithValue("@DataInicial", Item.DataFinal.AddDays(15));
                                            cmdInsertDois.Parameters.AddWithValue("@DataFinal", novaDataFimDois);
                                            cmdInsertDois.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                            cmdInsertDois.Parameters.AddWithValue("@ORCNUM", Item.Orcnum);
                                            cmdInsertDois.Parameters.AddWithValue("@PEDVENDANUM", Item.Pedvendanum);

                                            int rowsAffectedDois = cmdInsertDois.ExecuteNonQuery();
                                            if (rowsAffectedDois > 0)
                                            {
                                                try
                                                {
                                                    conexao.desconectar();
                                                    SqlCommand updateContratoB = new SqlCommand();
                                                    updateContratoB.Connection = conexao.conectar();
                                                    updateContratoB.CommandText = @"UPDATE U_CONTRATO
                                                    SET USERDataAtualizacaoReserv = GETDATE()
                                                    WHERE EmpCod = @EmpCod AND CONTRATONUM = @ContratoNum";
                                                    updateContratoB.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                                    updateContratoB.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);
                                                    updateContratoB.ExecuteNonQuery();
                                                }
                                                catch (Exception ex)
                                                {
                                                    AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Erro no update após a segunda inserção: " + ex.Message);
                                                    PossuiErro = _success;
                                                }
                                            }
                                            else
                                            {
                                                conexao.desconectar();
                                                SqlCommand updateContratoD = new SqlCommand();
                                                updateContratoD.Connection = conexao.conectar();
                                                updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                                updateContratoD.Parameters.AddWithValue("@MensagemErro", "Falha na segunda inserção.");
                                                updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                                updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                                updateContratoD.ExecuteNonQuery();

                                              AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Falha na segunda inserção.");
                                                PossuiErro = _success;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            conexao.desconectar();
                                            SqlCommand updateContratoD = new SqlCommand();
                                            updateContratoD.Connection = conexao.conectar();
                                            updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                            updateContratoD.Parameters.AddWithValue("@MensagemErro", "Erro ao realizar a segunda inserção: " + ex.Message);
                                            updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                            updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                            updateContratoD.ExecuteNonQuery();

                                            AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Erro ao realizar a segunda inserção: " + ex.Message);
                                            PossuiErro = _success;
                                        }

                                    }
                                    else
                                    {
                                        conexao.desconectar();
                                        SqlCommand updateContratoD = new SqlCommand();
                                        updateContratoD.Connection = conexao.conectar();
                                        updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                        updateContratoD.Parameters.AddWithValue("@MensagemErro", " Nenhum registro encontrado para a segunda data,  Data Inicial  do Local de Armazenagem prevista: " + Item.DataFinal.AddDays(15)); ;
                                        updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                        updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                        updateContratoD.ExecuteNonQuery();
                                        AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Nenhum registro encontrado para a segunda data.");
                                        PossuiErro = _success;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                              
                                conexao.desconectar();
                                SqlCommand updateContratoD = new SqlCommand();
                                updateContratoD.Connection = conexao.conectar();
                                updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                                  SET USERMsgErroAtualizaReserv = @MensagemErro
                                                 WHERE EmpCod = @EmpCod
                                                  AND CONTRATONUM = @ContratoNum";

                                updateContratoD.Parameters.AddWithValue("@MensagemErro", "Erro na segunda seleção do LOC_ARMAZ_VALID: " + ex.Message); ;
                                updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                updateContratoD.ExecuteNonQuery();

                                AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Erro na segunda seleção do LOC_ARMAZ_VALID: " + ex.Message);
                                PossuiErro = _success;
                            }
                        }

                        else
                        {

                            conexao.desconectar();
                            SqlCommand upReserva = new SqlCommand();
                            upReserva.Connection = conexao.conectar();
                            upReserva.CommandText = @"UPDATE PROD_LOC_ARMAZ_VALID
                                SET DataFinal = @DataFinal
                                WHERE id = @Id
                                AND EmpCod = @EmpCod
                                AND ProdCodEstr = @ProdCodEstr";

                            DateTime novaDataFinal = Item.DataFinal.AddMonths(1);
                            upReserva.Parameters.AddWithValue("@DataFinal", novaDataFinal);
                            upReserva.Parameters.AddWithValue("@Id", Item.Id);
                            upReserva.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                            upReserva.Parameters.AddWithValue("@ProdCodEstr", Item.ProdCodEstr);

                            try
                            {
                                int rowsAffected = upReserva.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    try
                                    {
                                        
                                        conexao.desconectar();
                                        SqlCommand updateContratoC = new SqlCommand();
                                        updateContratoC.Connection = conexao.conectar();
                                        updateContratoC.CommandText = @"UPDATE U_CONTRATO
                                        SET USERDataAtualizacaoReserv = GETDATE()
                                        WHERE EmpCod = @EmpCod
                                        AND CONTRATONUM = @ContratoNum";
                                        updateContratoC.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                        updateContratoC.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);
                                        updateContratoC.ExecuteNonQuery();
                                    }
                                    catch (Exception ex)
                                    {
                                        AdicionarErro.adicionarErro(ref _success, listaErroExecution, Item, "Erro no update após o update da DataFinal: " + ex.Message);
                                        PossuiErro = _success;
                                    }
                                    
                                }
                                else
                                {

                                    conexao.desconectar();
                                    SqlCommand updateContratoD = new SqlCommand();
                                    updateContratoD.Connection = conexao.conectar();
                                    updateContratoD.CommandText = @"UPDATE U_CONTRATO
                                    SET USERMsgErroAtualizaReserv = @MensagemErro
                                    WHERE EmpCod = @EmpCod
                                    AND CONTRATONUM = @ContratoNum";

                                    updateContratoD.Parameters.AddWithValue("@MensagemErro", "Nenhuma linha atualizada para o item com ID: " + Item.Id);
                                    updateContratoD.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                    updateContratoD.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                    updateContratoD.ExecuteNonQuery();

                                    // Marca o sucesso como falso
                                    PossuiErro = true;

                                    // Adiciona o item à lista de erros
                                    listaErroExecution.Add(new ClassErro
                                    {
                                        EmpCod = Item.EmpCod,
                                        ProdCodEstr = Item.ProdCodEstr,
                                        DatafinalOriginal = Item.DataFinal,
                                        ContratoTipoVigencia = Item.ContratoTipoVigencia,
                                        ContratoStat = Item.ContratoStat,
                                        ContratoNum = Item.ContratoNum,
                                        Id = Item.Id,
                                        prodTipoMidia = Item.prodTipoMidia,
                                        MensagemErro = "Nenhuma linha atualizada para o item com ID: " + Item.Id
                                    });
                                }
                            }
                            catch (Exception ex)
                            {
                                PossuiErro = true; // Marca a execução como falha

                                // Atualiza a tabela com a mensagem de erro

                                conexao.desconectar();
                                SqlCommand updateContratoE = new SqlCommand();
                                updateContratoE.Connection = conexao.conectar();
                                updateContratoE.CommandText = @"UPDATE U_CONTRATO
                                SET USERMsgErroAtualizaReserv = @MensagemErro
                                WHERE EmpCod = @EmpCod
                                AND CONTRATONUM = @ContratoNum";

                                updateContratoE.Parameters.AddWithValue("@MensagemErro", ex.Message);
                                updateContratoE.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                                updateContratoE.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                                updateContratoE.ExecuteNonQuery();

                                // Adiciona o erro à lista
                                listaErroExecution.Add(new ClassErro
                                {
                                    EmpCod = Item.EmpCod,
                                    ProdCodEstr = Item.ProdCodEstr,
                                    DatafinalOriginal = Item.DataFinal,
                                    ContratoTipoVigencia = Item.ContratoTipoVigencia,
                                    ContratoStat = Item.ContratoStat,
                                    ContratoNum = Item.ContratoNum,
                                    Id = Item.Id,
                                    prodTipoMidia = Item.prodTipoMidia,
                                    MensagemErro = ex.Message
                                });
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        PossuiErro = true; // Marca a execução como falha

                        // Atualiza a tabela com a mensagem de erro

                        conexao.desconectar();
                        SqlCommand updateContratoF = new SqlCommand();
                        updateContratoF.Connection = conexao.conectar();
                        updateContratoF.CommandText = @"UPDATE U_CONTRATO
                            SET USERMsgErroAtualizaReserv = @MensagemErro
                            WHERE EmpCod = @EmpCod
                            AND CONTRATONUM = @ContratoNum";

                        updateContratoF.Parameters.AddWithValue("@MensagemErro", ex.Message);
                        updateContratoF.Parameters.AddWithValue("@EmpCod", Item.EmpCod);
                        updateContratoF.Parameters.AddWithValue("@ContratoNum", Item.ContratoNum);

                        updateContratoF.ExecuteNonQuery();

                        // Adiciona o erro à lista
                        listaErroExecution.Add(new ClassErro
                        {
                            EmpCod = Item.EmpCod,
                            ProdCodEstr = Item.ProdCodEstr,
                            DatafinalOriginal = Item.DataFinal,
                            ContratoTipoVigencia = Item.ContratoTipoVigencia,
                            ContratoStat = Item.ContratoStat,
                            ContratoNum = Item.ContratoNum,
                            Id = Item.Id,
                            prodTipoMidia = Item.prodTipoMidia,
                            MensagemErro = ex.Message
                        });

                    }
                }
                 
                if (PossuiErro)
                {
                    Message = "Falhas ocorreram durante a execução.";
                    Result = JsonConvert.SerializeObject(listaErroExecution);
                }
                else
                {
                    Message = "Execução concluída com sucesso.";
                    Result = "Nenhum erro encontrado.";
                }
                Console.WriteLine(Message);
                Console.WriteLine(Result);
                Console.WriteLine(Success);
                Console.WriteLine(PossuiErro);
            }

            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
                PossuiErro = true;


            }
            finally
            {
                conexao.desconectar();
            }
        }
    }
}
    
