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
using System.Data;
using System.Collections;
using System.Net.Http;
using System.Net.Http.Headers;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api Magento getPedVenda")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendo api Magento getPedVenda")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api Magento getPedVenda")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api Magento getPedVenda")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api Magento getPedVenda")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api Magento getPedVenda")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GetPedVendaMagento : IStepTask
    {
        [Input(PropertyType.String, "JsonInfAdicionais")]
        [Translate(Idiom.English, "JsonInfAdicionais")]
        [Translate(Idiom.Portuguese, "JsonInfAdicionais")]
        [Translate(Idiom.Spanish, "JsonInfAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string JsonInfAdicionais { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Base { get; set; }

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
        public object Result { get; set; } = null;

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

        [Output(PropertyType.String, "WrongMessage")]
        [Translate(Idiom.English, "WrongMessage")]
        [Translate(Idiom.Portuguese, "MensagemErro")]
        [Translate(Idiom.Spanish, "MensagemErro")]
        public string WrongMessage { get; set; } = string.Empty;

        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;

        [Output(PropertyType.String, "HoraListaVazia")]
        [Translate(Idiom.English, "HoraListaVazia")]
        [Translate(Idiom.Portuguese, "HoraListaVazia")]
        [Translate(Idiom.Spanish, "HoraListaVazia")]
        public string HoraListaVazia { get; set; } = string.Empty;

        #endregion
        public void Execute(dynamic bo)
        {
            var classInfAdicionais = new ClassInfAdicionais();
            classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonInfAdicionais);


            DateTime dataConvertida = DateTime.Parse(classInfAdicionais.filtro1Inf);
            dataConvertida = dataConvertida.AddHours(3);

            string filter1 = classInfAdicionais.filtro1;
            string filter2 = classInfAdicionais.filtro2;

            //            string datafilter1 = classInfAdicionais.filtro1Inf;
            string datafilter1 = dataConvertida.ToString("yyyy/MM/dd HH:mm:ss");

            string datafilter2 = classInfAdicionais.filtro2Inf;


            var httpClientHandler = new HttpClientHandler();


            var filtro = "searchCriteria[filterGroups][0][filters][0][field]=" + classInfAdicionais.filtro1 + "&searchCriteria[filterGroups][0][filters][0][conditionType]=gteq&order=" + classInfAdicionais.filtro1 
                + "&searchCriteria[filterGroups][2][filters][0][field]=" + classInfAdicionais.filtro2Inf + "&searchCriteria[filterGroups][2][filters][0][value]=0&searchCriteria[filterGroups][2][filters][0][conditionType]=" 
                + "gt&dir=asc&searchCriteria[filterGroups][0][filters][0][value]=";

            var url = classInfAdicionais.dominio + classInfAdicionais.url + filtro + datafilter1 + "&searchCriteria[currentPage]=1&searchCriteria[pageSize]=5"; // + "'";

            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>

            {
                return true;
            };

            using (var client = new HttpClient(httpClientHandler))
            {
                client.Timeout = TimeSpan.FromMinutes(3); // aumenta o tempo limite
                if (!string.IsNullOrEmpty(classInfAdicionais.token))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", classInfAdicionais.token);

                var result = client.GetAsync(url).Result;
             var retornoteste = result.StatusCode;
                var content = result.Content.ReadAsStringAsync().Result;

                // Executar a requisição
                List<ClassRecebPed> listaSaida = new List<ClassRecebPed>();
                //var response = client.Execute(result);

                if (result.IsSuccessStatusCode)
                {
                    string jsonResponse = content;
                    var token = JToken.Parse(jsonResponse);

                    if (token.Type == JTokenType.Object)
                    {

                        // Lê o JSON original
                        JObject original = JObject.Parse(content);

                        // Pega apenas o array interno "items"
                        JArray apenasItems = (JArray)original["items"];

                        // Converte de volta para JSON puro
                        string novoJson = apenasItems.ToString();

                        // Converte o JSON para um array
                        JArray pedidos = JArray.Parse(novoJson);

                        // Conta quantos pedidos existem
                        int totalPedidos = pedidos.Count;

                        // Desserializa o JSON para um JObject
                        List<ClassRecebPed> listaPedidos = new List<ClassRecebPed>();
                        // List<ClassRecebPed> listaSaida = new List<ClassRecebPed>();

                        StringBuilder listaIncrementIds = new StringBuilder();

                        foreach (var property in pedidos)
                        {
                            // Converte para a classe ClassRecebPed
                            ClassRecebPed order = property.ToObject<ClassRecebPed>();

                            // Captura do método de envio
                            var shippingMethod = property
                                ["extension_attributes"]?
                                ["shipping_assignments"]?
                                [0]?
                                ["shipping"]?
                                ["method"]?
                                .ToString();

                            // Garante atribuição apenas se existir
                            if (!string.IsNullOrEmpty(shippingMethod))
                            {
                                order.method = shippingMethod;
                            }
                            else
                            {
                                order.method = "Não Localizado";
                            }

                            listaPedidos.Add(order);
                         

                            // Usando for ao invés de foreach para permitir modificações diretas
                            for (int i = 0; i < order.items.Count; i++)
                            {
                                var item = order.items[i]; // Acessando item diretamente pelo índice

                                // Verificar se "product_options" e "options" existem
                                if (item.product_option?.extension_attributes != null && item.product_option.extension_attributes.custom_options.Count > 0)
                                {
                                    // Buscar a primeira opção disponível dentro da lista de opções
                                    var saborOption = item.product_option.extension_attributes.custom_options[0].option_value;

                                    // Atribuir o sabor, se encontrado
                                    item.sabor = saborOption;

                                    // Remover o campo "product_options" independentemente de ter sabor ou não
                                    item.product_option = null;
                                }
                                else
                                {
                                    // Caso "product_options" ou "options" não existam, atribuir vazio
                                    item.sabor = "";
                                }
                            }
                            PaymentInfoMapped mapped = PaymentInfoMapped.FromList(order.extension_attributes.payment_additional_info);
                            order.installments = mapped.CcInstallments;

                            order.produzir_em = order.extension_attributes.produzir_em;

                            order.entrega_obs = order.extension_attributes.entrega_obs?? "";


                            Console.WriteLine(order.increment_id);
                            // Adiciona o increment_id à string se não for nulo
                            if (!string.IsNullOrEmpty(order.increment_id))
                            {
                                if (listaIncrementIds.Length > 0)
                                    listaIncrementIds.Append(", ");

                                listaIncrementIds.Append($"'{order.increment_id}'");
                            }
                        }

                        //// Ver lista no CW
                        //string listaPedidosJson = JsonConvert.SerializeObject(listaPedidos, Formatting.Indented);

                        //// Exibe o conteúdo da lista no console
                        //Console.WriteLine(listaPedidosJson);

                        // Verifica se listaIncrementIds tem conteúdo antes de executar o SQL
                        if (listaIncrementIds.Length > 0)
                        {
                            // Inicializando a conexão
                            Conexao conexao = new Conexao(Base);
                            SqlConnection con = conexao.conectar();  // Abrindo a conexão

                            SqlCommand cmd = new SqlCommand
                            {
                                Connection = con,  // Associando a conexão ao comando
                                CommandText = @"
                                SELECT PEDIDO_MAGENTO FROM (SELECT PEDIDO_MAGENTO FROM USER_TABELA_ERROS
                                UNION ALL
                                SELECT PEDVENDANUMPEDENT FROM PED_VENDA
                                WHERE ISNULL(PEDVENDANUMPEDENT,'') <> '') TAB
                                WHERE PEDIDO_MAGENTO IN (" + listaIncrementIds.ToString() + @")"
                            };
                            try
                            {

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    // Criar uma lista para armazenar os PEDIDO_MAGENTO que estão na tabela USER_TABELA_ERROS
                                    List<string> pedidosComErro = new List<string>();

                                    // Preencher a lista pedidosComErro com os resultados da consulta
                                    while (reader.Read())
                                    {
                                        // Obter o PEDIDO_MAGENTO e adicionar à lista
                                        pedidosComErro.Add(reader["PEDIDO_MAGENTO"].ToString());
                                    }

                                    // Remover os itens da listaPedidos que têm o PEDIDO_MAGENTO presente na lista pedidosComErro
                                    listaSaida = listaPedidos.Where(pedido => !pedidosComErro.Contains(pedido.increment_id)).OrderBy(pedido => pedido.updated_at).ToList();

                                    // Contar os itens restantes
                                    int quantidadeRestante = listaSaida.Count;

                                    // Verificar se há itens restantes na lista
                                    if (quantidadeRestante > 0)
                                    {
                                        // Define a quantidade de registros e a lista final de resultados
                                        QTDRegistro = listaSaida.Count();
                                        Result = listaSaida;

                                    }
                                    else
                                    {
                                        foreach (var List in listaPedidos)
                                        {
                                            HoraListaVazia = List.updated_at.ToString();
                                            QTDRegistro = 0;
                                            Result = null;
                                        }

                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Success = false;
                                QTDRegistro = 0;
                                Result = null;
                                WrongMessage = "Erro ao executar o comando SQL: " + ex.Message;
                            }
                        }
                    }
                    else
                    {

                        QTDRegistro = 0;
                        Result = listaSaida;
                    }


                }
                else
                {
                    Success = false;
                    QTDRegistro = 0;
                    Result = null;

                    var statusCode = retornoteste; //(int)response.StatusCode;

                    if (!string.IsNullOrEmpty(content))
                    {
                        WrongMessage = $@"Plugin GetPedVendaMagento
				                    Operação: Erro no Retorno Get magento.
                                    Mensagem: Erro retornado pela API - Cod de retorno {statusCode}: {content}.
					                Tipo: API";
                    }
                    else
                    {
                        WrongMessage = $@"Plugin GetPedVendaMagento
				                    Operação: Erro no Retorno Get magento.
                                    Mensagem: Erro desconhecido. A resposta da API está vazia. Cod de Erro {statusCode}.
					                Tipo: API";
                    }

                }

            }
        }
    }
}





////Incialização de variavel 
//bo.titulo = "";
//bo.assunto = "";
//bo.msgErro = "";
//bo.listnull = true;
//bo.registro = result.QTDRegistro;
//bo.xxxx = result.HoraListaVazia;

//bo.SucessoMagenta = result.Success;
//bo.listaConsulta = "";
//bo.dataListaVazia = "";

////if (bo.registro > 0)
////{

////bo.total = result;

//if (bo.SucessoMagenta)
//{

//    bo.horaListasaida = result.HoraListaVazia;
//    if (!string.IsNullOrEmpty(bo.horaListasaida))
//    {
//        bo.listnull = false;
//        // Atribui o valor completo da data e hora
//        bo.dataHoraCompleta = bo.horaListasaida;

//        // Converte a data e hora completas para um objeto DateTime
//        bo.dataHoraCompleta = DateTime.ParseExact(bo.dataHoraCompleta, "yyyy-MM-dd HH:mm:ss", null);

//        // Subtrai 3 horas
//        bo.dataHoraCompleta = bo.dataHoraCompleta.AddHours(-3);

//        // Converte de volta para string no formato desejado
//        bo.dataHoraAjustada = bo.dataHoraCompleta.ToString("yyyy-MM-dd HH:mm:ss");

//        // Realiza o Split para separar data e hora ajustadas
//        bo.partes = bo.dataHoraAjustada.Split(' ');
//        bo.novaData = bo.partes[0];  // Data ajustada
//        bo.novaHora = bo.partes[1];  // Hora ajustada

//    }
//    else
//    {
//        bo.novaData = bo.dataRetorno;
//        bo.novaHora = bo.horaRetorno;
//    }


//    //Exemplo
//    //Um registro: 'Pedido01'
//    //Dois registros ou mais: 'Pedido01','Pedido02'
//    if (bo.registro > 0)
//    {
//        bo.ListaMagento = JsonConvert.SerializeObject(bo.resultado);
//        bo.resultado = result.Result;
//        foreach (var item in bo.resultado)
//        {

//            if (!string.IsNullOrEmpty(bo.listaConsulta))
//            {
//                bo.listaConsulta += "'%2C'";
//            }

//            // Adiciona o increment_id ao bo.listaConsulta
//            bo.listaConsulta += item.increment_id;
//            bo.dataListaVazia = item.updated_at;

//        }
//    }
//    // Envolve o resultado final com aspas simples
//    if (!string.IsNullOrEmpty(bo.listaConsulta))
//    {
//        bo.listaConsulta = "'" + bo.listaConsulta + "'";
//    }

//}
//else
//{
//    bo.msgErro = result.WrongMessage;
//    bo.registro = 0;
//    bo.titulo = "Erro na execução de proecsso magento";
//    bo.assunto = $@"
//Segue dados para análise:

//Dados para execução de teste:
//- Hora de execução: {bo.JsonInfPedido.Filtro1Inf}

//- consumerKey: {bo.JsonInfPedido.consumerKey}
//- consumerSecret: {bo.JsonInfPedido.consumerSecret}
//- accessToken: {bo.JsonInfPedido.accessToken}
//- tokenSecret: {bo.JsonInfPedido.tokenSecret}
//- Domínio: {bo.JsonInfPedido.dominio}
//- URL: {bo.JsonInfPedido.url}
//- Filtro 1: {bo.JsonInfPedido.filtro1} -> {bo.JsonInfPedido.Filtro1Inf}
//- Filtro 2: {bo.JsonInfPedido.filtro2} -> {bo.JsonInfPedido.filtro2Inf}

//Mensagem:
//O processo foi finalizado e a variável foi resetada. Aguardando análise!

// Erro no Get : {bo.msgErro}
//";
//}
////}
////else
////{
////   bo.listnull = false;
////}
///













