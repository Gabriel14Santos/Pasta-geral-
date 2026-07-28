
using PostAtualizaStatus;
using System;
using System.Collections.Generic;
using System.Text;

namespace PostAtualizaStatus
{

    public class ClassCorreio
    {
        public List<ItensCorreio> Itens { get; set; }
    }

    public class ItensCorreio
    {

        public string Modelo { get; set; }
        public string EmpresaFil { get; set; }
        public string Serie { get; set; }
        public string idCorreios { get; set; }
        public Remetente remetente { get; set; }
        public DestinatarioC destinatario { get; set; }
        public string codigoServico { get; set; }
        public decimal precoServico { get; set; }
        public decimal precoPrePostagem { get; set; }
        public string numeroNotaFiscal { get; set; }
        public string numeroCartaoPostagem { get; set; }
        public string chaveNFe { get; set; }
        public List<string> listaServicoAdicional { get; set; }
        public List<ItensDeclaracaoConteudo> itensDeclaracaoConteudo { get; set; }
        public string pesoInformado { get; set; }
        public string codigoFormatoObjetoInformado { get; set; }
        public string alturaInformada { get; set; }
        public string larguraInformada { get; set; }
        public string comprimentoInformado { get; set; }
        public string diametroInformado { get; set; }

        public string cienteObjetoNaoProibido { get; set; }

        public string solicitarColeta { get; set; }
        public string dataPrevistaPostagem { get; set; }
        public string observacao { get; set; }
        public int modalidadePagamento { get; set; }
        public string logisticaReversa { get; set; }
        public string dataValidadeLogReversa { get; set; }
    }

    public class Remetente
    {
        public string nome { get; set; }
        public string dddTelefone { get; set; }
        public string telefone { get; set; }
        public string dddCelular { get; set; }
        public string celular { get; set; }
        public string email { get; set; }
        public string cpfCnpj { get; set; }
        public string documentoEstrangeiro { get; set; }
        public string obs { get; set; }
        public Endereco endereco { get; set; }
    }

    public class DestinatarioC
    {
        public string nome { get; set; }
        public string dddTelefone { get; set; }
        public string ddiTelefone { get; set; }
        public string telefone { get; set; }
        public string dddCelular { get; set; }
        public string ddiCelular { get; set; }
        public string celular { get; set; }
        public string email { get; set; }
        public string cpfCnpj { get; set; }
        public string documentoEstrangeiro { get; set; }
        public string obs { get; set; }
        public Endereco endereco { get; set; }
    }

    public class Endereco
    {
        public string cep { get; set; }
        public string logradouro { get; set; }
        public string numero { get; set; }
        public string complemento { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public string uf { get; set; }
    }

    public class ItensDeclaracaoConteudo
    {
        public string conteudo { get; set; }
        public string quantidade { get; set; }
        public string valor { get; set; }
    }



    public class destinatario
    {
        public string nome { get; set; }
        public string logradouro { get; set; }
        public string numeroEndereco { get; set; }
        public string complemento { get; set; }
        public string bairro { get; set; }
        public string cep { get; set; }
        public string cidade { get; set; }
        public string uf { get; set; }
        public string ddd { get; set; }
        public string telefone { get; set; }
        public string email { get; set; }
        public string cpf { get; set; }
        public string cnpj { get; set; }
    }

    public class ItemPedido
    {
        public string codigo { get; set; }
        public string quantidade { get; set; }
    }


    //As classes de cima não serão utilizadas


    public class ListaItemTransportadora
    {
        public List<ItemTransportadora> Itens { get; set; }
    }
    public class ItemTransportadora
    {
        public int remetenteId { get; set; }
        public string cnpj { get; set; }
        public List<encomendas> encomendas { get; set; }
    }

    public class encomendas
    {
        public int servicoTipo { get; set; }
        public int entregaTipo { get; set; }
        public decimal peso { get; set; }
        public int volumes { get; set; }
        public string condFrete { get; set; }
        public string pedido { get; set; }
        public string clienteCodigo { get; set; }
        public string natureza { get; set; }
        public string volumesTipo { get; set; }
        public int icmsIsencao { get; set; }
        public string coletasInfo { get; set; }
        public Destinatario destinatario { get; set; }
        public docFiscal docFiscal { get; set; }
    }

    public class Destinatario
    {
        public string nome { get; set; }
        public string cpfCnpj { get; set; }
        public string ie { get; set; }
        public endereco endereco { get; set; }
        public string email { get; set; }
        public Int64 telefone1 { get; set; }
        public int telefone2 { get; set; }
        public int telefone3 { get; set; }
    }

    public class endereco
    {
        public string logradouro { get; set; }
        public string numero { get; set; }
        public string complemento { get; set; }
        public string pontoReferencia { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public string estado { get; set; }
        public string pais { get; set; }
        public int cep { get; set; }
    }

    public class docFiscal
    {
        // Alterando a propriedade nfe para uma lista
        public List<nfe> nfe { get; set; }


    }

    public class nfe
    {
        public int nfeNumero { get; set; }
        public int nfeSerie { get; set; }
        public DateTime nfeData { get; set; }
        public decimal nfeValTotal { get; set; }
        public decimal nfeValProd { get; set; }
        public int nfeCfop { get; set; }
        public string nfeChave { get; set; }
    }
    public class nf
    {
        public int nfNumero { get; set; }
        public string nfSerie { get; set; }
        public DateTime nfData { get; set; }
        public decimal nfValTotal { get; set; }
        public decimal nfValBc { get; set; }
        public decimal nfValIcms { get; set; }
        public decimal nfValBcSt { get; set; }
        public decimal nfValIcmsSt { get; set; }
        public decimal nfValProd { get; set; }
        public int nfCfop { get; set; }
    }
    public class outros
    {
        public string nfoTipo { get; set; }
        public string nfoDescricao { get; set; }
        public int nfoNumero { get; set; }
        public string nfoData { get; set; }
        public decimal nfoValTotal { get; set; }
        public decimal nfoValProd { get; set; }
        public int nfoCfop { get; set; }
    }

    public class ClassAny
    {
        public List<ItensAny> Itens { get; set; }
    }
  public class ItensAny
    {
        public string Empresa { get; set; }
        public string PedMagento { get; set; }
        public string PedAnyMark { get; set; }
        public string Modelo { get; set; }
        public string Serie { get; set; }
        public string Numero { get; set; }
        public string XmlArq { get; set; }
        public string status { get; set; } = "INVOICED";
        public InvoiceAny invoice { get; set; }
    }

    public class InvoiceAny
    {
        public string accessKey { get; set; }
        public DateTime date { get; set; }
        public string cfop { get; set; }
    }


}
