using System;
using System.Collections.Generic;
using System.Text;

namespace PutAtualizaEstoqueSite
{

    public class ClassAny
    {
        public string id { get; set; }
        public string partnerId { get; set; }
        public float quantity { get; set; }
        public float cost { get; set; }
    }


    public class ClassMadeira
    {
        public string reference { get; set; }
        public float quantity { get; set; }
    }

    public class ClassJson
    {
        public List<update> update { get; set; }
        public List<Body> Body { get; set; }
    }
    public class Body
    {
        public string reference { get; set; }
        public float quantity { get; set; }

    }

    public class update
    {
        public string id { get; set; }
        public float stock_quantity { get; set; }

    }
}
