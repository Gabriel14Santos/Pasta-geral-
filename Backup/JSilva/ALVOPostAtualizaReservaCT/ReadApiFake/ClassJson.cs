using PostAtualizaStatus;
using System;
using System.Collections.Generic;
using System.Text;

namespace PostAtualizaStatus
{
    public class ClassJson
    {
        public string EmpCod { get; set; }
        public string ProdCodEstr { get; set; }
        public DateTime DataFinal { get; set; }
        public string ContratoTipoVigencia { get; set; }
        public string ContratoStat { get; set; }
        public string ContratoNum { get; set; }
        public int Id { get; set; }
        public string prodTipoMidia { get; set; }
        public string Orcnum { get; set; }
        public string Pedvendanum { get; set; }


    }

    public class ClassErro
    {
        public string EmpCod { get; set; }
        public string ProdCodEstr { get; set; }
        public DateTime DatafinalOriginal { get; set; }
        public string ContratoTipoVigencia { get; set; }
        public string ContratoStat { get; set; }
        public string ContratoNum { get; set; }
        public int Id { get; set; }
        public string prodTipoMidia { get; set; }
        public string MensagemErro { get; set; }
    }

}

