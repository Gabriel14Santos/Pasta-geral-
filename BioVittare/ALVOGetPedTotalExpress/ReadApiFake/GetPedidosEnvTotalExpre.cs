using beew4y.BPA.Essential;
using System;
using System.Collections.Generic;
using Consultas1;
using PostAtualizaStatus;
using System.Data.SqlClient;
using PostPedVenda2;
using System.Runtime.Serialization;
using System.Linq;
using System.ComponentModel.Design;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using System.Xml;
using System.Text.Json;
using System.Linq.Expressions;
using System.Reflection.PortableExecutable;


namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO GetPedidosEnvTotalExpress")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO GetPedidosEnvTotalExpress")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO GetPedidosEnvTotalExpress")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO GetPedidosEnvTotalExpress")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO GetPedidosEnvTotalExpress")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO GetPedidosEnvTotalExpress")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GetPedidosEnvTotalExpre : IStepTask
    {

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]//Alterar Bases
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }

        [Input(PropertyType.String, "CodCorreio")]
        [Translate(Idiom.English, "CodCorreio")]
        [Translate(Idiom.Portuguese, "CodCorreio")]
        [Translate(Idiom.Spanish, "CodCorreio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string CodCorreio { get; set; }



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
        public string Message { get; set; } = string.Empty;

        #endregion
        [Output(PropertyType.Boolean, "HaItens")]
        [Translate(Idiom.English, "HaItens")]
        [Translate(Idiom.Portuguese, "HaItens")]
        [Translate(Idiom.Spanish, "HaItens")]
        public bool HaItens { get; set; }


        [Output(PropertyType.String, "ResultListTotalExprexx")]
        [Translate(Idiom.English, "ResultListTotalExprexx")]
        [Translate(Idiom.Portuguese, "ResultListTotalExprexx")]
        [Translate(Idiom.Spanish, "ResultListTotalExprexx")]
        public object ResultListTotalExprexx { get; set; }

        [Output(PropertyType.String, "ResultListCorreios")]
        [Translate(Idiom.English, "ResultListCorreios")]
        [Translate(Idiom.Portuguese, "ResultListCorreios")]
        [Translate(Idiom.Spanish, "ResultListCorreios")]
        public object ResultListCorreios { get; set; }

        [Output(PropertyType.String, "ResultListAnyMark")]
        [Translate(Idiom.English, "ResultListAnyMark")]
        [Translate(Idiom.Portuguese, "ResultListAnyMark")]
        [Translate(Idiom.Spanish, "ResultListAnyMark")]
        public object ResultListAnyMark { get; set; }
        public void Execute(dynamic bo)
        {

            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();

            try
            {
                
                string resultados = "";
                try
                {
                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"
                    INSERT INTO U_NOTA_FISCAL (EMPCOD, CtrlDFModForm, CtrlDFSerie, NFNUM)
                     SELECT N.EMPCOD, N.CtrlDFModForm, N.CtrlDFSerie, N.NFNUM 
                      FROM Nota_fiscal N
                      LEFT JOIN U_NOTA_FISCAL U  
                      ON N.EmpCod = U.EMPCOD 
                      AND N.CtrlDFModForm = U.CTRLDFMODFORM 
                      AND N.CtrlDFSerie = U.CTRLDFSERIE 
                      AND N.NFNum = U.NFNUM
                      WHERE U.NFNUM IS NULL";

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)  // Captura erros na configuração da conexão/comando
                {
                    resultados = "false";

                }
                finally { conexao.desconectar(); }

                HaItens = false;
                
                cmd.Connection = conexao.conectar();
                cmd.CommandText = $@" SELECT 
                            LEFT((SELECT  TOP 1   I.ItNFProdNome FROM item_nf I WHERE I.empcod = TAB.EmpCod 
                            AND I.ctrldfmodform = TAB.ctrldfmodform 
                            AND I.ctrldfserie = TAB.ctrldfserie 
                            AND I.nfnum = TAB.nfnum
                            ORDER BY I.ItNFQtd DESC, I.ItNFValTotFinal DESC),  25) AS Natureza,
                        TAB.EmpCod AS 'CodEmpresa',
                        EF.empcpfcgc AS 'CNPJ_EMPRESA', 
	                     EF.EmpNome AS 'RemetenteNome',
	                      EF.EmpFone2DDD AS 'RemetenteDDD',
	                       EF.EmpFone2 AS 'RemetenteFONE',
	                        EF.EmpEMail AS 'RemetenteEmail',
		                    EF.EmpCep AS 'RemetenteCEP',
		                    EF.EmpEnder AS 'RemetenteEndereco',
		                    EF.EmpEnderNo AS 'RemetenteNumero',
		                    EF.EmpBair AS 'RemetenteBairro',
		                    (Select CidNome from Cidade where CidCod = EF.CidCod) AS 'RemetenteCidade',
		                    (Select UfSigla from Cidade where CidCod = EF.CidCod) AS 'RemetenteUF',
                        TAB.NFQtdVol AS 'Volume', 
                        TAB.NFPesoBruto AS 'Peso', 
	                    TAB.PedVendaNum  AS 'Pedido',
                        IIF(TAB.NFValIcms > 0, 0, 1) AS 'IcmsIsencao', 
                        TAB.NFENTCPFCGC,
                        UNF.USERCodRastTransp AS 'CodRastreio', 
                        EF.EmpCep AS 'CEP_BIO', 
                        TAB.NFENTNOME AS 'Cliente',
	                    Ent.EntTipoFJ  AS 'TipoCliente',
	                    Ent.EntCpfCgc AS 'DocCliente', 
                        IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTCEP, ENDER.EnderEntCEP) AS 'CEPCliente', 
                        IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDER, ENDER.ENDERENT) AS 'Endereco', 
                        IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTENDERNO, ENDER.EnderEntNo) AS 'Numero', 
                        IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFENTBAIR, ENDER.EnderEntBair) AS 'Bairro', 
                        IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFEntEnderComp, ENDER.EnderEntComp) AS 'Complemento', 
                        IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFCIDNOME, CID.CidNomeComp) AS 'Cidade', 
                        IIF(TAB.NFEnderEntregaOMesmo = 'Sim', TAB.NFUFSIGLA, CID.UFSigla) AS 'UF', 
                        TAB.NFENTFONENUM AS 'Fone', 
	                    TAB.CtrlDFModForm AS 'Modelo',
                        TAB.NFNum AS 'nota', 
                        TAB.CtrlDFSerie AS 'serie', 
                        TAB.NFETransChvAcesso AS 'xml', 
                        (SELECT TOP 1 EW.EntWebEMail FROM ENT_WEB EW WHERE TAB.EntCod = EW.EntCod  and isnull(EntWebEMail, '')<>'') AS 'Email', 
                        TAB.PedVendaTranspEntCod,
                        CASE 
                            WHEN Ent.EntTipoFJ = 'Jurídica' THEN Ent.EntRgIe 
                            ELSE '' 
                        END AS 'IE',
                        TAB.NFValTotNota AS 'nfeValTotal',
                        TAB.NFValTotProduto AS 'nfeValProd',
                        TAB.NFNatOpProd AS 'nfeCfop',
                        -- Adicionando o campo DataEmissao com formatação
                        FORMAT(TAB.NFDataEmis, 'yyyy-MM-dd') AS 'DataEmissao',
                        -- Adicionando o campo TipoEntrega com o CASE para PAC ou SEDEX
                           CASE
                            WHEN CHARINDEX('PAC', USERDescEntrega, 0) > 0 THEN 'PAC'
                            WHEN CHARINDEX('SEDEX', USERDescEntrega, 0) > 0 THEN 'SEDEX'
                            ELSE NULL
                        END AS TipoEntrega,
	                     -- Adicionando o campo ""Itens""


                        (
                         SELECT STRING_AGG(CONCAT(P.ProdCodAlt, ':', CAST(I.ItNFQtd AS NVARCHAR), ':', CAST(I.ItNFValTotFinal AS NVARCHAR)), '; ') 
                    FROM Item_nf I
                    INNER JOIN PRODUTO P ON P.ProdCodEstr = I.ProdCodEstr
                    WHERE I.NFnum = TAB.NFNum
                      AND I.CtrlDFSerie = TAB.CtrlDFSerie
                      AND I.EmpCod = TAB.EmpCod
                    ) AS 'Itens'
                    FROM 
                        (SELECT 
                        T3.NFQtdVol, T3.NFPesoBruto, T3.NFValIcms, t1.EmpCod, 
                        t3.CtrlDFModForm, t1.PedVendaNum, T3.NFENTNOME, NFENTENDER, 
                        NFENTENDERNO, NFENTBAIR, NFENTCEP, NFENTFONENUM, 
                        NFCIDNOME, NFUFSIGLA, NFEntEnderComp, NFEnderEntregaOMesmo, 
                        NFEnderEntCodEntrega, NFEnderEntSeqEntrega, t3.nfnum, t3.CtrlDFSerie, 
                        NFETransChvAcesso, T3.EntCod, T1.PedVendaTranspEntCod, T3.NFENTCPFCGC, 
                        T3.NFValTotNota, T3.NFValTotProduto, T3.NFNatOpProd, T3.NFDataEmis  
                    FROM 
                        PED_VENDA T1 
                        INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum 
                        INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm 
                            AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não' 
                        LEFT JOIN NOTA_FISCAL_ELETRONICA_TRANS T4 ON T4.EmpCod = T3.EmpCod AND T4.CtrlDFModForm = T3.CtrlDFModForm 
                            AND T4.CtrlDFSerie = T3.CtrlDFSerie AND T4.NFNum = T3.NFNum AND T4.NFETransCodStatRet = 100 
                        LEFT JOIN nfe_trans_arq_xml T5 ON T4.EmpCod = T5.EmpCod AND T4.CtrlDFModForm = T5.CtrlDFModForm 
                            AND T4.CtrlDFSerie = T5.CtrlDFSerie AND T4.NFNum = T5.NFNum 
                    WHERE 
                        T3.CtrlDFModForm <> 'REC' 

                    UNION ALL 

                    SELECT 
                        T3.NFQtdVol, T3.NFPesoBruto, 0 AS NFValIcms, t1.EmpCod, 
                        t3.CtrlDFModForm, t1.PedVendaNum, T3.NFENTNOME, NFENTENDER, 
                        NFENTENDERNO, NFENTBAIR, NFENTCEP, NFENTFONENUM, 
                        NFCIDNOME, NFUFSIGLA, NFEntEnderComp, NFEnderEntregaOMesmo, 
                        NFEnderEntCodEntrega, NFEnderEntSeqEntrega, t3.nfnum, t3.CtrlDFSerie, 
                        '99999999999999999999999999' AS NFETransChvAcesso, T3.EntCod, 
                        T1.PedVendaTranspEntCod, T3.NFENTCPFCGC, T3.NFValTotNota, 
                        T3.NFValTotProduto, T3.NFNatOpProd, T3.NFDataEmis  
                    FROM 
                        PED_VENDA T1 
                        INNER JOIN PED_VENDA_NOTA_FISCAL T2 ON T1.EmpCod = T2.EmpCod AND T1.PedVendaNum = T2.PedVendaNum 
                        INNER JOIN NOTA_FISCAL T3 ON T2.EmpCod = T3.EmpCod AND T2.CtrlDFModForm = T3.CtrlDFModForm 
                            AND T2.CtrlDFSerie = T3.CtrlDFSerie AND T2.NFNum = T3.NFNum AND T3.NFCancelada = 'Não' 
                    WHERE 
                        T3.CtrlDFModForm = 'REC'
                     --AND DATEDIFF(MINUTE, NFHORASAIDA, GETDATE()) > 5
                     ) TAB
                       INNER JOIN EMPRESA_FILIAL EF ON TAB.EMPCOD = EF.EMPCOD
                       INNER JOIN U_NOTA_FISCAL UNF ON TAB.EmpCod = UNF.EMPCOD AND TAB.CtrlDFModForm = UNF.CTRLDFMODFORM 
                        AND TAB.CtrlDFSerie = UNF.CTRLDFSERIE AND TAB.NFNum = UNF.NFNUM
                        LEFT JOIN ENDER_ENT ENDER ON TAB.NFEnderEntCodEntrega = ENDER.EntCod AND TAB.NFEnderEntSeqEntrega = ENDER.EnderEntSeq
                        LEFT JOIN CIDADE CID ON ENDER.CidCod = CID.CidCod
                        LEFT JOIN ENTIDADE Ent ON TAB.EntCod = Ent.EntCod
                        INNER JOIN U_Ped_venda UPV ON TAB.PedVendaNum = UPV.PedVendaNum AND TAB.EmpCod = UPV.EmpCod
                    WHERE 
                        ISNULL(UNF.USERCodFindMyPack, '') = ''
	                    and ISNULL(UNF.USERCodTotalExpress, '') = '' 
	                    and ISNULL(UNF.USERCodCorreios, '') = ''
	                    and  TAB.PedVendaTranspEntCod in ('0008005','0008002') ";
               
                try
                {
                    var ListTotalExpress = new ListaItemTransportadora
                    {
                        Itens = new List<ItemTransportadora>()
                    };

                    var ListaCorreios = new ClassCorreio
                    {
                        Itens = new List<ItensCorreio>()
                    };


                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read()) // Se houver resultado
                    {
                        HaItens = true;

                        string viaEntrega = reader["PedVendaTranspEntCod"].ToString();
                        if (viaEntrega == CodCorreio)
                        {

                            // Criação de um novo objeto de ClassCorreio
                            ItensCorreio envCorreio = new ItensCorreio();
                            envCorreio.Modelo =  reader["Modelo"].ToString();
                            envCorreio.EmpresaFil = reader["CodEmpresa"].ToString();
                            envCorreio.Serie = reader["serie"].ToString();

                            envCorreio.idCorreios = "";  // Este campo pode ser atribuído com o valor apropriado

                            // Definindo o CodigoServico com base no TipoEntrega
                            string tipoEntrega = reader["TipoEntrega"].ToString();

                            envCorreio.codigoServico = (tipoEntrega == "PAC") ? "03298" : "03220"; //O código de serviço do Sedex Contrato é 03220 | O código de serviço do PAC Contrato é 03298.
                            envCorreio.numeroNotaFiscal = reader["nota"].ToString().PadLeft(9, '0');
                            envCorreio.numeroCartaoPostagem = "00075538849"; // Valor fixo ou pegue o valor de reader["CartaoPostagem"]
                            envCorreio.chaveNFe = reader["xml"].ToString().PadLeft(44, '9'); ; // Caso tenha chaveNFe
                            envCorreio.listaServicoAdicional = new List<string>(); // Se houver serviços adicionais, adicione à lista
                            envCorreio.itensDeclaracaoConteudo = new List<ItensDeclaracaoConteudo>(); // Se houver itens de declaração, adicione à lista
                            envCorreio.pesoInformado = "100"; // Em GRAMAS
                            envCorreio.codigoFormatoObjetoInformado = "2"; //string - 1 - Envelope, 2 - Caixa/Pacote, 3 - Rolo/Cilindro
                            envCorreio.alturaInformada = "2"; // Em CM 
                            envCorreio.larguraInformada = "11"; // Em CM 
                            envCorreio.comprimentoInformado = "16"; // Em CM 
                            envCorreio.diametroInformado = "0";
                            envCorreio.cienteObjetoNaoProibido = "1";
                            envCorreio.solicitarColeta = "S"; // Defina conforme necessário
                            envCorreio.dataPrevistaPostagem = DateTime.Now.AddDays(5).ToString("dd/MM/yyyy"); // Exemplo de data
                            envCorreio.modalidadePagamento = 2; // Exemplo de modalidade de pagamento
                            envCorreio.logisticaReversa = "N"; // Substitua conforme necessário

                            // Criação do Remetente
                            Remetente remetente = new Remetente
                            {
                                nome = reader["RemetenteNome"].ToString(),  // Substitua com os valores apropriados
                                dddTelefone = reader["RemetenteDDD"].ToString().PadLeft(2, '0'), // Substitua conforme necessário
                                telefone = reader["RemetenteFONE"].ToString(), // Substitua conforme necessário
                                dddCelular = "", // Substitua conforme necessário
                                celular = "", // Substitua conforme necessário
                                email = reader["RemetenteEmail"].ToString(),  // Substitua com o valor apropriado
                                cpfCnpj = reader["CNPJ_EMPRESA"].ToString(),  // Substitua conforme necessário
                                documentoEstrangeiro = string.Empty, // Substitua conforme necessário
                                obs = string.Empty, // Adicione observações conforme necessário
                                endereco = new Endereco
                                {
                                    cep = reader["RemetenteCEP"].ToString(),
                                    logradouro = reader["RemetenteEndereco"].ToString(),
                                    numero = reader["RemetenteNumero"].ToString(),
                                    complemento = string.Empty,
                                    bairro = reader["RemetenteBairro"].ToString(),
                                    cidade = reader["RemetenteCidade"].ToString(),
                                    uf = reader["RemetenteUF"].ToString()
                                }
                            };

                            envCorreio.remetente = remetente;


                            string fone = reader["Fone"].ToString(); // Pegando o telefone do campo 'Fone'

                            // Inicializar DDD e Telefone com valores padrão
                            string ddd = "";
                            string numeroTelefone = "";

                            // Verificar se o telefone não está vazio e tem pelo menos 10 caracteres
                            if (!string.IsNullOrEmpty(fone) && fone.Length >= 10)
                            {
                                // Pegue os 9 números da direita para a esquerda
                                numeroTelefone = fone.Substring(fone.Length - 9, 9);

                                // Pegue o restante como DDD
                                ddd = fone.Substring(0, fone.Length - 9);

                                // Garantir que o DDD tenha 3 dígitos, adicionando "0" à esquerda se necessário
                                ddd = ddd.PadLeft(2, '0');
                            }

                            // Criação do Destinatário
                            DestinatarioC destinatario = new DestinatarioC
                            {
                                nome = reader["Cliente"].ToString(),
                                dddTelefone = "", // Substitua conforme necessário
                                ddiTelefone = "", // Substitua conforme necessário
                                telefone = "", // Substitua conforme necessário
                                dddCelular = ddd, // Substitua conforme necessário
                                ddiCelular = "55", // Substitua conforme necessário
                                celular = numeroTelefone, // Substitua conforme necessário
                                email = reader["Email"].ToString(),
                                cpfCnpj = reader["DocCliente"].ToString(), // Substitua conforme necessário
                                documentoEstrangeiro = string.Empty, // Substitua conforme necessário
                                obs = "Observação do destinatário", // Adicione observações conforme necessário
                                endereco = new Endereco
                                {
                                    cep = reader["CEPCliente"].ToString(),
                                    logradouro = reader["Endereco"].ToString(),
                                    numero = reader["Numero"].ToString(),
                                    complemento = reader["Complemento"].ToString(),
                                    bairro = reader["Bairro"].ToString(),
                                    cidade = reader["Cidade"].ToString(),
                                    uf = reader["UF"].ToString()
                                }
                            };

                            envCorreio.destinatario = destinatario;

                            // Populando itens de declaração de conteúdo, se necessário
                            string itensString = reader["Itens"].ToString();  // Exemplo: "Cod1:5:100.00; Cod2:3:50.00"
                            if (!string.IsNullOrEmpty(itensString))
                            {
                                var itensArray = itensString.Split(';');
                                foreach (var item in itensArray)
                                {
                                    var itemParts = item.Split(':');
                                    if (itemParts.Length == 3) // Agora são 3 partes: Código, Quantidade e Valor
                                    {
                                        string codigo = itemParts[0].Trim();
                                        string Quant = itemParts[1].Trim();
                                        string[] partes = Quant.Split('.'); // Divide a string no ponto
                                        string quantidade = partes[0]; // Pega a primeira parte (antes do ponto)
                                        string valor = itemParts[2].Trim();

                                        envCorreio.itensDeclaracaoConteudo.Add(new ItensDeclaracaoConteudo
                                        {
                                            conteudo = codigo,
                                            quantidade = quantidade,
                                            valor = valor
                                        });
                                    }
                                }
                            }


                        
                            //    string jsonCorr = JsonSerializer.Serialize(envCorreio, new JsonSerializerOptions { WriteIndented = true });
                            //Console.WriteLine(jsonCorr); // Exibe o JSON formatado
                            // Adicionando o item na lista final
                            ListaCorreios.Itens.Add(envCorreio);


                        }
                        else
                        {
                            // Criação de um novo objeto de transporte
                            ItemTransportadora envTransportadora = new ItemTransportadora();
                            envTransportadora.remetenteId = 17291; // Campo Fixo
                            envTransportadora.cnpj = reader["CNPJ_EMPRESA"].ToString();
                            envTransportadora.encomendas = new List<encomendas>();

                            // Criação da encomenda
                            encomendas encomenda = new encomendas();
                            encomenda.servicoTipo = 1; // Serviço Expresso (Fornecido pela TotalExpress)
                            encomenda.entregaTipo = 0; // Entrega Normal
                            encomenda.peso = Math.Round(Convert.ToDecimal(reader["Peso"]), 2);
                            encomenda.volumes = Convert.ToInt32(reader["Volume"]);
                            encomenda.condFrete = "CIF"; // Campo Fixo
                            encomenda.pedido = $"{reader["CodEmpresa"].ToString()}_{reader["Pedido"].ToString()}"; // Concatenar Pedido e Empresa
                            encomenda.clienteCodigo = ""; // Enviar Vazio
                            encomenda.natureza = reader["Natureza"].ToString(); // Campo omitido
                            encomenda.volumesTipo = "CX"; // Fixo - Caixas
                            encomenda.icmsIsencao = Convert.ToInt32(reader["IcmsIsencao"]);

                            // Criação do destinatário
                            Destinatario dest = new Destinatario();
                            dest.nome = reader["Cliente"].ToString();
                            dest.cpfCnpj = reader["NFENTCPFCGC"].ToString();
                            dest.ie = reader["IE"].ToString(); ; // Atribuindo valor para IE

                            // Criação do endereço
                            endereco ender = new endereco();
                            ender.logradouro = reader["Endereco"].ToString();
                            ender.numero = reader["Numero"].ToString();
                            ender.complemento = reader["Complemento"].ToString();
                            ender.pontoReferencia = ""; // Campo vazio
                            ender.bairro = reader["Bairro"].ToString();
                            ender.cidade = reader["Cidade"].ToString();
                            ender.estado = reader["UF"].ToString();
                            ender.pais = "Brasil"; // Campo fixo
                            ender.cep = Convert.ToInt32(reader["CEPCliente"]);

                            // Atribuindo o endereço ao destinatário
                            dest.endereco = ender;
                            dest.email = reader["Email"].ToString();
                            dest.telefone1 = Convert.ToInt64(reader["Fone"]); // o vlaor que esta recebendo é 49999112376

                            //// Adicionando o destinatário à encomenda
                            encomenda.destinatario = dest;

                            // Cria o objeto docFiscal
                            docFiscal nota = new docFiscal();

                            // Inicializa a lista nfe
                            nota.nfe = new List<nfe>();

                            // Cria o objeto nfe1 e atribui os valores
                            nfe nfe1 = new nfe();
                            nfe1.nfeNumero = Convert.ToInt32(reader["nota"]);
                            nfe1.nfeSerie = Convert.ToInt32(reader["serie"]);
                            nfe1.nfeData = Convert.ToDateTime(reader["DataEmissao"]);
                            nfe1.nfeValTotal = Convert.ToDecimal(reader["nfeValTotal"]);
                            nfe1.nfeValProd = Convert.ToDecimal(reader["nfeValProd"]);
                            nfe1.nfeCfop = Convert.ToInt32(reader["nfeCfop"].ToString().Replace(".", ""));
                            nfe1.nfeChave = reader["xml"].ToString();

                            // Adiciona o objeto nfe1 à lista de NFe
                            nota.nfe.Add(nfe1);
                            //// Atribuindo o documento fiscal à encomenda
                            encomenda.docFiscal = nota;

                            // Adicionando a encomenda ao transporte
                            envTransportadora.encomendas.Add(encomenda);

                            // Adicionando o transporte à lista principal
                            ListTotalExpress.Itens.Add(envTransportadora);
                        }


                    }


                        ResultListTotalExprexx = ListTotalExpress;
                        ResultListCorreios = ListaCorreios;


                    
                }
                catch (Exception ex)
                {
                    resultados = "false";
                }
                finally
                {
                    conexao.desconectar();
                }
                try
                {
                    var ListAnyMark = new ClassAny
                    {
                        Itens = new List<ItensAny>()
                    };


                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = $@"SELECT  
                        T1.EmpCod AS Empresa,  
                        T1.PedVendaNumPedEnt AS PedMagento,  
                        T2.CtrlDFModForm AS Modelo,
                        T2.CtrlDFSerie AS Serie,  
                        T2.NFNum AS Numero,  
                        T5.NFeTransArqXml AS XmlArq,
                        T7.USERIDAnyMarket AS IDAny,  
                        T4.NFETransChvAcesso AS ChaveNF,  
                        T4.NFETransDtRec AS DataRec,  
                        T3.NFNatOpProd AS NatOp, 
                        T8.USEREnviadoAnyMarket as Situacao
                        FROM PED_VENDA T1
                    LEFT JOIN PED_VENDA_NOTA_FISCAL T2 
                        ON T1.EmpCod = T2.EmpCod 
                        AND T1.PedVendaNum = T2.PedVendaNum
                    INNER JOIN NOTA_FISCAL T3 
                        ON T2.EmpCod = T3.EmpCod 
                        AND T2.CtrlDFModForm = T3.CtrlDFModForm 
                        AND T2.CtrlDFSerie = T3.CtrlDFSerie 
                        AND T2.NFNum = T3.NFNum 
                        AND T3.NFCancelada = 'Não'
                    LEFT JOIN NOTA_FISCAL_ELETRONICA_TRANS T4 
                        ON T4.EmpCod = T3.EmpCod 
                        AND T4.CtrlDFModForm = T3.CtrlDFModForm 
                        AND T4.CtrlDFSerie = T3.CtrlDFSerie 
                        AND T4.NFNum = T3.NFNum 
                        AND T4.NFETransCodStatRet = 100
                    LEFT JOIN NFE_TRANS_ARQ_XML T5 
                        ON T4.EmpCod = T5.EmpCod 
                        AND T4.CtrlDFModForm = T5.CtrlDFModForm 
                        AND T4.CtrlDFSerie = T5.CtrlDFSerie 
                        AND T4.NFNum = T5.NFNum
                    INNER JOIN U_PED_VENDA T7 
                        ON T1.EmpCod = T7.EmpCod 
                        AND T1.PedVendaNum = T7.PedVendaNum
                    LEFT JOIN U_NOTA_FISCAL T8 
                        ON T3.EmpCod = T8.EmpCod 
                        AND T3.CtrlDFModForm = T8.CtrlDFModForm
                        AND T3.NFnum = T8.NFnum
                        AND T3.CtrlDFSerie = T8.CtrlDFSerie
                    WHERE 
                        ISNULL(T7.USERIDAnyMarket, '') <> '' 
                        AND (ISNULL(T8.USEREnviadoAnyMarket, '') = '' OR T8.USEREnviadoAnyMarket = 'Não')";

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read()) // Se houver resultado
                    {
                        HaItens = true;

                        string cfopValue = reader["NatOp"] != DBNull.Value ? reader["NatOp"].ToString() : "";

                        // Remove o ponto e vírgula, se existirem
                        cfopValue = cfopValue.Replace(".", "").Replace(",", "");

                        // Pega apenas os primeiros 4 dígitos
                        cfopValue = cfopValue.Length > 4 ? cfopValue.Substring(0, 4) : cfopValue;

                
                        ItensAny ItemAnys = new ItensAny
                        {
                            Empresa = reader["Empresa"] != DBNull.Value ? reader["Empresa"].ToString() : "",
                            PedMagento = reader["PedMagento"] != DBNull.Value ? reader["PedMagento"].ToString() : "",
                            PedAnyMark = reader["IDAny"] != DBNull.Value ? reader["IDAny"].ToString() : "",
                            Modelo = reader["Modelo"] != DBNull.Value ? reader["Modelo"].ToString() : "",
                            Serie = reader["Serie"] != DBNull.Value ? reader["Serie"].ToString() : "",
                            Numero = reader["Numero"] != DBNull.Value ? reader["Numero"].ToString() : "",
                            XmlArq = reader["XmlArq"] != DBNull.Value ? reader["XmlArq"].ToString() : "",
                            status = "INVOICED",
                            invoice = new InvoiceAny
                            {
                                accessKey = reader["ChaveNF"] != DBNull.Value ? reader["ChaveNF"].ToString() : "",
                                date = reader["DataRec"] != DBNull.Value ? Convert.ToDateTime(reader["DataRec"]) : DateTime.MinValue,


                                cfop = cfopValue
                            }
                        };

                        ListAnyMark.Itens.Add(ItemAnys);
                    }
                    ResultListAnyMark = ListAnyMark;

                    reader.Close();
                }
                catch (Exception ex)
                {
                    resultados = "true";
                }
                if (resultados != "false")
                {
                    Success = true;

                }
                else
                {
                    Success = false;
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




