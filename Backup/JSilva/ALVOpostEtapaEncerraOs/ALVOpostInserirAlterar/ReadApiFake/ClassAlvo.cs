using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassAlvo
    {
        public ClassAlvo()
        {
            this.Numero = null;
        } 
        public string Numero { get; set; }
        public pedVendaUserFieldsObject pedVendaUserFieldsObject { get; set; }
    }
    public class pedVendaUserFieldsObject 
    {
        public string UserGerouOrdServ { get; set; }
    }


    public class jsonRetorno {

        public string Numero { get; set; }
        public string Tipo { get; set; }
        public string Info { get; set; }
    }


}

