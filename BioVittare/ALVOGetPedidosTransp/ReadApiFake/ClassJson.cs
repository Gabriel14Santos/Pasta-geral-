
using PostAtualizaStatus;
using System;
using System.Collections.Generic;
using System.Text;

namespace PostAtualizaStatus
{
    public class ClassCorreio
    {
        public List<ItensCorreio> ItensCorreio { get; set; }
    }
    public class ItensCorreio
    {
        public string ob_integracao { get; set; }
        public string ob_transportadora_codigo { get; set; }
        public string ob_codigo_rastreio { get; set; }
        public string ob_pedido { get; set; }
        public string ob_cep { get; set; }
        public string ob_cep_destino { get; set; }
        public string ob_destinatario { get; set; }
        public string ob_destinatario_endereco { get; set; }
        public string ob_destinatario_numero { get; set; }
        public string ob_destinatario_complemento { get; set; }
        public string ob_destinatario_bairro { get; set; }
        public string ob_destinatario_cidade { get; set; }
        public string ob_destinatario_estado { get; set; }
        public string ob_destinatario_telefone { get; set; }
        public string ob_notafiscal_numero { get; set; }
        public string ob_notafiscal_serie { get; set; }
        public string ob_notafiscal_id { get; set; }
    }
    public class ItensTransportadora

    {
        public string ob_integracao { get; set; }
        public string ob_transportadora_tag { get; set; }
        public string ob_codigo_rastreio { get; set; }
        public string ob_cep { get; set; }
        public string ob_cep_destino { get; set; }
        public string ob_destinatario { get; set; }
        public string ob_destinatario_endereco { get; set; }
        public string ob_destinatario_numero { get; set; }
        public string ob_destinatario_complemento { get; set; }
        public string ob_destinatario_bairro { get; set; }
        public string ob_destinatario_cidade { get; set; }
        public string ob_destinatario_estado { get; set; }
        public string ob_destinatario_email { get; set; }
        public string ob_destinatario_telefone { get; set; }
        public string ob_notafiscal_numero { get; set; }
        public string ob_notafiscal_serie { get; set; }
        public string ob_notafiscal_id { get; set; }
    }
    //As classes de cima não serão utilizadas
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
        public destinatario destinatario { get; set; }
        public docFiscal docFiscal { get; set; }
    }
    public class destinatario
    {
        public string nome { get; set; }
        public string cpfCnpj { get; set; }
        public string ie { get; set; }
        public endereco endereco { get; set; }
        public string email { get; set; }
        public int telefone1 { get; set; }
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
        public string cep { get; set; }
    }
    public class docFiscal
    {
        public nfe nfe { get; set; }
        public nf nf { get; set; }
        public outros outros { get; set; }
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
}