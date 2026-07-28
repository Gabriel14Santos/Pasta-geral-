using PatchProduto;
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
        public string CodigoEmpresaFilial { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string CodigoTipoContrato { get; set; }
        public List<Itens> Itens { get; set; }
    }

    public class Itens
    {
    
       
        public string Operacao { get; set; }
        public int Sequencia { get; set; }
        public string CodigoProduto { get; set; }
        public string CodigoUnidadeMedida { get; set; }
        public int PosicaoUnidadeMedida { get; set; }
        public int  Quantidade { get; set; }
        public double ValorUnitario { get; set; }
    }


    public class JsonItens
    {
        public string CodigoEmpresaFilial { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string CodigoTipoContrato { get; set; }
        public List<Item> Itens { get; set; }
    }

    public class Item
    {
        public int Sequencia { get; set; }
        public string CodigoProduto { get; set; }
        public string CodigoUnidadeMedida { get; set; }
        public int PosicaoUnidadeMedida { get; set; }
        public double Quantidade { get; set; }
        public double ValorUnitario { get; set; }
    }


}



