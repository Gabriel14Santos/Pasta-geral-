
using Newtonsoft.Json;
using PostAtualizaStatus;
using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace PostAtualizaStatus
{

    public class JsonDado
    {
        public string TIPO { get; set; } = "PED";
        public string PAGREC { get; set; } = "REC";
        public string ENTNOME { get; set; }
        public bool GEROUTODASOS { get; set; } = true;

        public List<ORCLIST> ORC { get; set; } = new List<ORCLIST>();
    }

    public class ORCLIST
    {
        public string NUMORC { get; set; }
        public string DESCORC { get; set; }
        public List<ItensDados> ITENS { get; set; } = new List<ItensDados>();
    }

    public class ItensDados
    {
        public string CODALT { get; set; }
        public string PRODNOME { get; set; }
    }

    public class JsonEntrada
    {
        public string EmpresaCod { get; set; }
        public string Doc { get; set; }
        public string ModOrig { get; set; }
        public string Seq { get; set; }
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
