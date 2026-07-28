using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassAlvo
    {
        public ClassAlvo()
        {
            this.Codigo = null;
            this.Nome = null;
            this.NomeFantasia = null;
            this.Endereco = null;
            this.NumeroEndereco = null;
            this.ComplementoEndereco = null;
            this.Bairro = null;
            this.CodigoCidade = null;
            this.Cep = null;
            this.TipoFisicaJuridica = null;
            this.CPFCNPJ = null;
            this.RGIE = null;
        }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string NomeFantasia { get; set; }
        public string CodigoTipoLograd { get; set; }
        public string Endereco { get; set; }
        public string NumeroEndereco { get; set; }
        public string ComplementoEndereco { get; set; }
        public string Bairro { get; set; }
        public string CodigoCidade { get; set; }
        public string Cep { get; set; }
        public string CodigoCondPag { get; set; }
        public string TipoFisicaJuridica { get; set; }
        public string CPFCNPJ { get; set; }
        public string RGIE { get; set; }
        public string Natureza { get; set; }
        public List<Categorias> Categorias { get; set; }
        public List<Emails> Emails { get; set; }
        public List<Telefones> Telefones { get; set; }
        public List<Enderecos> Enderecos { get; set; }
        public List<Vendedores> Vendedores { get; set; }
    }

    public class Categorias
    {
        public string Operacao { get; set; }
        public string Codigo { get; set; }
        public string AtivaTabelaPreco { get; set; }
    }

    public class Emails
    {
        public string Operacao { get; set; }
        public string Sequencia { get; set; }
        public string Tipo { get; set; }
        public string Email { get; set; }
        public string Principal { get; set; }
        public string NFe { get; set; }
    }
    public class Telefones
    {
        public string Operacao { get; set; }
        public string Sequencia { get; set; }
        public string Tipo { get; set; }
        public string DDD { get; set; }
        public string Numero { get; set; }
        public string Principal { get; set; }
        public string NFe { get; set; }
    }
    public class Enderecos
    {
        public string Operacao { get; set; }
        public string Sequencia { get; set; }
        public string CodigoEntidade { get; set; }
        public string EnderecoFaturamento { get; set; }
        public string Nome { get; set; }
        public string Logradouro { get; set; }
        public string Endereco { get; set; }
        public string NumeroEndereco { get; set; }
        public string ComplementoEndereco { get; set; }
        public string Bairro { get; set; }
        public string CodigoCidade { get; set; }
        public string Cep { get; set; }
        public string DataValidadeInicial { get; set; }
        public string DataValidadeFinal { get; set; }


    }

    public class  Vendedores
    {
        public string Operacao { get; set; }
        public string CodigoVendedor { get; set; }
        public string Principal { get; set; }
        public string CodigoCentroCtrl { get; set; }
        public string PercentualRateio { get; set; }
    }
  
}



//"Enderecos": [

//      "Nome": "string",
//      "Logradouro": "string",
//      "Endereco": "string",
//      "NumeroEndereco": "string",
//      "NumeroEnderecoParImpar": "string",
//      "ComplementoEndereco": "string",
//      "": "string",
//      "": "string",
//      "": "string",
//      "TipoFisicaJuridica": "string",
//      "CPFCNPJ": "string",
//      "RGIE": "string",
//      "OrgaoExpedidor": "string",
//      "CaixaPostal": "string",
//      "Email": "string",
//      "PaginaWeb": "string",
//      "NomeContato": "string",
//      "TextoLivre": "string",
//      "DataValidadeInicial": "2024-10-25T20:40:03.875Z",
//      "DataValidadeFinal": "2024-10-25T20:40:03.875Z",
//      "EnderecoCertificado": "string"
//    }
