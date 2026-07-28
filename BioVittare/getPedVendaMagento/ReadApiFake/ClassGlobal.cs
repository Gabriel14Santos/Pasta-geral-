using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GetPedVendaAnyMarket2
{
    public class PedAnyMarket
    {
        public string id { get; set; }
        public string accountName { get; set; }
        public string marketPlaceNumber { get; set; }
        public string status { get; set; }
    }

    public class ClassInfAdicionais
    {
        public string dominio { get; set; }
        public string url { get; set; }
        public string filtro1 { get; set; }
        public string filtro1Inf { get; set; }
        public string filtro2 { get; set; }
        public string filtro2Inf { get; set; }
        public string token { get; set; }
    }

    public class ClassRecebPed
    {
        public string entity_id { get; set; }
        public string status { get; set; }
        public string base_total_paid { get; set; }
        public string customer_id { get; set; }
        public string shipping_description { get; set; }
        public string base_grand_total { get; set; }
        public string base_shipping_amount { get; set; }
        public string base_shipping_tax_amount { get; set; }
        public string base_subtotal { get; set; }
        public string discount_amount { get; set; }
        public string loyaltytax { get; set; }
        public string total_paid { get; set; }
        public string created_at { get; set; }
        public string increment_id { get; set; }
        public string updated_at { get; set; }
        public string shipping_incl_tax { get; set; }
        public string produzir_em { get; set; }
        public string capacidade_producao { get; set; }
        public string? entrega_obs { get; set; }

        public string order_priority { get; set; }
        public string payment_method { get; set; }
        public string method { get; set; }
        
        public string installments { get; set; }
        public string installment_description { get; set; }

        public Extensionattributes extension_attributes { get; set; }
        public Payment payment { get; set; }
        public Billingaddress billing_address { get; set; }
        public List<items> items { get; set; }
    }

    public class Extensionattributes
    {
        public List<Payment_additional_info> payment_additional_info { get; set; }
        public List<Shipping_assignments> shipping_assignments { get; set; }

        public string produzir_em { get; set; }
        public string? entrega_obs { get; set; }

    }

    public class Payment_additional_info
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class Shipping_assignments
    {
        public Shipping shipping { get; set; }
    }

    public class Shipping
    {
        public Address address { get; set; }
    }

    public class Address
    {
        public string address_type { get; set; }
        public string city { get; set; }
        public string country_id { get; set; }
        public string email { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string postcode { get; set; }
        public string region { get; set; }
        public string telephone { get; set; }
        public List<string> street { get; set; }
    }

    public class PaymentInfoMapped
    {
        public string CcInstallments { get; set; }
        public string Cmethodtitle { get; set; }

        // Método de conversão da lista original
        public static PaymentInfoMapped FromList(List<Payment_additional_info> list)
        {
            var dict = list.ToDictionary(p => p.Key, p => p.Value);

            return new PaymentInfoMapped
            {
                CcInstallments = dict.GetValueOrDefault("cc_installments"),
                Cmethodtitle = dict.GetValueOrDefault("method_title")
            };
        }
    }

    public class Payment
    {
        public string account_status { get; set; }
        public string method { get; set; }
    }
    public class Billingaddress
    {
        public string region { get; set; }
        public string postcode { get; set; }
        public string lastname { get; set; }
        public List<string> street { get; set; }
        public string city { get; set; }
        public string email { get; set; }
        public string telephone { get; set; }
        public string country_id { get; set; }
        public string firstname { get; set; }
        public string address_type { get; set; }
    }

    public class items
    {
        public string item_id { get; set; }
        public string product_id { get; set; }
        public string sku { get; set; }
        public string sabor { get; set; }
        public string name { get; set; }
        public string qty_ordered { get; set; }
        public string price { get; set; }
        public string base_price { get; set; }
        public string original_price { get; set; }
        public string base_original_price { get; set; }
        public string tax_percent { get; set; }
        public string discount_amount { get; set; }
        public string base_discount_amount { get; set; }
        public string row_total { get; set; }
        public string base_price_incl_tax { get; set; }
        public string row_total_incl_tax { get; set; }
        public string base_row_total_incl_tax { get; set; }

        // Novo campo para armazenar o product_options
        public ProductOption product_option { get; set; }
    }

    public class ProductOption
    {
        public Extension_attributes extension_attributes { get; set; }
        public InfoBuyRequest InfoBuyRequest { get; set; }
    }

    public class Extension_attributes
    {
        public List<Custom_options> custom_options { get; set; }

    }

    public class Custom_options
    {
        public string option_value { get; set; }
    }

    public class InfoBuyRequest
    {
        [JsonProperty("form_key")]
        public string FormKey { get; set; }

        [JsonProperty("related_product")]
        public string RelatedProduct { get; set; }

        [JsonProperty("qty")]
        public string Qty { get; set; }

        [JsonProperty("cep")]
        public string Cep { get; set; }

        [JsonProperty("current_category")]
        public string CurrentCategory { get; set; }
    }

    public class Option
    {
        public string label { get; set; }
        public string value { get; set; }
        public string print_value { get; set; }
        public string option_id { get; set; }
        public string option_type { get; set; }
        public string option_value { get; set; }
        public bool custom_view { get; set; }
    }
}