
using Newtonsoft.Json;
using PostAtualizaStatus;
using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace PostAtualizaStatus
{
    public class ProdutoInfo
    {
        public string EmpCod { get; set; }
        public string ProdCodEstr { get; set; }
        public DateTime DataFinal { get; set; }
        public string ContratoTipoVigencia { get; set; }
        public string ContratoStat { get; set; }
        public string ContratoNum { get; set; }
        public int Id { get; set; }
        public string prodTipoMidia { get; set; }
        public string Orcnum { get; set; }
        public string Pedvendanum { get; set; }


    }

    public class ClassErro
    {
        public string EmpCod { get; set; }
        public string ProdCodEstr { get; set; }
        public DateTime DatafinalOriginal { get; set; }
        public string ContratoTipoVigencia { get; set; }
        public string ContratoStat { get; set; }
        public string ContratoNum { get; set; }
        public int Id { get; set; }
        public string prodTipoMidia { get; set; }
        public string MensagemErro { get; set; }
    }


    public class ListExecDados
    {
        public List<VendedorProcesso> Processos { get; set; } = new List<VendedorProcesso>();


    }

    public class VendedorProcesso
    {
        public string Vendedor { get; set; }
        public string EmailVendedor { get; set; }
        public List<Orcamento> ListaOrcamAberto { get; set; } = new List<Orcamento>();
        public List<Orcamento> ListaOrcamConfirmados { get; set; } = new List<Orcamento>();
    }

    public class Orcamento
    {
        public int NumeroOrcamento { get; set; }
        public string NumeroPedido { get; set; } = "";
        public string NumeroContrato { get; set; } = "";
        public string CodigoEstr{ get; set; }
        public string CodigoAlternativo { get; set; }
        public string Descricao { get; set; }
        public string ClienteNomeFant{ get; set; }
        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFim { get; set; }
        public int DiasPerdidos { get; set; }
        
        public bool Atualizar { get; set; } = false;
        public bool Atualizado { get; set; } = true;
        public string Erro { get; set; } = "";


    }


    public class DadosProduto
    {
        public string Produto { get; set; }
        public string CodAlt { get; set; }
        public string Midia { get; set; }
        public string Nome { get; set; }
        public string Iluminacao { get; set; }
        public string TipoIlu { get; set; }
        public string RespEnergia { get; set; }
    }

    public class DadosProdutos
    {
        public List<DadosProduto> Produtos { get; set; } = new List<DadosProduto>();

     
    }

    public class ListExecDadosExterna
    {
        public List<VendedorProcessoAgrupado> Processos { get; set; } = new List<VendedorProcessoAgrupado>();


    }

    public class VendedorProcessoAgrupado
    {
        public string Vendedor { get; set; }
        public string EmailVendedor { get; set; }
        public List<OrcamentoAgrupado> ListaOrcamAberto { get; set; } = new List<OrcamentoAgrupado>();
        public List<OrcamentoAgrupado> ListaOrcamConfirmados { get; set; } = new List<OrcamentoAgrupado>();
    }

    public class OrcamentoAgrupado
    {
        public int NumeroOrcamento { get; set; }
        public string Descricao { get; set; }
        public string ClienteNomeFant { get; set; }
        public List<OrcamentoItem> Itens { get; set; } = new List<OrcamentoItem>();
    }

    public class OrcamentoItem
    {
        public string NumeroPedido { get; set; } = "";
        public string NumeroContrato { get; set; } = "";
        public string CodigoEstr { get; set; }
        public string CodigoAlternativo { get; set; }
        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFim { get; set; }
        public int DiasPerdidos { get; set; }
        public bool Atualizar { get; set; }
        public bool Atualizado { get; set; }
        public string Erro { get; set; }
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
