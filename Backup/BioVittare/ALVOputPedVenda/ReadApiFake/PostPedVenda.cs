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
        #endregion

        public void Execute(dynamic bo)
        {
            string natOperacao = "";
            string condPag = "";
            string ufALVO = "";
            string codigoVenda = "";
            string statusPedVenda = "";
            var classPedSite = new ClassPedSite();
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
                    { classAlvo.NaturezaEntidade = "Consumidor Contribuinte "; }
                    classAlvo.EspecieTipoFaturamento = "Nenhum";
                    classAlvo.PedidoRemessa = "Não";
                    classAlvo.NumeroPedidoReferencia = "-1";
                    classAlvo.CNPJUsuarioFinal = "";
                    classAlvo.NomeUsuarioFinal = "";

                    // Carregar o código da Cidade
                    // Fazer busca da cidade via Select  com inner join para pegar o Estado 

                    Conexao conexao = new Conexao(Base);
                    SqlCommand cmd = new SqlCommand();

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



                    natOperacao = (ufALVO == "SP") ? "5.949" : "6.949";
                    // Ver como fazer com o  Diogo   
                    condPag = "0000003";
                    string CodIndEconomico = "0000001";
                    codigoVenda = "0000001";
                    //Ver como Fazer com Diofo 
                    statusPedVenda = "02";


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
                    classAlvo.ValorDescontoEspecial = MathF.Round(Math.Abs(Convert.ToSingle(classInfAdicionais.CUPOM, CultureInfo.InvariantCulture)), 4);

                    classAlvo.CodigoNatOperacaoProduto = natOperacao;
                    classAlvo.TransportadoraMesma = "Sim";
                    classAlvo.CodigoEntidadeTransportadora = "";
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

                    

                    //Inica itens 
                    classAlvo.Itens = new List<Itens>();


                    //Entrar no processo para pedido 

                    List<Itens> itens = new List<Itens>();

                    List<novosItens> itens2 = new List<novosItens>();
                    //Incializando saida 
                    bool ItemComErro = false;
                    string MensagemErroItem = "";
                    int seqItem = 0;
                    double ValorAmontDescItens = 0.0f;
                    float ValTotalItens = 0.0f;

                    foreach (var Produto in classInfAdicionais.OrderItems)
                    {
                        seqItem += 1;
                        string prodCodEstr = "";
                        cmd.Connection = conexao.conectar();
                        cmd.CommandText = $@"
                                SELECT ProdCodAlt, ProdCodEstr
                                FROM Produto
                                WHERE ProdCodAlt = '{Produto.sku}' ";

                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {

                                             prodCodEstr = reader["ProdCodEstr"].ToString() ?? "";

                                        }

                                        conexao.desconectar();

                                    }


                        if (prodCodEstr == "")
                        {

                            // Aqui você chama a classe ProdutoAPI para buscar o código de produto por SKU
                           // string dominio, urlBase, consumerKey, consumerSecret, accessToken, tokenSecret;
                            // isso vira de fora  no json
                            // dominio = "https://admec.biovittare.com.br/api/";
                            //urlBase = "rest/products?";
                            // consumerKey = "544f68a7d2b638a7b3f4e0a96d128e06";
                            // consumerSecret = "dbcbb12941dd479fd27b5870842c6215";
                            // accessToken = "63e4259e8c9f550909fe1baead75e56a";
                            // tokenSecret = "2a114d57531a0401b6a6628d45c08244";

                            GetMagentaProd produtoApi = new GetMagentaProd();
                            // Chama o método BuscarProdutoPorsku corretamente a partir da instância produtoApi
                            ResultadoProcessoProduto respostaProd = produtoApi.BuscarProdutoPorsku(classInfAdicionais.DOMINIO, "rest/products?", classInfAdicionais.CONSUMERKEY, classInfAdicionais.CONSUMERSECRET, classInfAdicionais.ACCESSTOKEN, classInfAdicionais.TOKENSECRET, Produto.sku, Base, Token, Dominio);
                            if (!respostaProd.Erro)
                            {
                                Produto.ProdCodEstr = respostaProd.CodigoEstruturado;
                            }

                            else {
                                ItemComErro = respostaProd.Erro;

                                MensagemErroItem += " --- Sku: " + Produto.sku + " --- " + respostaProd.MensagemErro + " ---";
                            }
                            

                        }
                                                                       
                        else
                        {
                            Produto.ProdCodEstr = prodCodEstr;
                        }


                        Itens item = new Itens();
                        item.NumeroPedidoCliente = classInfAdicionais.CODIGO_GERAL;
                        item.Operacao = "I";
                        item.CodigoProduto = Produto.ProdCodEstr;
                        item.Sequencia = seqItem;
                        item.CodigoUnidadeMedida = "UNID";
                        item.PosicaoUnidadeMedida = 1;
                        item.Quantidade = Convert.ToInt32(Convert.ToDecimal(Produto.QtyOrdered, CultureInfo.InvariantCulture));

                        item.ValorUnitarioBase = Convert.ToSingle(Produto.BasePrice, CultureInfo.InvariantCulture);

                        item.ValorUnitario = MathF.Round(Convert.ToSingle(Produto.Price, CultureInfo.InvariantCulture), 4);
                        item.PesoLiquido = 0;
                        item.PesoBruto = 0;
                        // Desconto no valor Especial 
                        item.PercentualDescontoEspecial = (float)(
                            (Convert.ToDecimal(Produto.DiscountAmount, CultureInfo.InvariantCulture) /
                             Convert.ToDecimal(Produto.RowTotal, CultureInfo.InvariantCulture)
                            ) * 100);

                        item.ValorDescontoEspecial = (Convert.ToSingle(Produto.DiscountAmount, CultureInfo.InvariantCulture));

                        //item.PercentualDescontoGeral = (float)((Convert.ToDecimal(Produto.DiscountAmount, CultureInfo.InvariantCulture) /
                        //             Convert.ToDecimal(Produto.RowTotal, CultureInfo.InvariantCulture)) * 100);

                        //item.ValorDescontoGeral = (Convert.ToSingle(Produto.DiscountAmount, CultureInfo.InvariantCulture));

                        //valor do item sem desconto 
                        //item.ValorUnitario = MathF.Round(Convert.ToSingle(Produto.Price, CultureInfo.InvariantCulture));



                        item.PercentualAcrescimoGeral = 0;
                        item.ValorAcrescimoGeral = 0;
                        item.IdProduto = 0;
                        item.Markup = 0;
                        item.BaseComissaoCalculada = 0;
                        item.PercentualComissao = 0;
                        item.ValorComissao = 0;

                        item.LocaisArmazenagem = new List<Locaisarmazenagem>();

                        // Criando o objeto Locaisarmazenagem
                        Locaisarmazenagem local = new Locaisarmazenagem();
                        local.Operacao = "I";
                        local.SequenciaItem = Produto.Sequencia;
                        local.CodigoLocalArmazenagem = "001";
                        local.Quantidade = Convert.ToInt32(Convert.ToDecimal(Produto.QtyOrdered, CultureInfo.InvariantCulture));

                        // Adicionando o objeto à lista
                        item.LocaisArmazenagem.Add(local);




                        itens.Add(item);
                        //Campos  de saida de dados dos itens para manipulação
                        ValorAmontDescItens = ValorAmontDescItens + (item.ValorDescontoEspecial ?? 0);
                        ValTotalItens = ValTotalItens + (item.ValorUnitario * (item.Quantidade ?? 0));






                    }

                    //paleativo 

                    float ValorDescontoTotal = Math.Abs(Convert.ToSingle(classInfAdicionais.TOTAL_DESCONTO, CultureInfo.InvariantCulture));

                    if (ValorAmontDescItens != ValorDescontoTotal)
                    {
                        float ValorDescontodif = ValorDescontoTotal - ((float)ValorAmontDescItens);
                        classAlvo.ValorDescontoEspecial = (classAlvo.ValorDescontoEspecial ?? 0) + ((float)ValorAmontDescItens) + ValorDescontodif;
                    }

                    // Ajuste porncentagem do Desconto Espefical geral 

                    classAlvo.PercentualDescontoEspecial = MathF.Round((((classAlvo.ValorDescontoEspecial ?? 0) + ((float)ValorAmontDescItens)) / ValTotalItens) * 100, 4);

                    classAlvo.Itens = itens;
                        classAlvo.VencimentoPartirDataDe = "Emissão NF";
                        classAlvo.Condicao = new List<Condicao>();
                        List<Condicao> condicao = new List<Condicao>();
                        Condicao cond = new Condicao();
                        cond.Operacao = "I";
                        cond.Sequencia = 1;
                        cond.CodigoCondPag = condPag;
                        condicao.Add(cond);
                        classAlvo.Condicao = condicao;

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
                        }

                        if (!ItemComErro)
                        {
                            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                            var result = client.PostAsync(Dominio + Url, stringContent).Result;
                            var content = result.Content.ReadAsStringAsync().Result;
                            Result = result;

                            if (result.IsSuccessStatusCode)
                            {
                                TemRegistro = true;
                                Success = true;
                              

                            }
                            else
                            {

                                TemRegistro = false;
                                Success = false;
                                dynamic testex = JsonConvert.DeserializeObject(content);

                                Message = testex.FriendlyInnerExceptionMessage;

                                if (Message == null)
                                {
                                    Message = testex.Message;

                                }
                                int statusCode = (int)result.StatusCode;

                                string mensagemErro = $@"Erro na inclusão da Entidade - Erro {Message} Cod {statusCode}";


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
                                cmd.Parameters.AddWithValue("@Mensagem", mensagemErro);  // Passando a mensagem de erro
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
                                }


                            }
                        }
                        else {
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
                                 Mensagem :  {MensagemErroItem}
                                 Tipo : INSERE";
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



