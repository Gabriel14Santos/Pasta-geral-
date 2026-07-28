using System;
using System.Collections.Generic;
using System.Text;

namespace PostAtualizaStatus
{

    public class ClassDocALVO
    {
        public string EmpCod { get; set; }
        public string VendCod { get; set; }
        public string VendClasseCod { get; set; }
        public string EntCod { get; set; }
        public double SomaValorComissao { get; set; }
        public double SomaValRetComissao { get; set; }
        public string ParcDocFinDupNums { get; set; } // Campo para a string formatada
    }
    public class JsonEntrada
    {
        public string CodigoEmpresaFilial { get; set; }
        public string CodigoClasseRecDesp { get; set; }
        public string CodigoCentroCtrl { get; set; }
        public string Token { get; set; }
    }

    public class Entidade
    {
        public string CodigoEmpresaFilial { get; set; }
        public string CodigoClasseRecDesp { get; set; }
        public string CodigoCentroCtrl { get; set; }
        public string Token { get; set; }
    }

    public class ErroDetalhado
    {
        public string ErroMensagem { get; set; }
        public object DadosDocumento { get; set; }
        public object Itemforeach { get; set; }
    }
}