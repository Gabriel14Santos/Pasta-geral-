using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{

    public class ClassPedSite
    {
        public string CODIGO_GERAL { get; set; }
        public string CODIGO_EMPRESA { get; set; }
        public string EMPRESA { get; set; }
        public string CODIGO_UNIDADE { get; set; }
        public string UNIDADE { get; set; }
        public List<EXAMES> EXAMES { get; set; }
    }

    public class EXAMES
    {
        public string CODIGO_FUNCIONARIO { get; set; }
        public string FUNCIONARIO { get; set; }
        public string TIPOEXAME { get; set; }
        public string DATA_FICHA { get; set; }
        public string CODIGO_EXAME { get; set; }
        public string EXAME { get; set; }
        public string DATA_RESULTADO { get; set; }
        public string CODIGO_PRESTADOR { get; set; }
        public string PRESTADOR { get; set; }
        public string VALOR_PAGAR { get; set; }
        public string VALOR_COBRAR { get; set; }
        public string DATA_CONTAGEM { get; set; }
        public string ORIGEM_VALOR { get; set; }
    }

    public class ClassInfAdicionais
    {
        [JsonProperty("CODIGOENTIDADE")]
        public string CODIGOENTIDADE { get; set; }

        [JsonProperty("CODIGO_GERAL")]
        public string CODIGO_GERAL { get; set; }

        [JsonProperty("TIPOPJPF")]
        public string TIPOPJPF { get; set; }

        [JsonProperty("EMPRESAPROCESSO")]
        public string EMPRESAPROCESSO { get; set; }

        [JsonProperty("CODENTRANS")]
        public string CODENTRANS { get; set; }



        [JsonProperty("ENDFAT")]
        public string ENDFAT { get; set; }

        [JsonProperty("DATA")]
        public string DATA { get; set; }


        [JsonProperty("DESCENTREGA")]
        public string DESCENTREGA { get; set; }
        
        [JsonProperty("METPAGAMENTO")]
        public string METPAGAMENTO { get; set; }

        [JsonProperty("FRETE")]
        public string FRETE { get; set; }

        [JsonProperty("NOMESHOP")]
        public string NOMESHOP { get; set; }

        [JsonProperty("VALOR_TOTAL")]
        public string VALOR_TOTAL { get; set; }

        [JsonProperty("TOTAL_DESCONTO")]
        public string TOTAL_DESCONTO { get; set; }

        [JsonProperty("CUPOM")]
        public string CUPOM { get; set; }

        [JsonProperty("DOMINIO")]
        public string DOMINIO { get; set; }

        [JsonProperty("CONSUMERKEY")]
        public string CONSUMERKEY { get; set; }

        [JsonProperty("CONSUMERSECRET")]
        public string CONSUMERSECRET { get; set; }

        [JsonProperty("ACCESSTOKEN")]
        public string ACCESSTOKEN { get; set; }

        [JsonProperty("TOKENSECRET")]
        public string TOKENSECRET { get; set; }



        // Lista de itens do pedido
        [JsonProperty("order_items")]
        public List<OrderItem> OrderItems { get; set; }

        public ClassInfAdicionais()
        {
            // Inicializar a lista de itens do pedido
            OrderItems = new List<OrderItem>();
        }
    }

    public class OrderItem
    {
        public int Sequencia { get; set; }  // Sequência do item
        public string ProdCodEstr { get; set; }  // Código Estrutural do Produto (vai ser preenchido pelo SQL)

        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [JsonProperty("parent_item_id")]
        public string ParentItemId { get; set; }

        [JsonProperty("sku")]
        public string sku { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("qty_canceled")]
        public string QtyCanceled { get; set; }

        [JsonProperty("qty_invoiced")]
        public string QtyInvoiced { get; set; }

        [JsonProperty("qty_ordered")]
        public string QtyOrdered { get; set; }

        [JsonProperty("qty_refunded")]
        public string QtyRefunded { get; set; }

        [JsonProperty("qty_shipped")]
        public string QtyShipped { get; set; }

        [JsonProperty("price")]
        public string Price { get; set; }

        [JsonProperty("base_price")]
        public string BasePrice { get; set; }

        [JsonProperty("original_price")]
        public string OriginalPrice { get; set; }

        [JsonProperty("base_original_price")]
        public string BaseOriginalPrice { get; set; }

        [JsonProperty("tax_percent")]
        public string TaxPercent { get; set; }

        [JsonProperty("tax_amount")]
        public string TaxAmount { get; set; }

        [JsonProperty("base_tax_amount")]
        public string BaseTaxAmount { get; set; }

        [JsonProperty("discount_amount")]
        public string DiscountAmount { get; set; }

        [JsonProperty("base_discount_amount")]
        public string BaseDiscountAmount { get; set; }

        [JsonProperty("row_total")]
        public string RowTotal { get; set; }

        [JsonProperty("base_row_total")]
        public string BaseRowTotal { get; set; }

        [JsonProperty("price_incl_tax")]
        public string PriceInclTax { get; set; }

        [JsonProperty("base_price_incl_tax")]
        public string BasePriceInclTax { get; set; }

        [JsonProperty("row_total_incl_tax")]
        public string RowTotalInclTax { get; set; }

        [JsonProperty("base_row_total_incl_tax")]
        public string BaseRowTotalInclTax { get; set; }
    }
    public class novosItens
    {
        public string CODIGO_FUNCIONARIO { get; set; }
        public string FUNCIONARIO { get; set; }
        public string TIPOEXAME { get; set; }
        public string DATA_FICHA { get; set; }
        public string CODIGO_EXAME { get; set; }
        public string EXAME { get; set; }
        public string DATA_RESULTADO { get; set; }
        public string CODIGO_PRESTADOR { get; set; }
        public string PRESTADOR { get; set; }
        public string VALOR_PAGAR { get; set; }
        public float VALOR_COBRAR { get; set; }
        public string DATA_CONTAGEM { get; set; }
        public string ORIGEM_VALOR { get; set; }


    }
    public class ClassRecebProd
    {
        // Inicializando as propriedades como string vazia
        public string entity_id { get; set; } = "";
        public string attribute_set_id { get; set; } = "";
        public string type_id { get; set; } = "";
        public string sku { get; set; } = "";
        public string description { get; set; } = "";
        public string short_description { get; set; } = "";
        public string meta_keyword { get; set; } = "";
        public string custom_layout_update { get; set; } = "";
        public string composition { get; set; } = "";
        public string beneficios { get; set; } = "";
        public string how_to_use { get; set; } = "";
        public string validade { get; set; } = "";
        public string warnings { get; set; } = "";
        public string nome_mkp { get; set; } = "";
        public string descricao_mkp { get; set; } = "";
        public string additional_information { get; set; } = "";
        public string reference { get; set; } = "";
        public string color { get; set; } = "";
        public string status { get; set; } = "";
        public string visibility { get; set; } = "";
        public string tax_class_id { get; set; } = "";
        public string integra_anymarket { get; set; } = "";
        public string id_anymarket { get; set; } = "";
        public string integra_images_root_anymarket { get; set; } = "";
        public string exp_sep_simp_prod { get; set; } = "";
        public string volume_comprimento { get; set; } = "";
        public string volume_altura { get; set; } = "";
        public string volume_largura { get; set; } = "";
        public string leadtime { get; set; } = "";
        public string fragile { get; set; } = "";
        public string tamanho { get; set; } = "";
        public string calculo_preco_anymarket { get; set; } = "";
        public string export_apenas_simples { get; set; } = "";
        public string origem_anymarket { get; set; } = "";
        public string marca_anymarket { get; set; } = "";
        public string genero_anymarket { get; set; } = "";
        public string comprimento { get; set; } = "";
        public string altura { get; set; } = "";
        public string largura { get; set; } = "";
        public string concentracao { get; set; } = "";
        public string sabor_produto { get; set; } = "";
        public string cheiro { get; set; } = "";
        public string quantidadee { get; set; } = "";
        public string landing_page { get; set; } = "";
        public string info_complementar { get; set; } = "";
        public string genero { get; set; } = "";
        public string contem_gluten { get; set; } = "";
        public string contem_lactose { get; set; } = "";
        public string contem_corantes { get; set; } = "";
        public string tipo_capsula_lp { get; set; } = "";
        public string excipiente_lp { get; set; } = "";
        public string prescricao { get; set; } = "";
        public string show_group_prices { get; set; } = "";
        public string nome_formula { get; set; } = "";
        public string capacidade_producao { get; set; } = "";
        public string saborizante { get; set; } = "";
        public string tipo_produto { get; set; } = "";
        public string name { get; set; } = "";
        public string meta_title { get; set; } = "";
        public string meta_description { get; set; } = "";
        public string url_key { get; set; } = "";
        public string custom_design { get; set; } = "";
        public string page_layout { get; set; } = "";
        public string options_container { get; set; } = "";
        public string country_of_manufacture { get; set; } = "";
        public string msrp_enabled { get; set; } = "";
        public string msrp_display_actual_price_type { get; set; } = "";
        public string gift_message_available { get; set; } = "";
        public string categoria_anymarket { get; set; } = "";
        public string ean { get; set; } = "";
        public string measurements_table { get; set; } = "";
        public string youtube_video { get; set; } = "";
        public string titulo_mkp { get; set; } = "";
        public string tempo_garantia_anymarket { get; set; } = "";
        public string nbm_anymarket { get; set; } = "";
        public string modelo_anymarket { get; set; } = "";
        public string markup_anymarket { get; set; } = "";
        public string ean_anymarket { get; set; } = "";
        public string short_name { get; set; } = "";
        public string contem_outros { get; set; } = "";
        public string o_que_e { get; set; } = "";
        public string beneficios2 { get; set; } = "";
        public string beneficios3 { get; set; } = "";
        public string beneficios4 { get; set; } = "";
        public string modo_de_usar { get; set; } = "";
        public string ncm { get; set; } = "";
        public string origem { get; set; } = "";
        public string unidade { get; set; } = "";
        public string price { get; set; } = "";
        public string special_price { get; set; } = "";
        public string weight { get; set; } = "";
        public string msrp { get; set; } = "";
        public string special_from_date { get; set; } = "";
        public string special_to_date { get; set; } = "";
        public string news_from_date { get; set; } = "";
        public string news_to_date { get; set; } = "";
        public string custom_design_from { get; set; } = "";
        public string custom_design_to { get; set; } = "";
    }

    public class ResultadoProcessoProduto
    {
        public string CodigoEstruturado { get; set; }
        public bool Erro { get; set; }
        public string MensagemErro { get; set; }
    }

}
