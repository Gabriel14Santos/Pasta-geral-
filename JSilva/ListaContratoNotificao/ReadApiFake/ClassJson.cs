
using Newtonsoft.Json;
using PostAtualizaStatus;
using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace PostAtualizaStatus
{
    using System;
    using System.Collections.Generic;

    public class ListaContratos
    {
        public List<ContratoRec> REC { get; set; } = new List<ContratoRec>();
        public List<ContratoPag> PAG { get; set; } = new List<ContratoPag>();
    }

    public class ContratoRec
    {
        public string NumeroCT { get; set; }
        public string TipoCT { get; set; } // Determinado ou Indeterminado
        public string DescricaoCT { get; set; }
        public string DescricaoORC { get; set; }
        public string EntidadeNome { get; set; }
        public string Doc { get; set; }
        
        public string ValorTotal { get; set; }
        public string DataUltimaParcela { get; set; }
        public string ValorUltimaParcela { get; set; }
    }

    public class ContratoPag
    {
        public string NumeroCT { get; set; }
        public string DescricaoCT { get; set; }
        public string EntidadeNome { get; set; }
        public string Doc { get; set; }

        public string ValorTotal { get; set; }
        public string DataUltimaParcela { get; set; }

        public string ValorUltimaParcela { get; set; }
        public string DataReajusteProximo { get; set; }
    }




    public class JsonEntrada
    {
        public string Contrato { get; set; }
        public string EmpresaCod { get; set; }
        public string Tipo { get; set; }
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
