using System;
using System.Collections.Generic;
using System.Text;


namespace AlterOS
{
    public class Jsoninfo
    {
        public string EmpCod { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string CodigoLocArmaz { get; set; }
        public string CodigoTipoEtapa { get; set; }
        public string CodigoTipoEtapaProxima { get; set; }
        public string DataHoraInicial { get; set; }
        public string DataHoraFim { get; set; }
        public string Tempo { get; set; }
        public string CodigoUsuario { get; set; }
        public string CodigoFuncionario { get; set; }
    }


    public class ClassAlvo
    {
        public ClassAlvo()
        {
            this.EtapaOrdServChildList = new List<LiEtapaOrdServChildList>();
            this.CodigoEmpresaFilial = null;
            this.Numero = null;
            this.CodigoEntidade = null;
            this.CodigoFuncionario = null;  

        }
        public List<LiEtapaOrdServChildList> EtapaOrdServChildList { get; set; }
        public string CodigoEmpresaFilial { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }

        public string CodigoFuncionario { get; set; }


    }

    public class LiEtapaOrdServChildList
    {
        public string CodigoEmpresaFilial { get; set; }
        public string NumeroOrdServ { get; set; }
        public string CodigoUsuario { get; set; }
        public string CodigoTipoEtapa { get; set; }
        public string CodigoTipoEtapaProxima { get; set; }
        public string DataHoraInicial { get; set; }
        public string DataHoraFim { get; set; }
        public string Tempo { get; set; }
        public string CodigoLocArmaz { get; set; }
    }


}
