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
        public List<Itens> Itens { get; set; }
        public pedVendaUserFieldsObject pedVendaUserFieldsObject { get; set; }
    }
    public class pedVendaUserFieldsObject 
    {
        public string UserGerouOrdServ { get; set; }
        public string UserGero_Abate_Agencia { get; set; }
        public string UserAliquota_Abate_Agencia { get; set; }
        public string UserEntrou_Processo_Comissao { get; set; }

    }


    public class jsonRetorno {

        public string Numero { get; set; }
        public string Tipo { get; set; }
        public string Info { get; set; }
    }

    public class Itens
    {
        public Itens()
        {
          
            this.Sequencia = null;
            
        }
       
        public string Operacao { get; set; }
        public string CodigoProduto { get; set; }
        public int? Sequencia { get; set; }
        public double ValorUnitarioBase { get; set; }
        public double ValorUnitario { get; set; }
        public double ValorDescontoGeral { get; set; } 
        public string DescricaoNotaFiscal { get; set; }
        public ItemPedVendaUserFieldsObject itemPedVendaUserFieldsObject { get; set; }
    }
    public class ItemPedVendaUserFieldsObject
    {
        public double? UserValor_Abate_Calculado { get; set; }

    }

}

