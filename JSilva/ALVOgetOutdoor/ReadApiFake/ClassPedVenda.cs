using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassAlvo
    {
        public List<Itens> Itens { get; set; }
    }

    public class Itens
    {
        public string CodEstruturado { get; set; }
        public string Descricao { get; set; }
        public string CodAlternativo { get; set; }
        public bool ProxInclusao { get; set; }
        public DateTime Dt_Fim_Ult_Inc { get; set; }
        public DateTime Dt_Ini_Prox_Inc { get; set; }
    }
}
