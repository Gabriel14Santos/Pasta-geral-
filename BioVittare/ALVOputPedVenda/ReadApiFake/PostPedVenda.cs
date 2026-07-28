//using ALVOgetPedVendaFilter2;
using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using ConexaoBC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.ComponentModel;
using GetProdMagenta;
using System.ComponentModel.Design;
using System.Text.RegularExpressions;
using System.Collections;
using System.Linq.Expressions;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [@Description(Idiom.English, "Inserting api ALVO postPedVenda")] //Objetivo do plugin em ingles
    [@Description(Idiom.Portuguese, "Inserindo api ALVO postPedVenda")] //Objetivo do plugin em portugues
    [@Description(Idiom.Spanish, "Inserirndo api ALVO postPedVenda")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postPedVenda")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postPedVenda")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postPedVenda")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostPedVenda : IStepTask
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

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Token { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public string Base { get; set; }



        [Input(PropertyType.String, "JsonInfAdicionais")]
        [Translate(Idiom.English, "JsonInfAdicionais")]
        [Translate(Idiom.Portuguese, "JsonInfAdicionais")]
        [Translate(Idiom.Spanish, "JsonInfAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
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

        [Output(PropertyType.String, "ErroFluxo")]
        [Translate(Idiom.English, "ErroFluxo")]
        [Translate(Idiom.Portuguese, "ErroFluxo")]
        [Translate(Idiom.Spanish, "ErroFluxo")]
        public string ErroFluxo { get; set; } = string.Empty;
        #endregion

        public void Execute(dynamic bo)
        {
            string natOperacao = "";
            string condPag = "";
            string ufALVO = "";
            string codigoVenda = "";
            string statusPedVenda = "";
            //  var classPedSite = new ClassPedSite();
            var classInfAdicionais = new ClassInfAdicionais();

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };

            try
            {
                using (var client = new HttpClient(httpClientHandler))
                {
                    client.Timeout = TimeSpan.FromMinutes(5);
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);

                    ClassAlvo classAlvo = new ClassAlvo();


                    classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonInfAdicionais);

                    // Pega a data de hoje
                    DateTime dataHoje = DateTime.Now;

                    // Formata a data no formato brasileiro (dd/MM/yyyy)
                    string data = dataHoje.ToString("dd/MM/yyyy", new CultureInfo("pt-BR"));

                    // Converte a data para o formato americano (MM/dd/yyyy)
                    string dataFormatadaEUA = dataHoje.ToString("MM/dd/yyyy", new CultureInfo("en-US"));

                    // Converte a data no formato americano de volta para DateTime
                    DateTime dataEntrega = DateTime.ParseExact(dataFormatadaEUA, "MM/dd/yyyy", new CultureInfo("en-US"));

                    classAlvo.Numero = "-1";
                    classAlvo.CodigoEntidade = classInfAdicionais.CODIGOENTIDADE;
                    classAlvo.NumeroPedidoEntidade = classInfAdicionais.CODIGO_GERAL;
                    classAlvo.OperacaoTipoFaturamento = "Normal";
                    if (classInfAdicionais.TIPOPJPF == "Física")
                    { classAlvo.NaturezaEntidade = "Consumidor"; }
                    else
                    { classAlvo.NaturezaEntidade = "Consumidor Contribuinte"; }
                    classAlvo.EspecieTipoFaturamento = "Nenhum";
                    classAlvo.PedidoRemessa = "Não";
                    classAlvo.NumeroPedidoReferencia = "-1";
                    classAlvo.CNPJUsuarioFinal = "";
                    classAlvo.NomeUsuarioFinal = "";

                    string Codtransp = classInfAdicionais.CODENTRANSDEFAULT;

                    Conexao conexao = new Conexao(Base);
                    SqlCommand cmd = new SqlCommand();

                    cmd.Connection = conexao.conectar();

                    //// Definir o comando SQL
                    cmd.CommandText = @"
                     select EntCod 
                    from  USER_FRETE_MAGENTO 
                    Where CodFrete = @Cod
                    ";

                    //// Adicionar o parâmetro EntCod ao comando
                    cmd.Parameters.AddWithValue("@Cod", classInfAdicionais.CODENTRANS);


                    // Abrir a conexão
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && reader["EntCod"] != DBNull.Value)
                        {
                            Codtransp = reader["EntCod"].ToString();
                        }
                    }
             


                    if (classInfAdicionais.CODENTRANS != "")
                    {
                        classAlvo.TransportadoraMesma = "Não";
                        classAlvo.CodigoEntidadeTransportadora = Codtransp;
                    }


                    conexao.desconectar();


                    // Carregar o código da Cidade
                    // Fazer busca da cidade via Select  com inner join para pegar o Estado 

              

                    cmd.Connection = conexao.conectar();

                    //// Definir o comando SQL
                    cmd.CommandText = @"
                        Select C.UfSigla  
                        from Entidade E 
                        Inner join CIDADE C on E.CidCod = C.CidCod
                       where EntCod = @EntCod
                    ";

                    //// Adicionar o parâmetro EntCod ao comando
                    cmd.Parameters.AddWithValue("@EntCod", classInfAdicionais.CODIGOENTIDADE);


                    // Abrir a conexão
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Obter o valor da coluna UfSigla e armazená-lo em ufALVO
                            ufALVO = reader["UfSigla"].ToString();
                        }
                    }
                    conexao.desconectar();

                    bool isSP = ufALVO == "SP";
                    bool isFisica = classInfAdicionais.TIPOPJPF == "Física";
                    bool isJuridica = classInfAdicionais.TIPOPJPF == "Jurídica";

                    if (isSP && isFisica)
                    {
                        natOperacao = "5.101.001";
                    }
                    else if (isSP && isJuridica)
                    {
                        natOperacao = "5.101.002";
                    }
                    else if (!isSP && isFisica)
                    {
                        natOperacao = "6.101.001";
                    }
                    else // não é SP e é Juridica
                    {
                        natOperacao = "6.101.002";
                    }
                    string natOperacaoBoni;
                    string natOperacaoServ;
                    if (isSP)
                    {
                        natOperacaoBoni = "5.910.001";
                        natOperacaoServ = "5.933";

                    }
                    else
                    {
                        natOperacaoBoni = "6.910.001";
                        natOperacaoServ = "6.933";
                    }



                    //natOperacao = (ufALVO == "SP") ? "5.949" : "6.949";
                    // Ver como fazer com o  Diogo   
                    //condPag = "0000003";
                    string CodIndEconomico = "0000001";
                    codigoVenda = "0000001";
                    //Ver como Fazer com Diofo 
                    statusPedVenda = "01";


                    string dataRecebida = classInfAdicionais.DATA; // Exemplo: "2024-11-13 07:00:00"

                    // Converter a string para um DateTime
                    DateTime dataConvertida = DateTime.Parse(dataRecebida);

                    // Formatar no padrão ISO 8601 ("2024-11-21T14:00:50")
                    string dataFormatada = dataConvertida.ToString("yyyy-MM-ddTHH:mm:ss");

                    //Ajusta DataUpadat para  hora brasil
                    dataConvertida = dataConvertida.AddHours(-3);

                    // Atribuir aos campos da classe alvo
                    classAlvo.CodigoStatPedVenda = statusPedVenda;
                    classAlvo.CodigoIndiceEconomico = CodIndEconomico;
                    classAlvo.CodigoTipoVenda = codigoVenda;

                    // Atribuir a data formatada (com o mesmo valor de `dataEntrega`)
                    classAlvo.DataEntrega = dataConvertida.AddDays(30);
                    classAlvo.DataPedido = dataConvertida;
                    classAlvo.DataCadastro = dataConvertida;
                    classAlvo.DataValidade = dataConvertida.AddDays(365);
                    classAlvo.DataBaseVencimentoParcela = dataConvertida;
                    classAlvo.DataCompetencia = dataConvertida;

                    //    classAlvo.TextoLivre = "";

                    classAlvo.StatusFrete = "Emitente";
                    classAlvo.ValorFrete = (float)((Convert.ToDecimal(classInfAdicionais.FRETE, CultureInfo.InvariantCulture)));
                    //classAlvo.ValorDescontoEspecial = MathF.Round(Math.Abs(Convert.ToSingle(classInfAdicionais.CUPOM, CultureInfo.InvariantCulture)), 4);


                    if (Codtransp == "0008005" &&
                       (ufALVO == "PR" || ufALVO == "MT" || ufALVO == "CE" || ufALVO == "SE" || ufALVO == "AM" || ufALVO == "PB"))
                    {
                        natOperacao = "6.101.003"; //Regra para Não gerar valor Financeiro 
                        natOperacaoBoni = "6.910.002";

                    }



                    classAlvo.CodigoNatOperacaoProduto = natOperacao;
                    classAlvo.CodigoNatOperacaoServico = natOperacaoServ;

                    if (classInfAdicionais.ENDFAT == "True") // verifica se há endereço de Faturamento 
                    {
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText = @"
                            select Top 1 EnderEntSeq 
                            from ENDER_ENT 
                            where EnderEntFaturam = 'Sim' 
                            and EntCod = @CodEntidade
                            ";

                        // Passar o valor do parâmetro CodEntidade
                        cmd.Parameters.AddWithValue("@CodEntidade", classInfAdicionais.CODIGOENTIDADE);

                        // Executar a consulta SQL
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Verifica se retornou algum resultado
                            if (reader.Read())
                            {
                                // Se houver resultado, atribui o valor de EnderEntSeq como int a classAlvo.SequenciaEnderecoFaturamento
                                classAlvo.SequenciaEnderecoFaturamento = Convert.ToInt32(reader["EnderEntSeq"]);
                            }

                            // Desconectar após a execução
                            conexao.desconectar();
                        }


                    }

                    //Seta Campos de usuario 

                    classAlvo.pedVendaUserFieldsObject = new pedVendaUserFieldsObject();
                    if (classInfAdicionais.EMPRESAPROCESSO == "JB")
                    { classAlvo.pedVendaUserFieldsObject.UserEmpresaProducao = "José Bonifácio"; }
                    else
                    { classAlvo.pedVendaUserFieldsObject.UserEmpresaProducao = "São José do Rio Preto"; }
                    classAlvo.pedVendaUserFieldsObject.UserDescEntrega = classInfAdicionais.DESCENTREGA;
                    classAlvo.pedVendaUserFieldsObject.UserMetPagamento = classInfAdicionais.METPAGAMENTO;
                    classAlvo.pedVendaUserFieldsObject.UsernomeEntrega = classInfAdicionais.NOMESHOP;
                    classAlvo.pedVendaUserFieldsObject.UserGuidBee = classInfAdicionais.GUID;
                    classAlvo.pedVendaUserFieldsObject.UserIDCotSmart = classInfAdicionais.entrega_obs;

                    //Inica itens 
                    classAlvo.Itens = new List<Itens>();


                    //Entrar no processo para pedido 

                    List<Itens> itens = new List<Itens>();

                    List<novosItens> itens2 = new List<novosItens>();
                    //Incializando saida 

                    bool ItemComErro = false;
                    string MensagemErroItem = "";
                    int seqItem = 0;
                    // Identificação de Desconto, Cupom e divisão de valores
                    float PartDescontoAjust;
                    int QuantItens = classInfAdicionais.OrderItems.Count;

                    // Convertendo o valor do cupom com cultura invariante e garantindo quatro casas decimais
                    float ValorDesconto = (float)Math.Round(Math.Abs(Convert.ToSingle(classInfAdicionais.CUPOM, CultureInfo.InvariantCulture)), 4);

                    // Calculando a parte do desconto por item com quatro casas decimais
                    float PartDesconto = (float)Math.Round(ValorDesconto / QuantItens, 4);

                    if (Math.Round(PartDesconto * QuantItens, 4) == ValorDesconto)
                    {
                        PartDescontoAjust = PartDesconto;
                    }
                    else
                    {
                        // Ajustando a última parcela para garantir que a soma bata exatamente com o valor do desconto
                        PartDescontoAjust = (float)Math.Round(PartDesconto + (ValorDesconto - (PartDesconto * QuantItens)), 4);
                    }

                    bool ErroAtribLote = false;
                    string ListadeItens = "";


                    foreach (var Produto in classInfAdicionais.OrderItems)
                    {
                        seqItem += 1;
                        string prodCodEstr = "";
                        string controlaLote = "";

                        bool EntraLote = false;

                        string Lote = "";
                        DateTime Datalote = DateTime.Now;

                        string Sku = Produto.Sku;
                        if (!string.IsNullOrEmpty(Produto.Sabor) && Produto.Sku.Contains("-"))
                        {
                            // Remove espaços em branco extras
                            string[] partesSku = Produto.Sku.Trim().Split('-');

                            Sku = partesSku[1];  // Atribui a terceira parte ao Sku
                        }
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText = $@"
                                        DECLARE @SkuParam VARCHAR(50) = @Sku;
									
                                    
                                            SELECT ProdCodEstr , ProdCtrlEstqLote
                                            FROM Produto P
                                             WHERE 
                                                P.ProdCodAlt = @SkuParam";

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@Sku", Sku);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                prodCodEstr = reader["ProdCodEstr"]?.ToString() ?? "";

                                controlaLote = reader["ProdCtrlEstqLote"]?.ToString()?.ToUpper() ?? "NAO";

                            }
                        }

                        conexao.desconectar();



                        if (prodCodEstr == "")
                        {




                            GetMagentaProd produtoApi = new GetMagentaProd();
                            // Chama o método BuscarProdutoPorsku corretamente a partir da instância produtoApi
                            ResultadoProcessoProduto respostaProd = produtoApi.BuscarProdutoPorsku(Dominio, classInfAdicionais.DOMINIO, "rest/V1/products?searchCriteria", classInfAdicionais.TOKEN, Sku, Produto.product_id, Produto.Sabor, Base, Token, Dominio);

                            if (!respostaProd.Erro)
                            {
                                // Caso a busca seja bem-sucedida, atribui o código estruturado do produto.
                                Produto.ProdCodEstr = respostaProd.CodigoEstruturado;
                                if (respostaProd.Lote)
                                { controlaLote = "SIM"; }
                                else { controlaLote = "NÃO"; }
                            }
                            else
                            {
                                // Caso ocorra um erro, registra a mensagem de erro no ItemComErro e adiciona detalhes na mensagem de erro.
                                ItemComErro = respostaProd.Erro;



                                MensagemErroItem += $"Detalhes do erro: {respostaProd.MensagemErro}.\n";
                                //Message = MensagemErroItem;




                            }

                        }

                        else
                        {
                            Produto.ProdCodEstr = prodCodEstr;
                        }

                        ListadeItens = ListadeItens + Produto.ProdCodEstr;

                        Itens item = new Itens();
                        item.NumeroPedidoCliente = classInfAdicionais.CODIGO_GERAL;
                        item.Operacao = "I";
                        item.CodigoProduto = Produto.ProdCodEstr;
                        item.Sequencia = seqItem;
                        item.CodigoUnidadeMedida = "UNID";

                        if (item.CodigoProduto.StartsWith("001.001.004"))
                        { item.CodigoNaturezaOperacao = natOperacaoBoni; }
                        else
                        { item.CodigoNaturezaOperacao = natOperacao; }

                        item.PosicaoUnidadeMedida = 1;
                        item.Quantidade = Convert.ToInt32(Convert.ToDecimal(Produto.QtyOrdered, CultureInfo.InvariantCulture));

                        item.ValorUnitarioBase = Convert.ToSingle(Produto.BasePrice, CultureInfo.InvariantCulture);

                        item.ValorUnitario = MathF.Round(Convert.ToSingle(Produto.Price, CultureInfo.InvariantCulture), 4);
                        if (QuantItens == seqItem)
                        {
                            item.ValorDescontoEspecial = Math.Abs(Convert.ToSingle(Produto.DiscountAmount, CultureInfo.InvariantCulture)) + PartDescontoAjust;
                        }
                        else
                        {
                            item.ValorDescontoEspecial = Math.Abs(Convert.ToSingle(Produto.DiscountAmount, CultureInfo.InvariantCulture)) + PartDesconto;
                        }


                        item.PesoLiquido = 0;
                        item.PesoBruto = 0;
                        item.IdProduto = 0;
                        item.Markup = 0;
                        item.BaseComissaoCalculada = 0;
                        item.PercentualComissao = 0;
                        item.ValorComissao = 0;

                        item.LocaisArmazenagem = new List<Locaisarmazenagem>();

                        // Criando o objeto Locaisarmazenagem
                        Locaisarmazenagem local = new Locaisarmazenagem();
                        local.Operacao = "I";
                        local.SequenciaItem = seqItem;
                        local.CodigoLocalArmazenagem = "001";
                        local.Quantidade = Convert.ToInt32(Convert.ToDecimal(Produto.QtyOrdered, CultureInfo.InvariantCulture));

                        // Adicionando o objeto à lista
                        item.LocaisArmazenagem.Add(local);


                        //Valida Lote 

                        string CtrlLoteNum = "";
                        string CtrlLoteDataValid = "";
                        // Verifica se controla lote
                        if (controlaLote == "SIM")
                        {
                            cmd.Connection = conexao.conectar();
                            cmd.CommandText = $@"
                                                
                                        select 
                                        top 1 
                                        * from (
                                        SELECT A.EmpCod, A.ProdCodEstr, A.CtrlLoteNum, A.CtrlLoteDataValid,
                                        A.CtrlLoteLocArmazQtdSaldoCalc - sum(isnull(B.CtrlLoteLAItEstqReservQtdCalc,0)) Saldo
                                        FROM CTRL_LOTE_LOC_ARMAZ A
                                        left JOIN CTRL_LOTE_LOC_ARM_ITESTQRESERV B ON A.EmpCod = B.EmpCod AND A.ProdCodEstr = B.ProdCodEstr AND A.CtrlLoteNUM = B.CtrlLoteNUM
                                        AND A.CtrlLoteDataValid = B.CtrlLoteDataValid AND A.LocArmazCodEstr = B.LocArmazCodEstr 
                                        WHERE DATEDIFF(DAY,GETDATE(),A.CtrlLoteDataValid) > 10
                                        AND a.EmpCod = @EmpCod
                                        AND a.ProdCodEstr = @Produto
                                        AND a.LocArmazCodEstr = @LocArmaz
                                        group by A.EmpCod, A.ProdCodEstr, A.CtrlLoteNum, A.CtrlLoteDataValid, A.LocArmazCodEstr, A.CtrlLoteLocArmazQtdSaldoCalc
                                        ) tab
                                        where tab.Saldo >= @Qtd
                                        order by tab.CtrlLoteDataValid";

                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@EmpCod", classInfAdicionais.EMPCOD);
                            cmd.Parameters.AddWithValue("@Produto", Produto.ProdCodEstr);
                            cmd.Parameters.AddWithValue("@LocArmaz", "001");
                            cmd.Parameters.AddWithValue("@Qtd", item.Quantidade);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    CtrlLoteNum = reader["CtrlLoteNum"]?.ToString() ?? "";

                                    CtrlLoteDataValid = reader["CtrlLoteDataValid"]?.ToString() ?? "";

                                }
                            }
                            if (CtrlLoteNum == "")
                            {
                                // Lote válido foi Não encontrato 
                                EntraLote = false;
                                ErroAtribLote = true;
                            }
                            else
                            {
                                // OK, lote válido foi retornado
                                EntraLote = true;
                            }






                        }
                        else { EntraLote = false; }




                        if (EntraLote)
                        {
                            item.Lotes = new List<Lotes>();

                            Lotes Ilote = new Lotes();
                            Ilote.Operacao = "I";
                            Ilote.SequenciaItem = seqItem;
                            Ilote.NumeroLote = CtrlLoteNum;
                            Ilote.DataValidadeLote = DateTime.Parse(CtrlLoteDataValid);
                            Ilote.CodigoLocalArmazenagem = "001";
                            Ilote.Quantidade = item.Quantidade;

                            item.Lotes.Add(Ilote);
                        }

                        itens.Add(item);
                        ListadeItens = ListadeItens + "?";
                    }
                    if (Codtransp == "0008005" &&
                        (ufALVO == "PR" ||
                         ufALVO == "MT" ||
                         ufALVO == "CE" ||
                         ufALVO == "SE" ||
                         ufALVO == "AM" ||
                         ufALVO == "PB"))
                    {
                        string textoServico = ""; 
                        try
                        {
                          
                            var codigos = ListadeItens
                                .Split('?', StringSplitOptions.RemoveEmptyEntries)
                                .Distinct()
                                .ToList();
                               cmd.Connection = conexao.conectar();
                               var parametros = new List<string>();

                                for (int i = 0; i < codigos.Count; i++)
                                {
                                    string nomeParam = "@cod" + i;
                                    parametros.Add(nomeParam);
                                    cmd.Parameters.AddWithValue(nomeParam, codigos[i]);
                                }

                                cmd.CommandText = "Select ProdCodAlt, ProdNome From Produto Where ProdCodestr in (" + string.Join(",", parametros) + ")";

                                var jaIncluidos = new HashSet<string>();
                                var itensServico = new List<string>();

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string cod = reader["ProdCodAlt"].ToString();
                                        string nome = reader["ProdNome"].ToString();
                                        string chave = cod + "-" + nome;

                                        if (!jaIncluidos.Contains(chave))
                                        {
                                        itensServico.Add(cod + " - " + nome);
                                            jaIncluidos.Add(chave);
                                        }
                                    }
                                }

                                if (itensServico.Count == 0)
                                textoServico = "Serviços farmacêuticos";
                                else
                                   textoServico = string.Join(" --- ", itensServico);
                            
                        }
                        catch (Exception ex)
                        {
                            textoServico = "Serviços farmacêuticos";
                        }

                 

                        Itens item = new Itens();
                        item.NumeroPedidoCliente = classInfAdicionais.CODIGO_GERAL;
                        item.DescricaoNotaFiscal = textoServico;
                        item.Operacao = "I";
                        item.CodigoProduto = "002.001.001";
                        item.Sequencia = seqItem + 1;
                        item.CodigoUnidadeMedida = "UNID";
                        item.CodigoNaturezaOperacao = natOperacaoServ;
                        item.PosicaoUnidadeMedida = 1;
                        item.Quantidade = 1;

                        float valorServico = MathF.Round(Convert.ToSingle(classInfAdicionais.VALOR_TOTAL, CultureInfo.InvariantCulture), 4) - (float)((Convert.ToDecimal(classInfAdicionais.FRETE, CultureInfo.InvariantCulture)));
                        item.ValorUnitarioBase = valorServico;

                        item.ValorUnitario = valorServico;
                        item.PesoLiquido = 0;
                        item.PesoBruto = 0;
                        item.IdProduto = 0;
                        item.Markup = 0;
                        item.BaseComissaoCalculada = 0;
                        item.PercentualComissao = 0;
                        item.ValorComissao = 0;

                        item.LocaisArmazenagem = new List<Locaisarmazenagem>();

                        // Criando o objeto Locaisarmazenagem
                        Locaisarmazenagem local = new Locaisarmazenagem();
                        local.Operacao = "I";
                        local.SequenciaItem = item.Sequencia;
                        local.CodigoLocalArmazenagem = "001";
                        local.Quantidade = 1;

                        // Adicionando o objeto à lista
                        item.LocaisArmazenagem.Add(local);
                        itens.Add(item);

                    }

                    //Valida Status  por Erro de Lote 

                    if (ErroAtribLote)
                    {
                        classAlvo.CodigoStatPedVenda = "06";

                        //Saida de erro composta 
                        MensagemErroItem = $@"Plugin PostPedVenda / Class GetMagentaProd
				                                                     Operação:  Na atribuição do Lote .
                                                                     Mensagem:  Erros no processo : {MensagemErroItem}
					                                                 Tipo: API";

                        MensagemErroItem = MensagemErroItem.Replace("\r", "").Replace("\t", "").Replace("\n", "").Trim();
                    }


                    classAlvo.Itens = itens;
                    classAlvo.VencimentoPartirDataDe = "Emissão NF";
                    classAlvo.Condicao = new List<Condicao>();
                    // busca Condição de Pgaamento 

                    string condPagTemp = "0000003"; // Valor padrão caso não haja retorno
                    classInfAdicionais.QUANTPARCELAS = string.IsNullOrEmpty(classInfAdicionais.QUANTPARCELAS) ? "0" : classInfAdicionais.QUANTPARCELAS;
                    try
                    {
                        // Estabelece a conexão
                        cmd.Connection = conexao.conectar();

                        // Define a consulta SQL
                        cmd.CommandText = $@"Select CondPagCod from Cond_pag
                                Where CondPagOper = 'Receber'
                                and CondPagGrupo = 'F'
                                and CondPagQtdParc = @installments
                                and CondPagNome like @payment_method + '%' ";

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@installments", (classInfAdicionais.QUANTPARCELAS ?? "1") == "0" ? "1" : classInfAdicionais.QUANTPARCELAS ?? "1");
                        cmd.Parameters.AddWithValue("@payment_method", classInfAdicionais.METPAGAMENTO);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows) // Verifica se há algum resultado
                            {
                                reader.Read(); // Move para a primeira linha
                                condPagTemp = reader["CondPagCod"].ToString();
                            }
                            else
                            {
                                ItemComErro = true;
                                MensagemErroItem = $@"Plugin PostPedVenda / Atribuição Condição de Pagemento | Operação:  Busca da Condição . |Mensagem:  Erros no processo : Condição não localizada  -  Quantidade (installments): {classInfAdicionais.QUANTPARCELAS} Tipo (payment_method) : {classInfAdicionais.METPAGAMENTO} | Tipo: API";
                                Success = false;
                            };
                        }
                    }
                    catch (Exception ex)
                    {
                        string installments = (classInfAdicionais.QUANTPARCELAS ?? "1") == "0" ? "1" : classInfAdicionais.QUANTPARCELAS ?? "1";
                        ItemComErro = true;
                        MensagemErroItem = $@"Plugin PostPedVenda / Atribuição Condição de Pagemento | Operação:  Busca da Condição. |Mensagem:  Erros no processo : Erro na Execução da Busca   -  Quantidade (installments): {classInfAdicionais.QUANTPARCELAS} Tipo (payment_method) : {classInfAdicionais.METPAGAMENTO} - Select Estruturado - SELECT CondPagCod FROM Cond_pag WHERE CondPagOper = 'Receber' AND CondPagGrupo = 'F' AND CondPagQtdParc = {installments} AND CondPagNome LIKE {classInfAdicionais.METPAGAMENTO} + '%' | Tipo: API";
                        Success = false;
                    }
                    finally
                    {
                        // Garante que a conexão seja fechada mesmo em caso de erro
                        conexao.desconectar();
                    }
                    condPag = condPagTemp;

                    List<Condicao> condicao = new List<Condicao>();
                    Condicao cond = new Condicao();
                    cond.Operacao = "I";
                    cond.Sequencia = 1;
                    cond.CodigoCondPag = condPag;
                    condicao.Add(cond);
                    classAlvo.Condicao = condicao;


                    // Atribu~ção de Vendedor 


                    classAlvo.Vendedores = new List<Vendedores>();
                    List<Vendedores> vendedor = new List<Vendedores>();
                    Vendedores vend = new Vendedores();
                    vend.Operacao = "I";
                    vend.CodigoVendedor = "0000001";
                    vendedor.Add(vend);
                    classAlvo.Vendedores = vendedor;


                    classAlvo.Listamensagem = new List<Listamensagem>();
                    List<Listamensagem> mensagem = new List<Listamensagem>();
                    Listamensagem mens = new Listamensagem();
                    mens.Tipo = "I";
                    mens.Valor = "0";
                    mensagem.Add(mens);
                    classAlvo.Listamensagem = mensagem;



                    var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });



                    cmd.Connection = conexao.conectar();

                    // Definir o comando como execução de uma procedure
                    cmd.CommandText = "User_Manage_TabelaErros";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Clear();
                    // Adicionando os parâmetros necessários
                    cmd.Parameters.AddWithValue("@PedidoMagento", classInfAdicionais.CODIGO_GERAL);
                    cmd.Parameters.AddWithValue("@Origem", DBNull.Value);  // Substitua "valor_da_origem" pelo valor desejado
                    cmd.Parameters.AddWithValue("@Mensagem", DBNull.Value);  // Passando a mensagem de erro
                    cmd.Parameters.AddWithValue("@Tipo", "EXCLUI");  // Substitua "erro" ou ajuste conforme necessário

                    try
                    {
                        // Executar a stored procedure
                        cmd.ExecuteNonQuery();
                        conexao.desconectar();
                    }
                    catch (Exception ex)
                    {
                        // Tratar erro caso a execução falhe
                        Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                 Dados :
                                 Pedido Magento : {classInfAdicionais.CODIGO_GERAL}
                                 Origiem : 
                                 Mensagem : 
                                 Tipo : INSERE";

                        Success = false;


                    }

                    if (!ItemComErro)
                    {
                        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                        //Console.WriteLine(json);

                        //Console.ReadLine();
                        var result = client.PostAsync(Dominio + Url, stringContent).Result;
                        var content = result.Content.ReadAsStringAsync().Result;
                        Result = result;

                        if (result.IsSuccessStatusCode)
                        {
                           // Console.WriteLine("Incluio PV ");
                            // Se a resposta for bem-sucedida (código de status 2xx)
                        
                            Success = true;

                        }
                        else
                        {
                            // Se a resposta não for bem-sucedida (código de status 4xx, 5xx, etc.)
                          
                            Success = false;

                            // Deserializando o conteúdo da resposta (erro) para obter detalhes
                            dynamic testex = JsonConvert.DeserializeObject(content);

                            // Tentando pegar uma mensagem mais amigável de erro
                            Message = testex.FriendlyInnerExceptionMessage;

                            // Se a mensagem amigável não estiver disponível, pegamos a mensagem padrão
                            if (Message == null)
                            {
                                Message = testex.Message;
                            }

                            // Obter o código de status HTTP
                            int statusCode = (int)result.StatusCode;

                            // Criando a mensagem de erro com o código de status e a mensagem do erro
                            string mensagemErro = $@"Plugin PostPedVenda 
				                                        Operação: Inclusão do Pedido - PedVenda/InserirAlterarPedido.
                                                        Mensagem: Erro na inclusão do Pedido - Erro: {Message} Cod: {statusCode}
					                                    Tipo: API
                                                        Json Envio Alvo : {json} "
                                                       ;


                            Message = mensagemErro;
                            //  SqlCommand Proc = new SqlCommand();

                            // Abrir a conexão com o banco
                            cmd.Connection = conexao.conectar();

                            // Definir o comando como execução de uma procedure
                            cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                            cmd.CommandType = CommandType.StoredProcedure;


                            cmd.Parameters.Clear();
                            // Adicionando os parâmetros necessários
                            cmd.Parameters.AddWithValue("@PedidoMagento", classInfAdicionais.CODIGO_GERAL);
                            cmd.Parameters.AddWithValue("@Origem", "PEDIDO");  // Substitua "valor_da_origem" pelo valor desejado
                            cmd.Parameters.AddWithValue("@Mensagem", mensagemErro );  // Passando a mensagem de erro
                            cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

                            try
                            {
                                // Executar a stored procedure
                                cmd.ExecuteNonQuery();
                                conexao.desconectar();
                            }
                            catch (Exception ex)
                            {
                                // Tratar erro caso a execução falhe
                                Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                 Dados :
                                 Pedido Magento : {classInfAdicionais.CODIGO_GERAL}
                                 Origiem : Entidade
                                 Mensagem :  {mensagemErro}
                                 Tipo : INSERE";

                                TemRegistro = true;
                                ErroFluxo = "Erro Critico - Não incluio na Lista de erro.";

                            }


                        }
                    }
                    else
                    {
                        //  SqlCommand Proc = new SqlCommand();

                        // Abrir a conexão com o banco
                        cmd.Connection = conexao.conectar();

                        // Definir o comando como execução de uma procedure
                        cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                        cmd.CommandType = CommandType.StoredProcedure;


                        cmd.Parameters.Clear();
                        // Adicionando os parâmetros necessários
                        cmd.Parameters.AddWithValue("@PedidoMagento", classInfAdicionais.CODIGO_GERAL);
                        cmd.Parameters.AddWithValue("@Origem", "PEDIDO");  // Substitua "valor_da_origem" pelo valor desejado
                        cmd.Parameters.AddWithValue("@Mensagem", MensagemErroItem);  // Passando a mensagem de erro
                        cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

                        try
                        {
                            Message = MensagemErroItem;
                            // Executar a stored procedure
                            cmd.ExecuteNonQuery();
                            conexao.desconectar();
                            Success = false;
                        }
                        catch (Exception ex)
                        {
                            // Tratar erro caso a execução falhe
                            Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                 Dados :
                                 Pedido Magento : {classInfAdicionais.CODIGO_GERAL}
                                 Origiem : Entidade
                                 Mensagem :  {MensagemErroItem}
                                 Tipo : INSERE";
                            Success = false;
                            TemRegistro = true;
                            ErroFluxo = "Erro Critico - Não incluio na Lista de erro ";



                        }
                    }
                    if (!Success)
                    {
                        try
                    
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection = conexao.conectar();
                            cmd.CommandText = $@"
                                   SELECT 
                                (case 
                                when mensagem like '%ssl%' then 'Falta de conexão com o magento.'
                                when mensagem like '%consumer is% authorized%' then 'Falha no token.'
                                when mensagem like '%cpfinvalido%' then 'CPF Invalido.'
                                when mensagem like '%Cep não Cadastrado no VIACEP%' then 'CEP errado.'
                                when mensagem like '%Condição não localizada%' then 'Condição de Pagamento -  Não Cadastrada.'
                                when mensagem like '%valor zerado%' then 'Item com Valor Zerado.'
                                when mensagem like '%com este número do pedido do cliente%' then 'Existe Pedido no Alvo.'


                                else 'ERRO NÃO TRATADO'
                                end) as erros_Tratados
                                 FROM USER_TABELA_ERROS
                                WHERE 
                                PEDIDO_MAGENTO = @MagentoPed

                                                
                                       ";

                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@MagentoPed", classInfAdicionais.CODIGO_GERAL);  // Passando a mensagem de erro

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    ErroFluxo = reader["erros_Tratados"]?.ToString() ?? "";
                                    TemRegistro = true;
                                }
                            }


                        }
                        catch 
                        {
                            TemRegistro = true;
                            ErroFluxo = "Falha na busca do Erro.";

                        }
                    }
                }
               

            }

            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }

          
    }
}



