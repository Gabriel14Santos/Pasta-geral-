using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using PostPedVenda2;
using Newtonsoft.Json.Serialization;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Collections;
using System.Globalization;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO postInserirAlterar")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO postInserirAlterar")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO postInserirAlterar")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postInserirAlterar")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postInserirAlterar")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postInserirAlterar")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class postInserirAlterar : IStepTask
    {

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Token { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string Url { get; set; }

        [Input(PropertyType.String, "JsonDados")]
        [Translate(Idiom.English, "JsonDados")]
        [Translate(Idiom.Portuguese, "JsonDados")]
        [Translate(Idiom.Spanish, "JsonDados")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string JsonDados { get; set; }

        [Input(PropertyType.String, "JsonPedidoCompleto")]
        [Translate(Idiom.English, "JsonPedidoCompleto")]
        [Translate(Idiom.Portuguese, "JsonPedidoCompleto")]
        [Translate(Idiom.Spanish, "JsonPedidoCompleto")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public string JsonPedidoCompleto { get; set; }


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
                    Conexao conexao = new Conexao(Base);
                    var Dados = JsonConvert.DeserializeObject<jsonRetorno>(JsonDados);
                    dynamic dadosPedido = JsonConvert.DeserializeObject(JsonPedidoCompleto);
                    ClassAlvo classAlvo = new ClassAlvo();

                    classAlvo.Numero = Dados.Numero;
                    classAlvo.pedVendaUserFieldsObject = new pedVendaUserFieldsObject();
                    if (dadosPedido.TipoPed != "Programado")
                    {
                        if (Dados.Tipo == "Abate")
                        {

<<<<<<< HEAD
                            classAlvo.pedVendaUserFieldsObject.UserEntrou_Processo_Comissao = "Sim";
                            double percentualCom = 0;
=======
                           
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = conexao.conectar();
                            cmd.CommandText = "SELECT PercentualComissao = CASE WHEN COUNT(VO.VendOrcPercPartVenda) > 0 THEN ISNULL(MAX(VO.VendOrcPercPartVenda), 0) ELSE 0 END "
                            + " FROM Ped_venda P "
                            + " INNER JOIN Item_ped_venda I ON P.pedvendanum = I.pedvendanum "
                            + " INNER JOIN VEND_ORC VO ON VO.Orcnum = I.ItPedVendaProcNum "
                            + " INNER JOIN U_VEND_ORC UVO ON VO.Orcnum = UVO.Orcnum "
                            + " INNER JOIN VENDEDOR V ON VO.VendCod = V.VendCod "
                            + " WHERE I.Pedvendanum = @Pedido "
                            + " AND I.EmpCod = @EmpCod "
                            + " AND V.VendClasseCod = '0000006' " // Classe da AGENCIA 
                            + " AND UVO.USERDesconto_Valor_Agencia = 'Sim' "; //  Define Se Abate o Valor 
                            cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                            cmd.Parameters["@Pedido"].Value = Dados.Numero;
                            cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                            cmd.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                            SqlDataReader retorno = cmd.ExecuteReader();
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24

                            if (dadosPedido.ModuloOrigem == "Orçamento")
                            {
<<<<<<< HEAD
=======
                                percentualCom = Convert.ToDouble(retorno["PercentualComissao"]);

                            }
                            conexao.desconectar();
                        }
                        else if (dadosPedido.ModuloOrigem == "Desmembrado")
                        {

                          
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = conexao.conectar();
                            cmd.CommandText = "SELECT PercentualComissao = CASE WHEN COUNT(VO.VendOrcPercPartVenda) > 0 THEN ISNULL(MAX(VO.VendOrcPercPartVenda), 0) ELSE 0 END "
                            + " FROM Ped_venda P "
                            + " INNER JOIN Item_ped_venda I ON P.PedVendaRef = I.pedvendanum "
                            + " INNER JOIN VEND_ORC VO ON VO.Orcnum = I.ItPedVendaProcNum "
                            + " INNER JOIN U_VEND_ORC UVO ON VO.Orcnum = UVO.Orcnum "
                            + " INNER JOIN VENDEDOR V ON VO.VendCod = V.VendCod "
                            + " WHERE P.Pedvendanum = @Pedido "
                            + " AND I.EmpCod = @EmpCod "
                            + " AND V.VendClasseCod = '0000006' " // Classe da AGENCIA 
                            + " AND UVO.USERDesconto_Valor_Agencia = 'Sim' "; //  Define Se Abate o Valor 
                            cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                            cmd.Parameters["@Pedido"].Value = Dados.Numero;
                            cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                            cmd.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                            SqlDataReader retorno = cmd.ExecuteReader();

                            while (retorno.Read())
                            {
                                percentualCom = Convert.ToDouble(retorno["PercentualComissao"]);

                            }
                            conexao.desconectar();
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24


                                SqlCommand cmd = new SqlCommand();
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = "SELECT PercentualComissao = CASE WHEN COUNT(VO.VendOrcPercPartVenda) > 0 THEN ISNULL(MAX(VO.VendOrcPercPartVenda), 0) ELSE 0 END "
                                + " FROM Ped_venda P "
                                + " INNER JOIN Item_ped_venda I ON P.pedvendanum = I.pedvendanum "
                                + " INNER JOIN VEND_ORC VO ON VO.Orcnum = I.ItPedVendaProcNum "
                                + " INNER JOIN U_VEND_ORC UVO ON VO.Orcnum = UVO.Orcnum "
                                + " INNER JOIN VENDEDOR V ON VO.VendCod = V.VendCod "
                                + " WHERE I.Pedvendanum = @Pedido "
                                + " AND I.EmpCod = @EmpCod "
                                + " AND V.VendClasseCod = '0000006' " // Classe da AGENCIA 
                                + " AND UVO.USERDesconto_Valor_Agencia = 'Sim' "; //  Define Se Abate o Valor 
                                cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                                cmd.Parameters["@Pedido"].Value = Dados.Numero;
                                cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                                cmd.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                                SqlDataReader retorno = cmd.ExecuteReader();

<<<<<<< HEAD
=======
                           
                            SqlCommand cmd = new SqlCommand();
                            cmd.Connection = conexao.conectar();
                            cmd.CommandText = "SELECT PercentualComissao = CASE WHEN COUNT(VO.VendOrcPercPartVenda) > 0 THEN ISNULL(MAX(VO.VendOrcPercPartVenda), 0) ELSE 0 END "
                             + "FROM Ped_venda P "
                             + "INNER JOIN Item_ped_venda I ON P.pedvendanum = I.pedvendanum "
                             + "INNER JOIN Item_Contrato IC ON I.ItPedVendaProcNum = IC.ContratoNum "
                             + "INNER JOIN VEND_ORC VO ON VO.Orcnum = IC.OrcNum "
                             + "INNER JOIN U_VEND_ORC UVO ON VO.Orcnum = UVO.Orcnum "
                             + "INNER JOIN VENDEDOR V ON VO.VendCod = V.VendCod "
                             + "WHERE P.Pedvendanum = @Pedido "
                             + "AND I.EmpCod = @EmpCod "
                             + "AND V.VendClasseCod = '0000006' "  // Classe da AGENCIA
                             + "AND UVO.USERDesconto_Valor_Agencia = 'Sim';";  // Define Se Abate o Valor
                            cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                            cmd.Parameters["@Pedido"].Value = Dados.Numero;
                            cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                            cmd.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                            // Executar o comando e ler o resultado
                            SqlDataReader retorno = cmd.ExecuteReader();

                            if (retorno.HasRows)
                            {
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24
                                while (retorno.Read())
                                {
                                    percentualCom = Convert.ToDouble(retorno["PercentualComissao"]);

<<<<<<< HEAD
                                }
                                conexao.desconectar();
                            }
                            else if (dadosPedido.ModuloOrigem == "Desmembrado")
                            {


                                SqlCommand cmd = new SqlCommand();
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = "SELECT PercentualComissao = CASE WHEN COUNT(VO.VendOrcPercPartVenda) > 0 THEN ISNULL(MAX(VO.VendOrcPercPartVenda), 0) ELSE 0 END "
                                + " FROM Ped_venda P "
                                + " INNER JOIN Item_ped_venda I ON P.PedVendaRef = I.pedvendanum "
                                + " INNER JOIN VEND_ORC VO ON VO.Orcnum = I.ItPedVendaProcNum "
                                + " INNER JOIN U_VEND_ORC UVO ON VO.Orcnum = UVO.Orcnum "
                                + " INNER JOIN VENDEDOR V ON VO.VendCod = V.VendCod "
                                + " WHERE P.Pedvendanum = @Pedido "
                                + " AND I.EmpCod = @EmpCod "
                                + " AND V.VendClasseCod = '0000006' " // Classe da AGENCIA 
                                + " AND UVO.USERDesconto_Valor_Agencia = 'Sim' "; //  Define Se Abate o Valor 
                                cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                                cmd.Parameters["@Pedido"].Value = Dados.Numero;
                                cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                                cmd.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                                SqlDataReader retorno = cmd.ExecuteReader();

                                while (retorno.Read())
                                {
                                    percentualCom = Convert.ToDouble(retorno["PercentualComissao"]);

                                }
                                conexao.desconectar();


                            }
                            /// Aguardando  retorno do Chamado @@
                            else if (dadosPedido.ModuloOrigem == "Contrato")
                            {


                                SqlCommand cmd = new SqlCommand();
                                cmd.Connection = conexao.conectar();
                                cmd.CommandText = "SELECT PercentualComissao = CASE WHEN COUNT(VO.VendOrcPercPartVenda) > 0 THEN ISNULL(MAX(VO.VendOrcPercPartVenda), 0) ELSE 0 END "
                                 + "FROM Ped_venda P "
                                 + "INNER JOIN Item_ped_venda I ON P.pedvendanum = I.pedvendanum "
                                 + "INNER JOIN Item_Contrato IC ON I.ItPedVendaProcNum = IC.ContratoNum "
                                 + "INNER JOIN VEND_ORC VO ON VO.Orcnum = IC.OrcNum "
                                 + "INNER JOIN U_VEND_ORC UVO ON VO.Orcnum = UVO.Orcnum "
                                 + "INNER JOIN VENDEDOR V ON VO.VendCod = V.VendCod "
                                 + "WHERE P.Pedvendanum = @Pedido "
                                 + "AND I.EmpCod = @EmpCod "
                                 + "AND V.VendClasseCod = '0000006' "  // Classe da AGENCIA
                                 + "AND UVO.USERDesconto_Valor_Agencia = 'Sim';";  // Define Se Abate o Valor
                                cmd.Parameters.Add("@Pedido", SqlDbType.VarChar);
                                cmd.Parameters["@Pedido"].Value = Dados.Numero;
                                cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                                cmd.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                                // Executar o comando e ler o resultado
                                SqlDataReader retorno = cmd.ExecuteReader();

                                if (retorno.HasRows)
                                {
                                    while (retorno.Read())
                                    {
                                        percentualCom = Convert.ToDouble(retorno["PercentualComissao"]);
                                    }
                                }
                                conexao.desconectar();


                            }
=======

                            }

                        if (percentualCom > 0 /* && dadosPedido.ModuloOrigem != "Contrato"*/)
                        {

                            double valorTotalAbatimento = 0; // inicializar a variável para somar os valores
                            double valorComiCalculado = 0;
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24

                            classAlvo.pedVendaUserFieldsObject.UserGero_Abate_Agencia = "Sim";
                            classAlvo.pedVendaUserFieldsObject.UserAliquota_Abate_Agencia = percentualCom.ToString("F2") + "%";

                            // Inicio das alterações dos itens 
                            var listaItens = new List<Itens>(); // nova lista de itens 

                            foreach (var item in dadosPedido.ItemPedVendaChildList)
                            {
<<<<<<< HEAD

                                double valorTotalAbatimento = 0; // inicializar a variável para somar os valores
                                double valorComiCalculado = 0;

                                classAlvo.pedVendaUserFieldsObject.UserGero_Abate_Agencia = "Sim";
                                classAlvo.pedVendaUserFieldsObject.UserAliquota_Abate_Agencia = percentualCom.ToString("F2") + "%";
=======
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24


                                double porcentagemComponent = 0;
                                double valorComponente = 0;
                                double porcentagemDesc = item.PercentualDescontoGeral;
                                double novoValorunitario = 0;
                                double valorDif = 0;
                                string descricao = item.DescricaoNotaFiscal;
                                double valorTotal = item.ValorTotal;
                                valorComiCalculado = (valorTotal / 100) * percentualCom;
                                valorTotalAbatimento += valorComiCalculado; // somar o valorComiCalculado ao valorTotalAbatimento
                                double valorBase = item.ValorUnitarioBase;
                                double novoValorBase = valorBase - (valorBase / 100) * percentualCom;

                                // Calcular porcentagemComponent
                                if (dadosPedido.ModuloOrigem != "Contrato")

                                {
<<<<<<< HEAD


                                    double porcentagemComponent = 0;
                                    double valorComponente = 0;
                                    double porcentagemDesc = item.PercentualDescontoGeral;
                                    double novoValorunitario = 0;
                                    double valorDif = 0;
                                    string descricao = item.DescricaoNotaFiscal;
                                    double valorTotal = item.ValorTotal;
                                    valorComiCalculado = (valorTotal / 100) * percentualCom;
                                    valorTotalAbatimento += valorComiCalculado; // somar o valorComiCalculado ao valorTotalAbatimento
                                    double valorBase = item.ValorUnitarioBase;
                                    double novoValorBase = valorBase - (valorBase / 100) * percentualCom;

                                    // Calcular porcentagemComponent
                                    if (dadosPedido.ModuloOrigem != "Contrato")

=======
                                    foreach (var itemComp in item.ItemCompPvPedVendaChildList)
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24
                                    {
                                        porcentagemComponent += itemComp.ComponentePrecoVenda.ToObject<double>();
                                    }
<<<<<<< HEAD
                                    else
                                    {
                                        porcentagemComponent = 0;
                                    }

                                    // Calcular valorComponente e valorDif se houver desconto ou porcentagemComponent definida
                                    if (porcentagemDesc > 0 || porcentagemComponent > 0)
                                    {
                                        valorComponente = (novoValorBase / 100) * porcentagemComponent;
                                        valorDif = (novoValorBase - valorComponente) * (porcentagemDesc / 100);
                                    }

                                    novoValorunitario = (novoValorBase - valorComponente) - valorDif;
                                    double valorDescontoGeral = valorComponente + valorDif;
                                    valorDescontoGeral = Math.Round(valorDescontoGeral, 4);
                                    novoValorBase = Math.Round(novoValorBase, 4);
                                    novoValorunitario = Math.Round(novoValorBase, 4);
                                    // Criação de Objeto pra incluir na lista 
                                    var novoItem = new Itens
                                    {
                                        Operacao = "A",
                                        CodigoProduto = item.CodigoProduto,
                                        Sequencia = item.Sequencia,
                                        ValorUnitarioBase = novoValorBase,
                                        ValorUnitario = novoValorunitario,
                                        ValorDescontoGeral = valorDescontoGeral,
                                        itemPedVendaUserFieldsObject = new ItemPedVendaUserFieldsObject
                                        {
                                            UserValor_Abate_Calculado = valorComiCalculado
                                        }
                                    };
                                    listaItens.Add(novoItem);
                                }
                                classAlvo.Itens = listaItens;

                                string textoBaseDadosAdd = " ";
                                //select para Pegar a descrição (Texto em Texto/Historico) do pedido

                                Conexao conexaoSecundaria = new Conexao(Base);
                                SqlCommand cmdTexto = new SqlCommand();
                                cmdTexto.Connection = conexao.conectar();
                                cmdTexto.CommandText = "SELECT PedVendaTexto FROM TEXTO_PED_VENDA WHERE EmpCod = @EmpCod AND Pedvendanum = @Pedido";
                                cmdTexto.Parameters.Add("@Pedido", SqlDbType.VarChar);
                                cmdTexto.Parameters["@Pedido"].Value = Dados.Numero;
                                cmdTexto.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                                cmdTexto.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                                SqlDataReader retornoTexto = cmdTexto.ExecuteReader();

                                while (retornoTexto.Read())
=======
                                }
                                else
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24
                                {
                                    porcentagemComponent = 0;
                                }

                                // Calcular valorComponente e valorDif se houver desconto ou porcentagemComponent definida
                                if (porcentagemDesc > 0 || porcentagemComponent > 0)
                                {
                                    valorComponente = (novoValorBase / 100) * porcentagemComponent;
                                    valorDif = (novoValorBase - valorComponente) * (porcentagemDesc / 100);
                                }

                                novoValorunitario = (novoValorBase - valorComponente) - valorDif;
                                double valorDescontoGeral = valorComponente + valorDif;
                                valorDescontoGeral = Math.Round(valorDescontoGeral, 4);
                                novoValorBase = Math.Round(novoValorBase, 4);
                                novoValorunitario = Math.Round(novoValorBase, 4);
                                // Criação de Objeto pra incluir na lista 
                                var novoItem = new Itens
                                {
                                    Operacao = "A",
                                    CodigoProduto = item.CodigoProduto,
                                    Sequencia = item.Sequencia,
                                    ValorUnitarioBase = novoValorBase,
                                    ValorUnitario = novoValorunitario,
                                    ValorDescontoGeral = valorDescontoGeral,
                                    itemPedVendaUserFieldsObject = new ItemPedVendaUserFieldsObject
                                    {
                                        UserValor_Abate_Calculado = valorComiCalculado
                                    }
                                };
                                listaItens.Add(novoItem);
                            }
                            classAlvo.Itens = listaItens;

                            string textoBaseDadosAdd = " ";
                            //select para Pegar a descrição (Texto em Texto/Historico) do pedido

<<<<<<< HEAD
                            }
                        }
                        if (Dados.Tipo == "GerouOrdem")
                        {
                            classAlvo.pedVendaUserFieldsObject.UserGerouOrdServ = Dados.Info;
                        }
=======
                            Conexao conexaoSecundaria = new Conexao(Base);
                            SqlCommand cmdTexto = new SqlCommand();
                            cmdTexto.Connection = conexao.conectar();
                            cmdTexto.CommandText = "SELECT PedVendaTexto FROM TEXTO_PED_VENDA WHERE EmpCod = @EmpCod AND Pedvendanum = @Pedido";
                            cmdTexto.Parameters.Add("@Pedido", SqlDbType.VarChar);
                            cmdTexto.Parameters["@Pedido"].Value = Dados.Numero;
                            cmdTexto.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                            cmdTexto.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();
                            SqlDataReader retornoTexto = cmdTexto.ExecuteReader();

                            while (retornoTexto.Read())
                            {
                                textoBaseDadosAdd = retornoTexto["PedVendaTexto"] != DBNull.Value ? retornoTexto["PedVendaTexto"].ToString() : " ";
                            }

                            conexaoSecundaria.desconectar();

                            string novoTextoDadosAdd = $"{textoBaseDadosAdd} - Desconto R$ {valorTotalAbatimento:F2}";

                            //UpDate de alteração Descrição 
                            Conexao conexaoTerciaria = new Conexao(Base);
                            SqlCommand cmdUpdate = new SqlCommand();
                            cmdUpdate.Connection = conexaoTerciaria.conectar();
                            cmdUpdate.CommandText = "UPDATE TEXTO_PED_VENDA SET PedVendaTexto = @NovoTexto WHERE Pedvendanum = @Pedido AND EmpCod = @EmpCod";
                            cmdUpdate.Parameters.Add("@NovoTexto", SqlDbType.VarChar);
                            cmdUpdate.Parameters["@NovoTexto"].Value = novoTextoDadosAdd;
                            cmdUpdate.Parameters.Add("@Pedido", SqlDbType.VarChar);
                            cmdUpdate.Parameters["@Pedido"].Value = Dados.Numero;
                            cmdUpdate.Parameters.Add("@EmpCod", SqlDbType.VarChar);
                            cmdUpdate.Parameters["@EmpCod"].Value = dadosPedido.CodigoEmpresaFilial.ToString();

                            // Executa o comando de atualização
                            int rowsAffected = cmdUpdate.ExecuteNonQuery();

                            conexaoTerciaria.desconectar();

                                                }
                        if (Dados.Tipo == "GerouOrdem")
                        {
                            classAlvo.pedVendaUserFieldsObject.UserGerouOrdServ = Dados.Info;
                        }
>>>>>>> 03e134dc8bbb4b75fe297780057973b4786dab24


                        var json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        });

                        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                        var result = client.PostAsync(Url, stringContent).Result;
                        var content = result.Content.ReadAsStringAsync().Result;
                        Result = result;
                        TemRegistro = true;
                        Success = false;
                        dynamic testex = JsonConvert.DeserializeObject(content);
                        Message = testex.FriendlyInnerExceptionMessage;
                        if (Message != null)
                        {
                            Message = testex.Message;
                        }
                        else
                        {
                            Success = true;
                            TemRegistro = false;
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
        internal class JsonString
        {
        }
    }
}
