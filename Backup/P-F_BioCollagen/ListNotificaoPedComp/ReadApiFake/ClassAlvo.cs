using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassInfAdicionais
    {
        public string TIPOVENDACOD { get; set; }
        public string URLPEDVENDA { get; set; }
        public string TOKENMARILIA { get; set; }
        public string TOKENVTCMARILIA { get; set; }
        public string TOKENGARCA { get; set; }
        public string TOKENPOMPEIA { get; set; }
    }
    public class ClassListaErros
    {
        public string UNIDADE { get; set; }
        public string CLIENTE { get; set; }
        public string PROCESSO { get; set; }
        public string MENSAGEM { get; set; }
        public double VALOR { get; set; }
    }

    public class ClassISSEmpresas
    {
        public string EmpCod { get; set; }
        public string EmpNome { get; set; }
        public string EmpCPFCGC { get; set; }
        public string Cidade { get; set; }
        public double AliqISS { get; set; }
    }

    public class ClassPedVenda
    {
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string OperacaoTipoFaturamento { get; set; }
        public string EspecieTipoFaturamento { get; set; }
        public string PedidoRemessa { get; set; }
        public string StatusFrete { get; set; }
        public string NumeroPedidoReferencia { get; set; }
        public string CodigoStatPedVenda { get; set; }
        public string CodigoTipoVenda { get; set; }
        public string CodigoNatOperacaoServico { get; set; }
        public float? ValorFrete { get; set; }
        public DateTime? DataEntrega { get; set; }
        public DateTime? DataPedido { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public DateTime? DataBaseVencimentoParcela { get; set; }
        public DateTime? DataCompetencia { get; set; }
        public string TransportadoraMesma { get; set; }
        public string CodigoEntidadeTransportadora { get; set; }
        public string VencimentoPartirDataDe { get; set; }
        public List<Itens> Itens { get; set; }
        public List<Condicao> Condicao { get; set; }
    }

    public class Itens
    {
        public Itens()
        {
            this.Sequencia = null;
            this.PosicaoUnidadeMedida = null;
            this.Quantidade = null;
            this.PesoLiquido = null;
            this.PesoBruto = null;
            this.PercentualDescontoGeral = null;
            this.ValorDescontoGeral = null;
            this.PercentualAcrescimoGeral = null;
            this.ValorAcrescimoGeral = null;
            this.IdProduto = null;
            this.Markup = null;
            this.BaseComissaoCalculada = null;
            this.PercentualComissao = null;
            this.ValorComissao = null;
        }
        public string Operacao { get; set; }
        public string CodigoProduto { get; set; }
        public int? Sequencia { get; set; }
        public string CodigoUnidadeMedida { get; set; }
        public int? PosicaoUnidadeMedida { get; set; }
        public double? Quantidade { get; set; }
        public double ValorUnitarioBase { get; set; }
        public double ValorUnitario { get; set; }
        public int? PesoLiquido { get; set; }
        public int? PesoBruto { get; set; }
        public float? PercentualDescontoGeral { get; set; }
        public float? ValorDescontoGeral { get; set; }
        public float? PercentualAcrescimoGeral { get; set; }
        public float? ValorAcrescimoGeral { get; set; }
        public string CodigoNaturezaOperacao { get; set; }
        public int? IdProduto { get; set; }
        public int? Markup { get; set; }
        public int? BaseComissaoCalculada { get; set; }
        public int? PercentualComissao { get; set; }
        public int? ValorComissao { get; set; }
        public string CodigoTabPv { get; set; }
    }
    public class Condicao
    {
        public string Operacao { get; set; }
        public string CodigoCondPag { get; set; }
        public int Sequencia { get; set; }
    }

    public class Vendedores
    {
        public string Operacao { get; set; }
        public string CodigoVendedor { get; set; }
    }

    public class Listamensagem
    {
        public string Tipo { get; set; }
        public string Valor { get; set; }
    }
}
