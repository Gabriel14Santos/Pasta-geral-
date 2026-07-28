using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using beew4y.BPA.Essential;
using GetPedVendaAnyMarket2;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Reading api Magento getPedVendaIncrement_id")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Lendo api Magento getPedVendaIncrement_id")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Leer api Magento getPedVendaIncrement_id")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "Api Magento getPedVendaIncrement_id")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "Api Magento getPedVendaIncrement_id")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "Api Magento getPedVendaIncrement_id")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class GetPedVendaMagentoincrement_id : IStepTask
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

        [Output(PropertyType.Boolean, "HoraListaVazia")]
        [Translate(Idiom.English, "HoraListaVazia")]
        [Translate(Idiom.Portuguese, "HoraListaVazia")]
        [Translate(Idiom.Spanish, "HoraListaVazia")]
        public string HoraListaVazia { get; set; } = string.Empty;

        #endregion
        public void Execute(dynamic bo)
        {
            var classInfAdicionais = new ClassInfAdicionais();
            classInfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonInfAdicionais);


            var httpClientHandler = new HttpClientHandler();


            var filtro = "searchCriteria[filterGroups][0][filters][0][field]=" + classInfAdicionais.filtro1 + "&searchCriteria[filterGroups][0][filters][0][value]=" + classInfAdicionais.filtro1Inf
                + "&searchCriteria[filterGroups][0][filters][0][conditionType]=eq";

            var url = classInfAdicionais.dominio + classInfAdicionais.url + filtro;

            //https://biovittare2.cammino.digital//rest/V1/orders?searchCriteria[filterGroups][0][filters][0][field]=increment_id&searchCriteria[filterGroups][0][filters][0][value]=100554613&searchCriteria[filterGroups][0][filters][0][conditionType]=eq'
            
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
                                if (item.product_option?.extension_attributes != null && item.product_option.extension_attributes.custom_options.Count > 0 )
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

                            order.entrega_obs = order.extension_attributes.entrega_obs ?? "";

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
                            try
                            {
                                QTDRegistro = listaPedidos.Count();
                                Result = listaPedidos;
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

                    var statusCode = retornoteste;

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
