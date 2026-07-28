using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassCorreios
    {
        public string Modelo { get; set; }
        public string EmpresaFil { get; set; }
        public string Serie { get; set; }
       
        public string IdCorreios { get; set; }
        public Remetente Remetente { get; set; }
        public Destinatario Destinatario { get; set; }
        public string CodigoServico { get; set; }
        public decimal PrecoServico { get; set; }
        public decimal PrecoPrePostagem { get; set; }
        public string NumeroNotaFiscal { get; set; }
        public string NumeroCartaoPostagem { get; set; }
        public string ChaveNFe { get; set; }
        public List<string> ListaServicoAdicional { get; set; } = new List<string>();
        public List<ItemDeclaracaoConteud> ItensDeclaracaoConteudo { get; set; }
        public string PesoInformado { get; set; }
        public string CodigoFormatoObjetoInformado { get; set; }
        public string AlturaInformada { get; set; }
        public string LarguraInformada { get; set; }
        public string ComprimentoInformado { get; set; }
        public string DiametroInformado { get; set; }
        public int CienteObjetoNaoProibido { get; set; }
        public string SolicitarColeta { get; set; }
        public string DataPrevistaPostagem { get; set; }
        public int ModalidadePagamento { get; set; }
        public string LogisticaReversa { get; set; }
    }
    public class Remetente
    {
        public string Nome { get; set; }
        public string DddTelefone { get; set; }
        public string Telefone { get; set; }
        public string DddCelular { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }
        public string CpfCnpj { get; set; }
        public string DocumentoEstrangeiro { get; set; }
        public string Obs { get; set; }
        public Endereco Endereco { get; set; }
    }

    public class Destinatario
    {
        public string Nome { get; set; }
        public string DddTelefone { get; set; }
        public string DdiTelefone { get; set; }
        public string Telefone { get; set; }
        public string DddCelular { get; set; }
        public string DdiCelular { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }
        public string CpfCnpj { get; set; }
        public string DocumentoEstrangeiro { get; set; }
        public string Obs { get; set; }
        public Endereco Endereco { get; set; }
    }

    public class Endereco
    {
        public string Cep { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Uf { get; set; }
    }

    public class ItemDeclaracaoConteud
    {
        public string Conteudo { get; set; }
        public string Quantidade { get; set; }
        public string Valor { get; set; }
    }

    public class ClassTotalExpress
    {
        public int remetenteid { get; set; }
        public string cnpj { get; set; }
        public List<Encomenda> encomendas { get; set; }
    }

    public class Encomenda
    {
        public int servicotipo { get; set; }
        public int entregatipo { get; set; }
        public double peso { get; set; }
        public int volumes { get; set; }
        public string condfrete { get; set; }
        public string pedido { get; set; }
        public string clientecodigo { get; set; }
        public string natureza { get; set; }
        public string volumestipo { get; set; }
        public int icmsisencao { get; set; }
        public string coletasinfo { get; set; }
        public DestinatarioTotalExpress destinatario { get; set; }
        public DocFiscal docfiscal { get; set; }
    }

    public class DestinatarioTotalExpress
    {
        public string nome { get; set; }
        public string cpfcnpj { get; set; }
        public string ie { get; set; }
        public Enderec endereco { get; set; }
        public string email { get; set; }
        public long telefone1 { get; set; }
        public long telefone2 { get; set; }
        public long telefone3 { get; set; }
    }

    public class Enderec
    {
        public string logradouro { get; set; }
        public string numero { get; set; }
        public string complemento { get; set; }
        public string pontoreferencia { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public string estado { get; set; }
        public string pais { get; set; }
        public int cep { get; set; }
    }

    public class DocFiscal
    {
        public List<Nfe> nfe { get; set; }
    }

    public class Nfe
    {
        public int nfenumero { get; set; }
        public int nfeserie { get; set; }
        public DateTime nfedata { get; set; }
        public double nfevaltotal { get; set; }
        public double nfevalprod { get; set; }
        public int nfecfop { get; set; }
        public string nfechave { get; set; }
    }

    public class ResultadoProcessoProduto
    {
        public string CodigoEstruturado { get; set; }
        public bool Erro { get; set; }
        public string MensagemErro { get; set; }
    }

    public class PrePostagemRequest
    {
        // Propriedade para armazenar os IDs de Pre-Postagem
        public List<string> idsPrePostagem { get; set; }

        // Propriedade para armazenar o tipo do rótulo
        public string tipoRotulo { get; set; }

        // Propriedade para armazenar o formato do rótulo
        public string formatoRotulo { get; set; }

        // Construtor para inicializar a classe
        public PrePostagemRequest()
        {
            idsPrePostagem = new List<string>();
        }
    }
    public class LogSaidaProcesso
    {
        public List<ItensLog> ItensLog { get; set; }
        private int contadorLog; // Variável para manter o contador sequencial

        public LogSaidaProcesso()
        {
            ItensLog = new List<ItensLog>();
            contadorLog = 1; // Inicia o contador com 1
        }

        public void AdicionarLog(string processo, string descricao)
        {
            ItensLog.Add(new ItensLog
            {
                Id = GerarIdUnico(), // Gera o ID automaticamente
                Processo = processo,
                Descrição = descricao
            });
        }

        private string GerarIdUnico()
        {
            // Gera o ID com a data, hora, milissegundos e o número sequencial
            var idSequencial = contadorLog.ToString("D5"); // Garante que o número tenha 5 dígitos com zero à esquerda
            contadorLog++; // Incrementa o contador

            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff") + "_" + idSequencial;
        }
    }
    public class ItensLog
    {
        public string Id { get; set; }
        public string Processo { get; set; }
        public string Descrição { get; set; }
    }


}

