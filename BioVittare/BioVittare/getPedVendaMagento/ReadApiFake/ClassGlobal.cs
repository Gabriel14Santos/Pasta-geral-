using System;
using System.Collections.Generic;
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
        public string consumerKey { get; set; }
        public string consumerSecret { get; set; }
        public string accessToken { get; set; }
        public string tokenSecret { get; set; }
        public string dominio { get; set; }
        public string url { get; set; }
        public string filtro1 { get; set; }
        public string filtro1Inf { get; set; }
        public string filtro2 { get; set; }
        public string filtro2Inf { get; set; }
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
        public string order_priority { get; set; }
        public string payment_method { get; set; }
        public List<Addresses> Addresses { get; set; }
        public List<order_items> order_items { get; set; }

    }

    public class Addresses
    {
        public string region { get; set; }
        public string postcode { get; set; }
        public string lastname { get; set; }
        public string street { get; set; }
        public string city { get; set; }
        public string email { get; set; }
        public string telephone { get; set; }
        public string country_id { get; set; }
        public string firstname { get; set; }
        public string address_type { get; set; }
    }

    public class order_items
    {
        public string item_id { get; set; }
        public string sku { get; set; }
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
    }
}