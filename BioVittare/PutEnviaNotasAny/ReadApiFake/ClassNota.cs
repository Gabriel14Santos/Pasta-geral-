using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace PutEnviaNotasMM2
{
    class ClassNota
    {
        public string xml { get; set; }
    }

    public class ClassFaturado
    {
        public string order_id { get; set; }
        public string status { get; set; }
        public Classinvoice invoice { get; set; }
    }
    public class Classinvoice
    {
        public Classinvoice()
        {
            this.series = null;
            this.number = null;
            this.accessKey = null;
            this.date = null;
            this.cfop = null;
        }
        public string series { get; set; }
        public string number { get; set; }
        public string accessKey { get; set; }
        public string date { get; set; }

        public string cfop { get; set; }
    }
    public class ClassEnviado
    {
        public string order_id { get; set; }
        public string status { get; set; }
        public Classtracking tracking { get; set; }
    }
    public class Classtracking
    {
        public string date { get; set; }
        public string shippedDate { get; set; }
        public string estimateDate { get; set; }
        public string deliveredDate { get; set; }
        public string carrier { get; set; }
        public string carrierDocument { get; set; }
        public string number { get; set; }
        public string url { get; set; }
    }

    public class ClassConcluido
    {
        public string order_id { get; set; }
        public string status { get; set; }
        public Classtracking tracking { get; set; }
    }

    public class ClassNfeTrans
    {
        public string CodigoEmpresaFilial { get; set; }
        public string ModeloCtrlDf { get; set; }
        public string SerieCtrlDf { get; set; }
        public string NumeroNotaFiscal { get; set; }
        public string Numero { get; set; }
        public string Data { get; set; }
        public string Tipo { get; set; }

        public string NomeContato { get; set; }
    }
    public class ClassNfeXML
    {
        public string CodigoEmpresaFilial { get; set; }
        public string ModeloCtrlDf { get; set; }
        public string SerieCtrlDf { get; set; }
        public string NumeroNotaFiscal { get; set; }
        public string XmlNF { get; set; }   
   
    }
    public class InvoiceStatus
    {
        [JsonPropertyName("status")]
        public string status { get; set; } = "INVOICED";

        [JsonPropertyName("invoice")]
        public InvoiceDetails invoice { get; set; }
    }

    public class InvoiceDetails
    {
        [JsonPropertyName("accessKey")]
        public string accessKey { get; set; }

        [JsonPropertyName("date")]
        public string date { get; set; }

        [JsonPropertyName("cfop")]
        public string cfop { get; set; }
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
