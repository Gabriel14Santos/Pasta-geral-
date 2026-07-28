
using Newtonsoft.Json;
using PostAtualizaStatus;
using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace PostAtualizaStatus
{


    public class JsonContratoModel
    {  
        public string Contrato { get; set; }
        public string EmpresaCod { get; set; }
        public string UsuCod { get; set; }
        public DateTime? DataNotificacao { get; set; }
        public DateTime? DataCancIT { get; set; }
        
        public string MotivoCanc { get; set; }
        public int? DiasCarencia { get; set; }
        public string BPAId { get; set; }
        
    }

    public class ResultadoConsulta
    {
        public List<DadoEntidade> Dados { get; set; } =  new List<DadoEntidade>();
    }

    public class DadoEntidade
    {
        public string CodEntida { get; set; }
        public string NomeEnt { get; set; }
        public string TelefoneEnt { get; set; }
        public List<DFAItem> ListDFA { get; set; } = new List<DFAItem>();
    }

    public class DFAItem
    {
        public string NumParc { get; set; }
        public string PagParc { get; set; }
        public string VencParc { get; set; }
    }

    public class ItemContrato
    {
        public string NUMORC { get; set; }
        public string DESCORC { get; set; }
        public string PRODUTO { get; set; }
        public string MIDIA  { get; set; }
        public int SEQ { get; set; }
        public string CodAlt { get; set; }
        public string NOMEPROD { get; set; }
        public string Tipo { get; set; }
        public string OSGERADA { get; set; }
        public string BISEMANA { get; set; }
        public DateTime? DTINI { get; set; }
        public DateTime? DTFIM { get; set; }
    }
    public class ItemOSGerada
    {
        public string EMPRESA { get; set; }
        public string NUMERO { get; set; }
        public string USUARIO { get; set; }
        public string TIPO { get; set; }
        public string PRODUTO { get; set; }
        public int SEQ { get; set; }
        public string ORIGEM { get; set; }
    }

    public class ContratoItensAgrupado
    {
        public string NUMERO { get; set; }
        public List<ItemContrato> ITENS { get; set; }
        public List<ItemOSGerada> OSRETI { get; set; }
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
