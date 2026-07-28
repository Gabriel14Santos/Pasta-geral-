using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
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


        [JsonProperty("CODENTRANSDEFAULT")]
        public string CODENTRANSDEFAULT { get; set; }
        


        [JsonProperty("ENDFAT")]
        public string ENDFAT { get; set; }

        [JsonProperty("DATA")]
        public string DATA { get; set; }


        [JsonProperty("DESCENTREGA")]
        public string DESCENTREGA { get; set; }
        
        [JsonProperty("METPAGAMENTO")]
        public string METPAGAMENTO { get; set; }

        [JsonProperty("QUANTPARCELAS")]
        public string QUANTPARCELAS { get; set; }

        [JsonProperty("DESCPAGAMENTO")]
        public string DESCPAGAMENTO { get; set; }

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

        [JsonProperty("TOKEN")]
        public string TOKEN { get; set; }


        [JsonProperty("GUID")]
        public string GUID { get; set; }


        [JsonProperty("EMPCOD")]
        public string EMPCOD { get; set; }

        [JsonProperty("entrega_obs")]
        public string entrega_obs { get; set; }

      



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

        [JsonProperty("product_id")]
        public string product_id { get; set; }

        [JsonProperty("sku")]
        public string Sku { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("sabor")]
        public string Sabor { get; set; }  // Adicionado o campo 'sabor'

        [JsonProperty("qty_ordered")]
        public string QtyOrdered { get; set; }  // Mantido como string

        [JsonProperty("price")]
        public string Price { get; set; }  // Mantido como string

        [JsonProperty("base_price")]
        public string BasePrice { get; set; }  // Mantido como string

        [JsonProperty("original_price")]
        public string OriginalPrice { get; set; }  // Mantido como string

        [JsonProperty("base_original_price")]
        public string BaseOriginalPrice { get; set; }  // Mantido como string

        [JsonProperty("tax_percent")]
        public string TaxPercent { get; set; }  // Mantido como string

        [JsonProperty("discount_amount")]
        public string DiscountAmount { get; set; }  // Mantido como string

        [JsonProperty("base_discount_amount")]
        public string BaseDiscountAmount { get; set; }  // Mantido como string

        [JsonProperty("row_total")]
        public string RowTotal { get; set; }  // Mantido como string

        [JsonProperty("base_row_total")]
        public string BaseRowTotal { get; set; }  // Mantido como string

        [JsonProperty("price_incl_tax")]
        public string PriceInclTax { get; set; }  // Mantido como string

        [JsonProperty("base_price_incl_tax")]
        public string BasePriceInclTax { get; set; }  // Mantido como string

        [JsonProperty("row_total_incl_tax")]
        public string RowTotalInclTax { get; set; }  // Mantido como string

        [JsonProperty("base_row_total_incl_tax")]
        public string BaseRowTotalInclTax { get; set; }  // Mantido como string

        [JsonProperty("product_options")]
        public object ProductOptions { get; set; }  // Para acomodar valores nulos ou objetos não definidos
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


    public class MagentoProductResponse
    {
        public List<Item> items { get; set; }
        public SearchCriteria search_criteria { get; set; }
        public int total_count { get; set; }
    }

    public class Item
    {
        public string id { get; set; }
        public string sku { get; set; }
        public string name { get; set; }
        public int attribute_set_id { get; set; }
        public double price { get; set; }
        public int status { get; set; }
        public int visibility { get; set; }
        public string type_id { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public double weight { get; set; }
        public ExtensionAttributes extension_attributes { get; set; }
        public List<ProductLink> product_links { get; set; }
        public List<Option> options { get; set; }
        public List<MediaGalleryEntry> media_gallery_entries { get; set; }
        public List<TierPrice> tier_prices { get; set; }
        public List<CustomAttribute> custom_attributes { get; set; }
    }

    public class Option
    {
        public string product_sku { get; set; }
        public int option_id { get; set; }
        public string title { get; set; }
        public string type { get; set; }
        public int sort_order { get; set; }
        public bool is_require { get; set; }
        public int max_characters { get; set; }
        public int image_size_x { get; set; }
        public int image_size_y { get; set; }
        public List<OptionValue> values { get; set; }
    }

    public class OptionValue
    {
        public string title { get; set; }
        public int sort_order { get; set; }
        public decimal price { get; set; }
        public string price_type { get; set; }
        public string sku { get; set; }
        public int option_type_id { get; set; }
    }

    public class ExtensionAttributes
    {
        public List<int> website_ids { get; set; }
        public List<CategoryLink> category_links { get; set; }
    }

    public class CategoryLink
    {
        public int position { get; set; }
        public string category_id { get; set; }
    }

    public class ProductLink
    {
        public string sku { get; set; }
        public string link_type { get; set; }
        public string linked_product_sku { get; set; }
        public string linked_product_type { get; set; }
        public int position { get; set; }
    }

    public class MediaGalleryEntry
    {
        public int id { get; set; }
        public string media_type { get; set; }
        public string label { get; set; }
        public int position { get; set; }
        public bool disabled { get; set; }
        public List<string> types { get; set; }
        public string file { get; set; }
        public MediaExtensionAttributes extension_attributes { get; set; }
    }

    public class MediaExtensionAttributes
    {
        public VideoContent video_content { get; set; }
    }

    public class VideoContent
    {
        public string media_type { get; set; }
        public string video_provider { get; set; }
        public string video_url { get; set; }
        public string video_title { get; set; }
        public string video_description { get; set; }
        public string video_metadata { get; set; }
    }

    public class TierPrice
    {
        public int customer_group_id { get; set; }
        public int qty { get; set; }
        public double value { get; set; }
        public TierExtensionAttributes extension_attributes { get; set; }
    }

    public class TierExtensionAttributes
    {
        public int website_id { get; set; }
    }

    public class CustomAttribute
    {
        public string attribute_code { get; set; }
        public object value { get; set; }
    }

    public class SearchCriteria
    {
        public List<FilterGroup> filter_groups { get; set; }
    }

    public class FilterGroup
    {
        public List<Filter> filters { get; set; }
    }

    public class Filter
    {
        public string field { get; set; }
        public string value { get; set; }
        public string condition_type { get; set; }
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
        public string comprimento { get; set; } = "0";
        public string altura { get; set; } = "0";
        public string largura { get; set; } = "0";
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
        public string cod_ps { get; set; } = "";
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
        public bool Lote { get; set; }

    }

}
