using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassAlvo
    {
        public ClassAlvo()
        {
            this.SequenciaEnderecoEntrega = null;
        }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string NumeroPedidoEntidade { get; set; }
        public string NaturezaEntidade { get; set; }
        
        public string OperacaoTipoFaturamento { get; set; }
        public string EspecieTipoFaturamento { get; set; }
        public float ChaveMovimentacaoEstoque { get; set; }
        public string PedidoRemessa { get; set; }
        public string CNPJUsuarioFinal { get; set; }
        public string NomeUsuarioFinal { get; set; }
        public string StatusFrete { get; set; }
        public string NumeroPedidoReferencia { get; set; }
        public string CodigoStatPedVenda { get; set; }
        public string CodigoTabelaPreco { get; set; }
        public string CodigoIndiceEconomico { get; set; }
        public string CodigoTipoVenda { get; set; }
        public string CodigoTipoEnvio { get; set; }
        public string CodigoNaturezaOperacao { get; set; }
        public string CodigoNatOperacaoProduto { get; set; }
        public string CodigoNatOperacaoServico { get; set; }
        
        public string? TransportadoraMesma { get; set; }
        public string? CodigoEntidadeTransportadora { get; set; }

        public float? ValorFrete { get; set; }
        public float? PercentualDescontoEspecial { get; set; }
        public float? ValorDescontoEspecial { get; set; }

        
        public DateTime? DataEntrega { get; set; }
        public DateTime? DataPedido { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public DateTime? DataBaseVencimentoParcela { get; set; }
        public DateTime? DataCompetencia { get; set; }
        public string TextoLivre { get; set; }
        //public string TransportadoraMesma  { get; set; }
       
        public string CodigoOrigem { get; set; }
        public string VencimentoPartirDataDe { get; set; }
        public string SequenciaEnderecoEntrega { get; set;}
        public int? SequenciaEnderecoFaturamento { get; set; }
        public pedVendaUserFieldsObject pedVendaUserFieldsObject { get; set; }

        public List<Itens> Itens { get; set; }
        public List<Condicao> Condicao { get; set; }
        public List<Vendedores> Vendedores { get; set; }
        public List<Listamensagem> Listamensagem { get; set; }
    }

    public class Itens
    {
        public Itens()
        {
            this.DataPedidoCliente = null;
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
        public string DescricaoNotaFiscal { get; set; }
        public string NumeroPedidoCliente { get; set; }
        public DateTime? DataPedidoCliente { get; set; }
        public string Operacao { get; set; }
        public string CodigoProduto { get; set; }
        public int? Sequencia { get; set; }
        public string CodigoUnidadeMedida { get; set; }
        public string CodigoNaturezaOperacao { get; set; }
        public int? PosicaoUnidadeMedida { get; set; }
        public int? Quantidade { get; set; }
        public float ValorUnitarioBase { get; set; }
        public float ValorUnitario { get; set; }
        public int? PesoLiquido { get; set; }
        public int? PesoBruto { get; set; }
        public float? PercentualDescontoGeral { get; set; }
        public float? ValorDescontoGeral { get; set; }
        public float? PercentualAcrescimoGeral { get; set; }
        public float? ValorAcrescimoGeral { get; set; }
        public float? PercentualDescontoEspecial { get; set; }
        public float? ValorDescontoEspecial { get; set; }
         
        public int? IdProduto { get; set; }
        public int? Markup { get; set; }
        public int? BaseComissaoCalculada { get; set; }
        public int? PercentualComissao { get; set; }
        public int? ValorComissao { get; set; }
        public List<Locaisarmazenagem> LocaisArmazenagem { get; set; }
        public List<Lotes> Lotes { get; set; }
        public List<Composicao> Composicao { get; set; }
    }

    public class Locaisarmazenagem
    {
        public string Operacao { get; set; }
        public int? SequenciaItem { get; set; }
        public string CodigoLocalArmazenagem { get; set; }
        public int Quantidade { get; set; }
    }

    public class Lotes
    {
        public string Operacao { get; set; }
        public int SequenciaItem { get; set; }
        public string NumeroLote { get; set; }
        public DateTime? DataValidadeLote { get; set; }
        public string CodigoLocalArmazenagem { get; set; }
        public int? Quantidade { get; set; }
    }

    public class Composicao
    {
        public string Operacao { get; set; }
        public int SequenciaItemPedVenda { get; set; }
        public string CodigoProduto { get; set; }
        public int? Quantidade { get; set; }
        public string PosicaoProdUnidMed { get; set; }
        public float ValorUnitario { get; set; }
        public float ValorTotal { get; set; }
        public string CodigoProdUnidMed { get; set; }
        public string CodigoLocArmaz { get; set; }
        public string CodigoProdutoItem { get; set; }
        public CompItemPedVendaUserFieldsObject CompItemPedVendaUserFieldsObject { get; set; }
    }

    public class CompItemPedVendaUserFieldsObject
    {
        public string UserNomeIntegrante { get; set; }
        public string UserTipoExame { get; set; }

   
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


    public class pedVendaUserFieldsObject
    {
        public string UserEmpresaProducao { get; set; }
        public string UserDescEntrega { get; set; }
        public string UserMetPagamento { get; set; }
        public string UsernomeEntrega { get; set; }
        public string UserGuidBee { get; set; }
        public string UserIDCotSmart { get; set; }
        






    }
}
