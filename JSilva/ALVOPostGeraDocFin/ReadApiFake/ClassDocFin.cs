using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassDocFin
    {
        public string CodigoEmpresaFilial { get; set; }
        public string Tipo { get; set; }
        public string Observacao { get; set; }
        public string Projecao { get; set; }
        public string CodigoEntidade { get; set; }
        public string Especie { get; set; }
        public string Serie { get; set; }
        public string Numero { get; set; }
        public string CodigoTipoPagRec { get; set; }
        public string DataCompetencia { get; set; }
        public string DataEntrada { get; set; }
        public string DataEmissao { get; set; }
        public string DataEntrega { get; set; }
        public string DataPeriodoApuracao { get; set; }
        public string DataBaseVencimento { get; set; }
        public double? ValorDocumento { get; set; }
        public double? ValorConvertido { get; set; }
        public double? ValorLiberado { get; set; }
        public List<ListaGerarParcDocFinDTO> ListaGerarParcDocFinDTO { get; set; }
        public List<ListaGerarClasseRecDespDTO> ListaGerarClasseRecDespDTO { get; set; }
    }
    public class ListaGerarParcDocFinDTO
    {
        public string CodigoEmpresaFilial { get; set; }
        public int Sequencia { get; set; }
        public double ValorOriginal { get; set; }  // Adicionada a propriedade ValorOriginal usado na Classe e rateio 
        public string Numero { get; set; }
        public string UsuarioAprovacao { get; set; }
        public string Operacao { get; set; }
        public string DataHoraAprovacao { get; set; }
        public string DataEmissao { get; set; }  // Adicionada a propriedade DataEmissao
        public string DataVencimento { get; set; }  // Adicionada a propriedade DataVencimento
    }
    public class ListaGerarClasseRecDespDTO
    {
        public string CodigoEmpresaFilial { get; set; }
        public string CodigoClasseRecDesp { get; set; }
        public double Valor { get; set; }
        public List<ListaGerarRateioDTO> ListaGerarRateioDTO { get; set; }  // Adiciona a lista de rateio
    }

    public class ListaGerarRateioDTO
    {
        public string CodigoEmpresaFilial { get; set; }
        public string CodigoClasseRecDesp { get; set; }
        public string CodigoCentroCtrl { get; set; }
        public double Percentual { get; set; }
        public double Valor { get; set; }
    }
}

