using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassInfAdicionais
    {
        public string TIPOENVIO { get; set; }
        public string EMPRESA { get; set; }
        public string PEDIDO { get; set; }
        public string SEQAPROVACAO { get; set; }
        public string APROVADOR { get; set; }
        public string PROXIMOAPROVADOR { get; set; }
        public string USUCOD { get; set; }
        public string MOTIVO { get; set; }
    }
    public class RetornoDados
    {
        public string Comprador { get; set; }
        public string Usuario { get; set; }
        public string Email { get; set; }
        public List<Classes> Classes { get; set; }
        public List<Rateios> Rateios { get; set; }
        public List<Itens> Itens { get; set; }
    }
    public class Classes
    {
        public string ClasDescricao { get; set; }
        public float Valor { get; set; }
    }
    public class Rateios
    {
        public string CentroDescricao { get; set; }
        public float Valor { get; set; }
    }
    public class Itens
    {
        public string Codigo { get; set; }
        public string Grupo { get; set; }
    }
}
