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
        public string clienteID { get; set; }
        public string PEDMAGNTO { get; set;}

    }

    public class ClassRecebDados
    {

        public string entity_id { get; set; }
        public string website_id { get; set; }
        public string email { get; set; }
        public string group_id { get; set; }
        public string created_at { get; set; }
        public string disable_auto_group_change { get; set; }
        public string created_in { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string taxvat { get; set; }
        public string fb_wall_post { get; set; }
        public string twitter_post { get; set; }
        public string dob { get; set; }
        public string last_logged_in { get; set; }

    }

}