using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace PatchProduto
{

    public class ClassCliente
    {
        public string CODIGO { get; set; }
        public string DOC_TYPE { get; set; }
        public string DOC_NUMBER { get; set; }
        public string NAME { get; set; }
        public string STREET_NAME { get; set; }
        public string STREET_NUMBER { get; set; }
        public string NEIGHBORHOOD { get; set; }
        public string CITY_NAME { get; set; }
        public string ZIP_CODE { get; set; }
        public string STATE_NAME { get; set; }
        public string STATE_REGISTRATION { get; set; }
        public string TAXPAYER_TYPE_ID { get; set; }
        public string COMMENT { get; set; }
        public string CODIGOCIDADE { get; set; }
        public bool ENDFAT { get; set; }
        public string SEQUENCIA { get; set; }
        
        public string ZIP_CODEFAT { get; set; }
        public string STATE_NAMEFAT { get; set; }
        public string CODIGOCIDADEFAT { get; set; }
        public string STREET_NAMEFAT { get; set; }
        public string STREET_NUMBERFAT { get; set; }
        public string COMMENTFAT { get; set; }
        public string NEIGHBORHOODFAT { get; set; }
    }

    public class ClassInfAdicionais
    {
        public string CATEGORIA { get; set; }
        public string VENDEDOR { get; set; }
        public string EMAIL { get; set; }
        public string TELEFONE { get; set; }
        public string CIDADE { get; set; }
        public string CONDICAOPAG { get; set; }
        public string PEDMAGNTO { get; set; }
        
    }
}
