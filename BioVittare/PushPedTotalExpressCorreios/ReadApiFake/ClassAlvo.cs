using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{

    public class RetornoToralExpress
    {
        public Retorno Retorno { get; set; }
    }

    public class Retorno
    {
        public List<RetEncomenda> Encomendas { get; set; }
    }

    public class RetEncomenda
    {
        public string Pedido { get; set; }
        public string ClienteCodigo { get; set; }
        public string TipoServico { get; set; }
        public string Data { get; set; }
        public string Hora { get; set; }
        public List<Volume> Volumes { get; set; }
        public List<DocumentoFiscal> DocumentoFiscal { get; set; }
    }

    public class Volume
    {
        public string Awb { get; set; }
        public string Rota { get; set; }
        public string CodigoBarras { get; set; }
    }

    public class DocumentoFiscal
    {
        public string Serie { get; set; }
        public string Numero { get; set; }
    }
    public class RetornoCorreios
    {
        public string Id { get; set; }
        public string IdCorreios { get; set; }
        public string NumeroCartaoPostagem { get; set; }
        public string codigoObjeto { get; set; }
        public string CodigoServico { get; set; }
        public List<string> ListaServicoAdicional { get; set; }
        public int ModalidadePagamento { get; set; }
        public decimal PrecoServico { get; set; }
        public decimal PrecoPrePostagem { get; set; }
        public string NumeroNotaFiscal { get; set; }
        public string ChaveNFe { get; set; }
        public List<ItemDeclaracaoConteudo> ItensDeclaracaoConteudo { get; set; }
        public string PesoInformado { get; set; }
        public string CodigoFormatoObjetoInformado { get; set; }
        public string AlturaInformada { get; set; }
        public string LarguraInformada { get; set; }
        public string ComprimentoInformado { get; set; }
        public string DiametroInformado { get; set; }
        public int CienteObjetoNaoProibido { get; set; }
        public string SolicitarColeta { get; set; }
        public string DataPrevistaPostagem { get; set; }
        public string LogisticaReversa { get; set; }
        public int StatusAtual { get; set; }
        public DateTime DataHoraStatusAtual { get; set; }
        public string DescStatusAtual { get; set; }
        public DateTime DataHora { get; set; }
        public string TipoRotulo { get; set; }
        public string SistemaOrigem { get; set; }
        public string TipoObjeto { get; set; }
        public string PrazoPostagem { get; set; }
    }
    public class ItemDeclaracaoConteudo
    {
        public string Conteudo { get; set; }
        public string Quantidade { get; set; }
        public string Valor { get; set; }
    }

}


















